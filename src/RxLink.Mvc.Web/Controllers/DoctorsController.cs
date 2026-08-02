using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Availability;
using RxLink.Mvc.ApiClient.Profile;
using RxLink.Mvc.ApiClient.Specialties;
using RxLink.Mvc.ApiClient.Users;
using RxLink.Mvc.Web.Services;
using RxLink.Mvc.Web.ViewModels.Doctors;

namespace RxLink.Mvc.Web.Controllers;

[Authorize]
[Route("doctores")]
public sealed class DoctorsController : Controller
{
    private const int DirectoryPageSize = 20;
    private const int MaxSlotRows = 10;
    private static readonly CultureInfo SpanishCulture = CultureInfo.GetCultureInfo("es-PE");

    private readonly IUserApiClient _userApiClient;
    private readonly ISpecialtyApiClient _specialtyApiClient;
    private readonly IAvailabilityApiClient _availabilityApiClient;
    private readonly IProfileApiClient _profileApiClient;

    public DoctorsController(
        IUserApiClient userApiClient,
        ISpecialtyApiClient specialtyApiClient,
        IAvailabilityApiClient availabilityApiClient,
        IProfileApiClient profileApiClient)
    {
        _userApiClient = userApiClient;
        _specialtyApiClient = specialtyApiClient;
        _availabilityApiClient = availabilityApiClient;
        _profileApiClient = profileApiClient;
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1, string? search = null, string? specialtyCode = null)
    {
        var model = await BuildDoctorListViewModelAsync(page, search, specialtyCode);
        return View(model);
    }

    /// <summary>Destino htmx para el buscador, el filtro de especialidad y la paginación.</summary>
    [Authorize(Roles = "Administrador")]
    [HttpGet("table")]
    public async Task<IActionResult> Table(int page = 1, string? search = null, string? specialtyCode = null)
    {
        var model = await BuildDoctorListViewModelAsync(page, search, specialtyCode);
        return PartialView("_Table", model);
    }

    [Authorize(Roles = "Administrador,Doctor")]
    [HttpGet("{userCode:guid}/disponibilidad")]
    public async Task<IActionResult> Disponibilidad(Guid userCode, string? month = null)
    {
        if (User.IsInRole("Doctor") && !IsOwnDoctorCode(userCode)) return Forbid();

        var model = await BuildAvailabilityViewModelAsync(userCode, month);
        return View(model);
    }

    /// <summary>Destino htmx de los botones de mes anterior/siguiente.</summary>
    [Authorize(Roles = "Administrador,Doctor")]
    [HttpGet("{userCode:guid}/disponibilidad/calendario")]
    public async Task<IActionResult> Calendar(Guid userCode, string month)
    {
        if (User.IsInRole("Doctor") && !IsOwnDoctorCode(userCode)) return Forbid();

        var model = await BuildAvailabilityViewModelAsync(userCode, month);
        return PartialView("_AvailabilityMonth", model);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("{userCode:guid}/disponibilidad/agregar")]
    public IActionResult AddSlotsForm(Guid userCode, string month)
    {
        var model = new AddSlotsModalViewModel(userCode, month, BuildEmptyRows(), VisibleRowCount: 1, Error: null);
        return PartialView("_AddSlotsModal", model);
    }

    // El parámetro se llama "slots" (no "model") porque los campos de la vista se envían
    // como "Slots[0].Date", etc. — ver la nota equivalente en SpecialtiesController.
    [Authorize(Roles = "Administrador")]
    [HttpPost("{userCode:guid}/disponibilidad")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSlots(Guid userCode, string month, List<SlotEntryFormViewModel> slots)
    {
        var entries = slots.Where(s => s.Date is not null && !string.IsNullOrWhiteSpace(s.StartTime)).ToList();
        var today = DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime);

        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].Date is { } date && !string.IsNullOrWhiteSpace(slots[i].StartTime) && date < today)
                ModelState.AddModelError($"Slots[{i}].Date", "La fecha debe ser hoy o posterior.");
        }
        if (entries.Count == 0)
            ModelState.AddModelError(string.Empty, "Agregue al menos un horario.");

        if (!ModelState.IsValid)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_AddSlotsModal", BuildAddSlotsModalViewModel(userCode, month, slots, error: null));
        }

        try
        {
            var request = new CreateAvailabilityRequest(
                entries.Select(e => new AvailabilitySlotItem(e.Date!.Value, e.StartTime!)).ToList());
            await _availabilityApiClient.CreateAsync(userCode, request);
        }
        catch (ApiClientException ex)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_AddSlotsModal", BuildAddSlotsModalViewModel(userCode, month, slots, ex.Message));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var calendarModel = await BuildAvailabilityViewModelAsync(userCode, month);
        return PartialView("_AvailabilityMonth", calendarModel);
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("disponibilidad/{availabilityCode:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSlot(Guid availabilityCode, Guid userCode, string month)
    {
        string? submitError = null;
        try
        {
            await _availabilityApiClient.DeleteAsync(availabilityCode);
        }
        catch (ApiClientException ex)
        {
            submitError = ex.Message;
        }
        catch (HttpRequestException)
        {
            submitError = "Error al eliminar el horario.";
        }

        var model = await BuildAvailabilityViewModelAsync(userCode, month, submitError);
        return PartialView("_AvailabilityMonth", model);
    }

    private async Task<DoctorListViewModel> BuildDoctorListViewModelAsync(int page, string? search, string? specialtyCode)
    {
        var result = await _userApiClient.GetPageAsync(page, DirectoryPageSize, search, role: "Doctor", specialtyCode);
        var specialties = await _specialtyApiClient.GetPageAsync(1, 100, search: null);
        var activeSpecialties = specialties.Items.Where(s => s.IsActive).ToList();

        return new DoctorListViewModel(
            result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search, specialtyCode, activeSpecialties);
    }

    private async Task<DoctorAvailabilityViewModel> BuildAvailabilityViewModelAsync(Guid userCode, string? month, string? submitError = null)
    {
        string resolvedMonth = string.IsNullOrWhiteSpace(month)
            ? DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime).ToString("yyyy-MM")
            : month;
        var firstOfMonth = DateOnly.ParseExact($"{resolvedMonth}-01", "yyyy-MM-dd");
        var currentMonthFirst = new DateOnly(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

        string? error = null;
        string doctorFullName = string.Empty;
        string? doctorSpecialtyName = null;

        try
        {
            // El rol Doctor no puede llamar a /api/user/{code} (admin-only), así que su propia
            // ficha se obtiene siempre de /api/profile — igual que hace el store de rxlink-sv.
            if (User.IsInRole("Doctor"))
            {
                var profile = await _profileApiClient.GetMyProfileAsync();
                doctorFullName = $"{profile.Names} {profile.Surnames}";
                doctorSpecialtyName = profile.SpecialtyName;
            }
            else
            {
                var user = await _userApiClient.GetByCodeAsync(userCode);
                doctorFullName = $"{user.Names} {user.Surnames}";
                doctorSpecialtyName = user.SpecialtyName;
            }
        }
        catch (ApiClientException ex)
        {
            error = ex.Message;
        }

        IReadOnlyList<AvailabilityResponse> slots = [];
        try
        {
            slots = await _availabilityApiClient.GetAvailabilityAsync(userCode, resolvedMonth);
        }
        catch (ApiClientException ex)
        {
            error ??= ex.Message;
        }

        var slotsByDate = slots
            .GroupBy(s => s.Date)
            .ToDictionary(g => g.Key, g => g.OrderBy(s => s.StartTime).ToList());
        var days = MonthCalendarBuilder.BuildDays(firstOfMonth, slotsByDate);

        return new DoctorAvailabilityViewModel(
            userCode,
            doctorFullName,
            doctorSpecialtyName,
            User.IsInRole("Administrador") ? Url.Action(nameof(Index))! : "/inicio",
            resolvedMonth,
            FormatMonthLabel(firstOfMonth),
            firstOfMonth.AddMonths(-1).ToString("yyyy-MM"),
            firstOfMonth.AddMonths(1).ToString("yyyy-MM"),
            firstOfMonth > currentMonthFirst,
            days,
            error,
            submitError);
    }

    private bool IsOwnDoctorCode(Guid userCode) =>
        Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var callerCode) && callerCode == userCode;

    private static string FormatMonthLabel(DateOnly firstOfMonth)
    {
        string label = firstOfMonth.ToDateTime(TimeOnly.MinValue).ToString("MMMM yyyy", SpanishCulture);
        return char.ToUpperInvariant(label[0]) + label[1..];
    }

    private static List<SlotEntryFormViewModel> BuildEmptyRows() =>
        Enumerable.Range(0, MaxSlotRows).Select(_ => new SlotEntryFormViewModel()).ToList();

    private static AddSlotsModalViewModel BuildAddSlotsModalViewModel(
        Guid userCode, string month, List<SlotEntryFormViewModel> submittedSlots, string? error)
    {
        var rows = new List<SlotEntryFormViewModel>(submittedSlots);
        while (rows.Count < MaxSlotRows) rows.Add(new SlotEntryFormViewModel());
        if (rows.Count > MaxSlotRows) rows = rows.Take(MaxSlotRows).ToList();

        int lastFilledIndex = -1;
        for (int i = 0; i < rows.Count; i++)
        {
            if (rows[i].Date is not null || !string.IsNullOrWhiteSpace(rows[i].StartTime))
                lastFilledIndex = i;
        }
        int visibleCount = Math.Min(rows.Count, Math.Max(1, lastFilledIndex + 2));

        return new AddSlotsModalViewModel(userCode, month, rows, visibleCount, error);
    }
}

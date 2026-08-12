using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Appointments;
using RxLink.Mvc.ApiClient.Patients;
using RxLink.Mvc.ApiClient.Users;
using RxLink.Mvc.Web.ViewModels.Appointments;

namespace RxLink.Mvc.Web.Controllers;

[Authorize(Roles = "Administrador")]
[Route("citas")]
public sealed class AppointmentsController : Controller
{
    private const int PageSize = 20;
    private const int PatientSearchPageSize = 10;
    private const int DoctorDirectoryPageSize = 100;

    private readonly IAppointmentApiClient _appointmentApiClient;
    private readonly IPatientApiClient _patientApiClient;
    private readonly IUserApiClient _userApiClient;

    public AppointmentsController(
        IAppointmentApiClient appointmentApiClient,
        IPatientApiClient patientApiClient,
        IUserApiClient userApiClient)
    {
        _appointmentApiClient = appointmentApiClient;
        _patientApiClient = patientApiClient;
        _userApiClient = userApiClient;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1, DateOnly? date = null, string? statusName = null)
    {
        var model = await BuildListViewModelAsync(page, date, statusName);
        return View(model);
    }

    /// <summary>Destino htmx de los filtros de fecha/estado y de la paginación.</summary>
    [HttpGet("table")]
    public async Task<IActionResult> Table(int page = 1, DateOnly? date = null, string? statusName = null)
    {
        var model = await BuildListViewModelAsync(page, date, statusName);
        return PartialView("_Table", model);
    }

    /// <summary>Confirma el pago de una cita <c>PendientePago</c> y refresca la tabla.</summary>
    [HttpPatch("{code:guid}/confirmar-pago")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmPayment(Guid code, int page = 1, DateOnly? date = null, string? statusName = null)
    {
        string? error = null;
        try
        {
            await _appointmentApiClient.AdminConfirmPaymentAsync(code);
        }
        catch (ApiClientException ex)
        {
            error = ex.Message;
        }
        catch (HttpRequestException)
        {
            error = "Error al confirmar el pago.";
        }

        var model = await BuildListViewModelAsync(page, date, statusName, error);
        return PartialView("_Table", model);
    }

    [HttpGet("nueva")]
    public async Task<IActionResult> Nueva()
    {
        var model = await BuildNewAppointmentViewModelAsync(new AppointmentFormViewModel());
        return View(model);
    }

    /// <summary>Destino htmx del buscador de pacientes del formulario de nueva cita.</summary>
    [HttpGet("nueva/pacientes")]
    public async Task<IActionResult> PatientSearch(int page = 1, string? search = null)
    {
        AppointmentPatientSearchViewModel model;
        if (string.IsNullOrWhiteSpace(search))
        {
            model = new AppointmentPatientSearchViewModel([], page, PatientSearchPageSize, 0, 0, search);
        }
        else
        {
            var result = await _patientApiClient.GetPageAsync(page, PatientSearchPageSize, search);
            model = new AppointmentPatientSearchViewModel(
                result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search);
        }
        return PartialView("_PatientResults", model);
    }

    /// <summary>Destino htmx del selector de médico → carga las fechas disponibles.</summary>
    [HttpGet("nueva/fechas")]
    public async Task<IActionResult> Fechas(AppointmentFormViewModel form)
    {
        if (form.DoctorCode is not { } doctorCode)
            return PartialView("_AvailableDates", new AvailableDatesViewModel(null, null, ResetSlots: true));

        try
        {
            var dates = await _appointmentApiClient.GetAvailableDatesAsync(doctorCode);
            return PartialView("_AvailableDates", new AvailableDatesViewModel(dates, form.Date, ResetSlots: true));
        }
        catch (ApiClientException)
        {
            return PartialView("_AvailableDates", new AvailableDatesViewModel(null, null, "No se pudieron cargar las fechas disponibles.", ResetSlots: true));
        }
        catch (HttpRequestException)
        {
            return PartialView("_AvailableDates", new AvailableDatesViewModel(null, null, "No se pudieron cargar las fechas disponibles.", ResetSlots: true));
        }
    }

    /// <summary>Destino htmx del selector de fecha → carga los horarios disponibles.</summary>
    [HttpGet("nueva/horarios")]
    public async Task<IActionResult> Horarios(AppointmentFormViewModel form)
    {
        if (form.DoctorCode is not { } doctorCode || form.Date is not { } date)
            return PartialView("_AvailableSlots", new AvailableSlotsViewModel(null, null));

        try
        {
            var slots = await _appointmentApiClient.GetAvailableSlotsAsync(doctorCode, date);
            return PartialView("_AvailableSlots", new AvailableSlotsViewModel(slots, form.AvailabilityCode));
        }
        catch (ApiClientException)
        {
            return PartialView("_AvailableSlots", new AvailableSlotsViewModel(null, null, "No se pudieron cargar los horarios disponibles."));
        }
        catch (HttpRequestException)
        {
            return PartialView("_AvailableSlots", new AvailableSlotsViewModel(null, null, "No se pudieron cargar los horarios disponibles."));
        }
    }

    // El parámetro se llama "form" (no "model") porque los campos se envían como
    // "Form.PatientCode", "Form.DoctorCode", etc. — ver el gotcha §6.2 de la guía.
    [HttpPost("nueva")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppointmentFormViewModel form)
    {
        if (!ModelState.IsValid)
            return View("Nueva", await BuildNewAppointmentViewModelAsync(form));

        try
        {
            var request = new CreateAppointmentRequest(
                form.PatientCode!.Value,
                form.AvailabilityCode!.Value,
                form.ConsultationTypeCode!.Value);
            await _appointmentApiClient.CreateAsync(request);
        }
        catch (ApiClientException ex)
        {
            return View("Nueva", await BuildNewAppointmentViewModelAsync(form, ex.Message));
        }
        catch (HttpRequestException)
        {
            return View("Nueva", await BuildNewAppointmentViewModelAsync(form, "No se pudo crear la cita."));
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<AppointmentListViewModel> BuildListViewModelAsync(
        int page, DateOnly? date, string? statusName, string? error = null)
    {
        var result = await _appointmentApiClient.GetAdminAppointmentsAsync(page, PageSize, date, statusName);
        var totalPages = (int)Math.Ceiling(result.Total / (double)PageSize);
        return new AppointmentListViewModel(result.Items, result.Page, result.PageSize, result.Total, totalPages, date, statusName, error);
    }

    private async Task<NewAppointmentViewModel> BuildNewAppointmentViewModelAsync(
        AppointmentFormViewModel form, string? error = null)
    {
        UserResponse[] doctors = [];
        IReadOnlyList<ConsultationTypeItem> consultationTypes = [];

        try
        {
            var page = await _userApiClient.GetPageAsync(1, DoctorDirectoryPageSize, search: null, role: "Doctor", specialtyCode: null);
            doctors = page.Items.Where(u => u.IsActive).ToArray();
        }
        catch (ApiClientException ex)
        {
            error = string.IsNullOrWhiteSpace(error) ? ex.Message : $"{error} {ex.Message}";
        }
        catch (HttpRequestException)
        {
            error ??= "No se pudieron cargar los médicos.";
        }

        try
        {
            consultationTypes = await _appointmentApiClient.GetConsultationTypesAsync();
        }
        catch (ApiClientException ex)
        {
            error = string.IsNullOrWhiteSpace(error) ? ex.Message : $"{error} {ex.Message}";
        }
        catch (HttpRequestException)
        {
            error ??= "No se pudieron cargar los tipos de consulta.";
        }

        AvailableDatesViewModel? dates = null;
        if (form.DoctorCode is { } doctorCode)
        {
            try
            {
                var data = await _appointmentApiClient.GetAvailableDatesAsync(doctorCode);
                dates = new AvailableDatesViewModel(data, form.Date);
            }
            catch (ApiClientException ex)
            {
                dates = new AvailableDatesViewModel(null, form.Date, ex.Message);
            }
            catch (HttpRequestException)
            {
                dates = new AvailableDatesViewModel(null, form.Date, "No se pudieron cargar las fechas disponibles.");
            }
        }

        AvailableSlotsViewModel? slots = null;
        if (form.DoctorCode is { } dc && form.Date is { } dt)
        {
            try
            {
                var data = await _appointmentApiClient.GetAvailableSlotsAsync(dc, dt);
                slots = new AvailableSlotsViewModel(data, form.AvailabilityCode);
            }
            catch (ApiClientException ex)
            {
                slots = new AvailableSlotsViewModel(null, form.AvailabilityCode, ex.Message);
            }
            catch (HttpRequestException)
            {
                slots = new AvailableSlotsViewModel(null, form.AvailabilityCode, "No se pudieron cargar los horarios disponibles.");
            }
        }

        return new NewAppointmentViewModel(
            form,
            new AppointmentPatientSearchViewModel([], 1, PatientSearchPageSize, 0, 0, null),
            doctors,
            consultationTypes,
            dates,
            slots,
            error);
    }
}

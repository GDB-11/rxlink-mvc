using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Lookups;
using RxLink.Mvc.ApiClient.Persons;
using RxLink.Mvc.ApiClient.Users;
using RxLink.Mvc.Web.ViewModels.Users;

namespace RxLink.Mvc.Web.Controllers;

[Authorize(Roles = "Administrador")]
[Route("usuarios")]
public sealed class UsersController : Controller
{
    private const int PageSize = 20;
    private const int PersonPickerPageSize = 8;

    private readonly IUserApiClient _userApiClient;
    private readonly IPersonApiClient _personApiClient;
    private readonly ILookupsApiClient _lookupsApiClient;

    public UsersController(IUserApiClient userApiClient, IPersonApiClient personApiClient, ILookupsApiClient lookupsApiClient)
    {
        _userApiClient = userApiClient;
        _personApiClient = personApiClient;
        _lookupsApiClient = lookupsApiClient;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1, string? search = null)
    {
        var model = await BuildListViewModelAsync(page, search);
        return View(model);
    }

    /// <summary>Destino htmx para el buscador y los controles de paginación.</summary>
    [HttpGet("table")]
    public async Task<IActionResult> Table(int page = 1, string? search = null)
    {
        var model = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", model);
    }

    [HttpGet("form")]
    public async Task<IActionResult> Form(
        Guid? code = null,
        Guid? personCode = null,
        string? personDisplayName = null,
        string? personDocumentSummary = null,
        string? roleName = null,
        Guid? specialtyCode = null,
        string? username = null,
        string? email = null,
        string? licenseNumber = null,
        int page = 1,
        string? search = null)
    {
        var form = new UserFormViewModel
        {
            UserCode = code,
            PersonCode = personCode,
            PersonDisplayName = personDisplayName,
            PersonDocumentSummary = personDocumentSummary,
            RoleName = roleName ?? string.Empty,
            SpecialtyCode = specialtyCode,
            Username = username ?? string.Empty,
            Email = email ?? string.Empty,
            LicenseNumber = licenseNumber,
        };
        return PartialView("_FormModal", await BuildFormModalViewModelAsync(form, page, search));
    }

    /// <summary>Buscador de personas embebido (modo creación) — devuelve solo la lista de resultados.</summary>
    [HttpGet("person-search")]
    public async Task<IActionResult> PersonSearch(string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return PartialView("_PersonPickerResults", new PersonPickerViewModel(null, null, null, q, [], false));
        }

        var page = await _personApiClient.GetAvailableAsync(
            1, PersonPickerPageSize, q.Trim(), excludeLinkedUsers: true, excludeLinkedPatients: false);
        var results = page.Items.Select(ToPickerResult).ToArray();
        return PartialView("_PersonPickerResults", new PersonPickerViewModel(null, null, null, q, results, results.Length == 0));
    }

    [HttpGet("person-select")]
    public IActionResult PersonSelect(Guid personCode, string names, string surnames, string? documentSummary) =>
        PartialView("_PersonPicker", new PersonPickerViewModel(personCode, $"{surnames}, {names}", documentSummary, null, [], false));

    [HttpGet("person-clear")]
    public IActionResult PersonClear() =>
        PartialView("_PersonPicker", new PersonPickerViewModel(null, null, null, null, [], false));

    // El parámetro se llama "form" (no "model") porque los campos de la vista se envían
    // como "Form.Username", etc. — ver la nota equivalente en SpecialtiesController.
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel form, int page, string? search)
    {
        if (form.PersonCode is null)
        {
            ModelState.AddModelError(string.Empty, "Seleccione una persona para continuar.");
        }
        if (string.IsNullOrWhiteSpace(form.Password))
        {
            ModelState.AddModelError("Form.Password", "La contraseña es obligatoria.");
        }

        return await SaveAsync(form, page, search, () => _userApiClient.CreateAsync(new CreateUserRequestBody(
            form.PersonCode ?? Guid.Empty,
            form.RoleName,
            form.SpecialtyCode,
            form.Username.Trim(),
            form.Email.Trim(),
            form.Password!,
            string.IsNullOrWhiteSpace(form.LicenseNumber) ? null : form.LicenseNumber.Trim())));
    }

    [HttpPut("{code:guid}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Update(Guid code, UserFormViewModel form, int page, string? search)
    {
        form.UserCode = code;
        return SaveAsync(form, page, search, () => _userApiClient.UpdateAsync(code, new UpdateUserRequestBody(
            form.RoleName,
            form.SpecialtyCode,
            form.Username.Trim(),
            form.Email.Trim(),
            string.IsNullOrWhiteSpace(form.LicenseNumber) ? null : form.LicenseNumber.Trim())));
    }

    [HttpGet("{code:guid}/deactivate-confirm")]
    public IActionResult DeactivateConfirm(Guid code, string fullName, int page = 1, string? search = null) =>
        PartialView("_DeactivateConfirmModal", new UserConfirmModalViewModel(new UserConfirmViewModel(code, fullName), page, search));

    [HttpGet("{code:guid}/activate-confirm")]
    public IActionResult ActivateConfirm(Guid code, string fullName, int page = 1, string? search = null) =>
        PartialView("_ActivateConfirmModal", new UserConfirmModalViewModel(new UserConfirmViewModel(code, fullName), page, search));

    [HttpPatch("{code:guid}/deactivate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Deactivate(Guid code, string fullName, int page, string? search) =>
        ToggleStatusAsync(code, fullName, page, search, "_DeactivateConfirmModal", "Error al desactivar usuario.",
            () => _userApiClient.DeactivateAsync(code));

    [HttpPatch("{code:guid}/activate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Activate(Guid code, string fullName, int page, string? search) =>
        ToggleStatusAsync(code, fullName, page, search, "_ActivateConfirmModal", "Error al activar usuario.",
            () => _userApiClient.ActivateAsync(code));

    private async Task<UserListViewModel> BuildListViewModelAsync(int page, string? search)
    {
        var result = await _userApiClient.GetPageAsync(page, PageSize, search, role: null, specialtyCode: null);
        return new UserListViewModel(result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search);
    }

    private async Task<UserFormModalViewModel> BuildFormModalViewModelAsync(UserFormViewModel form, int page, string? search)
    {
        var lookups = await _lookupsApiClient.GetUserLookupsAsync();
        var picker = form.PersonCode is Guid code
            ? new PersonPickerViewModel(code, form.PersonDisplayName, form.PersonDocumentSummary, null, [], false)
            : new PersonPickerViewModel(null, null, null, null, [], false);
        return new UserFormModalViewModel(form, picker, lookups.Roles, lookups.Specialties, page, search);
    }

    private static PersonPickerResultViewModel ToPickerResult(PersonResponse p) => new(
        p.PersonCode,
        p.Names,
        p.Surnames,
        p.DocumentTypeName is not null && p.DocumentNumber is not null
            ? $"{p.DocumentTypeName} {p.DocumentNumber}"
            : "Sin documento registrado");

    private async Task<IActionResult> SaveAsync(
        UserFormViewModel model,
        int page,
        string? search,
        Func<Task> save)
    {
        if (!ModelState.IsValid)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_FormModal", await BuildFormModalViewModelAsync(model, page, search));
        }

        try
        {
            await save();
        }
        catch (ApiClientException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_FormModal", await BuildFormModalViewModelAsync(model, page, search));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", listModel);
    }

    private async Task<IActionResult> ToggleStatusAsync(
        Guid code,
        string fullName,
        int page,
        string? search,
        string confirmPartialName,
        string errorMessage,
        Func<Task> toggle)
    {
        try
        {
            await toggle();
        }
        catch (ApiClientException ex)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            var confirmModel = new UserConfirmViewModel(code, fullName, ex.Message);
            return PartialView(confirmPartialName, new UserConfirmModalViewModel(confirmModel, page, search));
        }
        catch (HttpRequestException)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            var confirmModel = new UserConfirmViewModel(code, fullName, errorMessage);
            return PartialView(confirmPartialName, new UserConfirmModalViewModel(confirmModel, page, search));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", listModel);
    }
}

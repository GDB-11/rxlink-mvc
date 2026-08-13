using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Allergies;
using RxLink.Mvc.ApiClient.Diagnostics;
using RxLink.Mvc.ApiClient.Lookups;
using RxLink.Mvc.ApiClient.Patients;
using RxLink.Mvc.ApiClient.Persons;
using RxLink.Mvc.ApiClient.Prescriptions;
using RxLink.Mvc.Web.ViewModels.Patients;
using RxLink.Mvc.Web.ViewModels.Users;

namespace RxLink.Mvc.Web.Controllers;

[Authorize(Roles = "Doctor,Enfermero")]
[Route("pacientes")]
public sealed partial class PatientsController : Controller
{
    private const int PageSize = 20;
    private const int PersonPickerPageSize = 8;
    private const int DiagnosticsPageSize = 10;
    private const int AllergyPickerPageSize = 10;
    private const int MaxPrescriptionLines = 8;

    private readonly IPatientApiClient _patientApiClient;
    private readonly IPersonApiClient _personApiClient;
    private readonly IDiagnosticApiClient _diagnosticApiClient;
    private readonly IPrescriptionApiClient _prescriptionApiClient;
    private readonly IAllergyApiClient _allergyApiClient;
    private readonly ILookupsApiClient _lookupsApiClient;

    public PatientsController(
        IPatientApiClient patientApiClient,
        IPersonApiClient personApiClient,
        IDiagnosticApiClient diagnosticApiClient,
        IPrescriptionApiClient prescriptionApiClient,
        IAllergyApiClient allergyApiClient,
        ILookupsApiClient lookupsApiClient)
    {
        _patientApiClient = patientApiClient;
        _personApiClient = personApiClient;
        _diagnosticApiClient = diagnosticApiClient;
        _prescriptionApiClient = prescriptionApiClient;
        _allergyApiClient = allergyApiClient;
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
    public IActionResult Form(int page = 1, string? search = null) =>
        PartialView("_FormModal", BuildFormModalViewModel(new PatientFormViewModel(), page, search));

    /// <summary>Buscador de personas embebido — devuelve solo la lista de resultados.</summary>
    [HttpGet("person-search")]
    public async Task<IActionResult> PersonSearch(string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return PartialView("_PersonPickerResults", new PersonPickerViewModel(null, null, null, q, [], false));
        }

        var page = await _personApiClient.GetAvailableAsync(
            1, PersonPickerPageSize, q.Trim(), excludeLinkedUsers: false, excludeLinkedPatients: true);
        var results = page.Items.Select(ToPickerResult).ToArray();
        return PartialView("_PersonPickerResults", new PersonPickerViewModel(null, null, null, q, results, results.Length == 0));
    }

    [HttpGet("person-select")]
    public IActionResult PersonSelect(Guid personCode, string names, string surnames, string? documentSummary) =>
        PartialView("_PersonPicker", new PersonPickerViewModel(personCode, $"{surnames}, {names}", documentSummary, null, [], false));

    [HttpGet("person-clear")]
    public IActionResult PersonClear() =>
        PartialView("_PersonPicker", new PersonPickerViewModel(null, null, null, null, [], false));

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PatientFormViewModel form, int page, string? search)
    {
        if (form.PersonCode is null)
        {
            ModelState.AddModelError(string.Empty, "Seleccione una persona para continuar.");
        }

        if (!ModelState.IsValid)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_FormModal", BuildFormModalViewModel(form, page, search));
        }

        try
        {
            await _patientApiClient.CreateAsync(new CreatePatientRequestBody(form.PersonCode!.Value));
        }
        catch (ApiClientException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_FormModal", BuildFormModalViewModel(form, page, search));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", listModel);
    }

    [HttpGet("{code:guid}/deactivate-confirm")]
    public IActionResult DeactivateConfirm(Guid code, string fullName, int page = 1, string? search = null) =>
        PartialView("_DeactivateConfirmModal", new PatientConfirmModalViewModel(new PatientConfirmViewModel(code, fullName), page, search));

    [HttpGet("{code:guid}/activate-confirm")]
    public IActionResult ActivateConfirm(Guid code, string fullName, int page = 1, string? search = null) =>
        PartialView("_ActivateConfirmModal", new PatientConfirmModalViewModel(new PatientConfirmViewModel(code, fullName), page, search));

    [HttpPatch("{code:guid}/deactivate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Deactivate(Guid code, string fullName, int page, string? search) =>
        ToggleStatusAsync(code, fullName, page, search, "_DeactivateConfirmModal", "Error al desactivar paciente.",
            () => _patientApiClient.DeactivateAsync(code));

    [HttpPatch("{code:guid}/activate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Activate(Guid code, string fullName, int page, string? search) =>
        ToggleStatusAsync(code, fullName, page, search, "_ActivateConfirmModal", "Error al activar paciente.",
            () => _patientApiClient.ActivateAsync(code));

    private async Task<PatientListViewModel> BuildListViewModelAsync(int page, string? search)
    {
        var result = await _patientApiClient.GetPageAsync(page, PageSize, search);
        return new PatientListViewModel(result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search);
    }

    private static PatientFormModalViewModel BuildFormModalViewModel(PatientFormViewModel form, int page, string? search)
    {
        var picker = form.PersonCode is Guid code
            ? new PersonPickerViewModel(code, form.PersonDisplayName, form.PersonDocumentSummary, null, [], false)
            : new PersonPickerViewModel(null, null, null, null, [], false);
        return new PatientFormModalViewModel(form, picker, page, search);
    }

    private static PersonPickerResultViewModel ToPickerResult(PersonResponse p) => new(
        p.PersonCode,
        p.Names,
        p.Surnames,
        p.DocumentTypeName is not null && p.DocumentNumber is not null
            ? $"{p.DocumentTypeName} {p.DocumentNumber}"
            : "Sin documento registrado");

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
            var confirmModel = new PatientConfirmViewModel(code, fullName, ex.Message);
            return PartialView(confirmPartialName, new PatientConfirmModalViewModel(confirmModel, page, search));
        }
        catch (HttpRequestException)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            var confirmModel = new PatientConfirmViewModel(code, fullName, errorMessage);
            return PartialView(confirmPartialName, new PatientConfirmModalViewModel(confirmModel, page, search));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", listModel);
    }
}

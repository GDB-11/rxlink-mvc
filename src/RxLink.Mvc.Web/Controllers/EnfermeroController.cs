using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Diagnostics;
using RxLink.Mvc.ApiClient.Patients;
using RxLink.Mvc.ApiClient.Prescriptions;
using RxLink.Mvc.Web.ViewModels.Patients;

namespace RxLink.Mvc.Web.Controllers;

/// <summary>
/// Vista de solo lectura del historial clínico para el rol Enfermero — reutiliza los
/// mismos partials de perfil médico que <see cref="PatientsController"/>
/// (Views/Patients/_ProfileHeader, _AllergiesSection, _DiagnosticsSection, etc.) vía ruta
/// explícita, ya que esos partials están en la carpeta de vistas de otro controlador.
/// Las acciones que esos partials invocan sin controlador explícito (p. ej. "DiagnosticsTable")
/// resuelven al controlador ambiente de la petición actual — por eso los nombres de acción
/// aquí coinciden con los de PatientsController.
/// </summary>
[Authorize(Roles = "Enfermero")]
[Route("enfermero")]
public sealed class EnfermeroController : Controller
{
    private const int PageSize = 20;
    private const int DiagnosticsPageSize = 10;

    private readonly IPatientApiClient _patientApiClient;
    private readonly IDiagnosticApiClient _diagnosticApiClient;
    private readonly IPrescriptionApiClient _prescriptionApiClient;

    public EnfermeroController(
        IPatientApiClient patientApiClient,
        IDiagnosticApiClient diagnosticApiClient,
        IPrescriptionApiClient prescriptionApiClient)
    {
        _patientApiClient = patientApiClient;
        _diagnosticApiClient = diagnosticApiClient;
        _prescriptionApiClient = prescriptionApiClient;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? search = null, int page = 1)
    {
        var model = await BuildListViewModelAsync(search, page);
        return View(model);
    }

    /// <summary>Destino htmx del buscador — solo consulta la API cuando hay texto de búsqueda.</summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search(string? search = null, int page = 1)
    {
        var model = await BuildListViewModelAsync(search, page);
        return PartialView("_Results", model);
    }

    private async Task<PatientListViewModel> BuildListViewModelAsync(string? search, int page)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return new PatientListViewModel([], page, PageSize, 0, 0, search);
        }

        var result = await _patientApiClient.GetPageAsync(page, PageSize, search);
        return new PatientListViewModel(result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search);
    }

    [HttpGet("pacientes/{code:guid}")]
    public async Task<IActionResult> Historial(Guid code)
    {
        var model = await BuildProfileViewModelAsync(code);
        return View(model);
    }

    [HttpGet("pacientes/{code:guid}/diagnostics")]
    public async Task<IActionResult> DiagnosticsTable(Guid code, int page = 1)
    {
        var model = await BuildDiagnosticListViewModelAsync(code, page);
        return PartialView("~/Views/Patients/_DiagnosticsSection.cshtml", model);
    }

    [HttpGet("pacientes/{code:guid}/prescriptions/{prescriptionCode:guid}/detail")]
    public async Task<IActionResult> PrescriptionDetailPanel(Guid code, Guid prescriptionCode)
    {
        var prescription = await _prescriptionApiClient.GetByCodeAsync(prescriptionCode);
        return PartialView("~/Views/Patients/_PrescriptionDetailPanel.cshtml", prescription);
    }

    [HttpGet("pacientes/{code:guid}/prescriptions/{prescriptionCode:guid}/dispense-confirm")]
    public IActionResult PrescriptionDispenseConfirm(Guid code, Guid prescriptionCode, Guid diagnosticCode, int page = 1) =>
        PartialView("~/Views/Patients/_PrescriptionDispenseConfirmModal.cshtml", new PrescriptionConfirmViewModel(code, diagnosticCode, prescriptionCode, page));

    [HttpPatch("pacientes/{code:guid}/prescriptions/{prescriptionCode:guid}/dispense")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PrescriptionDispense(Guid code, Guid prescriptionCode, Guid diagnosticCode, int page)
    {
        try
        {
            await _prescriptionApiClient.DispenseAsync(prescriptionCode);
        }
        catch (ApiClientException ex)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("~/Views/Patients/_PrescriptionDispenseConfirmModal.cshtml",
                new PrescriptionConfirmViewModel(code, diagnosticCode, prescriptionCode, page, ex.Message));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        return PartialView("~/Views/Patients/_DiagnosticsSection.cshtml", await BuildDiagnosticListViewModelAsync(code, page));
    }

    private async Task<PatientProfileViewModel> BuildProfileViewModelAsync(Guid code)
    {
        PatientResponse? patient = null;
        DiagnosticListViewModel? diagnostics = null;
        string? error = null;
        try
        {
            patient = await _patientApiClient.GetByCodeAsync(code);
            diagnostics = await BuildDiagnosticListViewModelAsync(code, 1);
        }
        catch (ApiClientException ex)
        {
            error = ex.Message;
        }
        catch (HttpRequestException)
        {
            error = "Error al cargar el historial clínico.";
        }

        return new PatientProfileViewModel(patient, diagnostics, IsDoctor: false, IsNurse: true, error);
    }

    private async Task<DiagnosticListViewModel> BuildDiagnosticListViewModelAsync(Guid patientCode, int page)
    {
        try
        {
            var result = await _diagnosticApiClient.GetPageAsync(patientCode, page, DiagnosticsPageSize);
            return new DiagnosticListViewModel(result.Items, result.Page, result.TotalPages, result.TotalCount, patientCode, IsDoctor: false, IsNurse: true);
        }
        catch (ApiClientException ex)
        {
            return new DiagnosticListViewModel([], page, 0, 0, patientCode, IsDoctor: false, IsNurse: true, ex.Message);
        }
    }
}

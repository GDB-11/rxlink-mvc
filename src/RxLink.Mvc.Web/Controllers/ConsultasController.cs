using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Appointments;
using RxLink.Mvc.ApiClient.Diagnostics;
using RxLink.Mvc.ApiClient.Lookups;
using RxLink.Mvc.ApiClient.Prescriptions;
using RxLink.Mvc.Web.ViewModels.Consultas;

namespace RxLink.Mvc.Web.Controllers;

[Authorize(Roles = "Doctor")]
[Route("consultas")]
public sealed partial class ConsultasController : Controller
{
    private const int PageSize = 10;
    private const int MaxPrescriptionLines = 8;

    private readonly IAppointmentApiClient _appointmentApiClient;
    private readonly IDiagnosticApiClient _diagnosticApiClient;
    private readonly IPrescriptionApiClient _prescriptionApiClient;
    private readonly ILookupsApiClient _lookupsApiClient;

    public ConsultasController(
        IAppointmentApiClient appointmentApiClient,
        IDiagnosticApiClient diagnosticApiClient,
        IPrescriptionApiClient prescriptionApiClient,
        ILookupsApiClient lookupsApiClient)
    {
        _appointmentApiClient = appointmentApiClient;
        _diagnosticApiClient = diagnosticApiClient;
        _prescriptionApiClient = prescriptionApiClient;
        _lookupsApiClient = lookupsApiClient;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? date = null, string? statusName = null, int page = 1)
    {
        var model = await BuildListViewModelAsync(date, statusName, page);
        return View(model);
    }

    /// <summary>Destino htmx de los filtros y la paginación.</summary>
    [HttpGet("table")]
    public async Task<IActionResult> Table(string? date = null, string? statusName = null, int page = 1)
    {
        var model = await BuildListViewModelAsync(date, statusName, page);
        return PartialView("_Table", model);
    }

    [HttpGet("{code:guid}/noshow-confirm")]
    public async Task<IActionResult> NoShowConfirmRow(Guid code) =>
        PartialView("_Row", new ConsultationRowViewModel(await _appointmentApiClient.GetByCodeAsync(code), Confirming: true));

    [HttpGet("{code:guid}/noshow-cancel")]
    public async Task<IActionResult> NoShowCancelRow(Guid code) =>
        PartialView("_Row", new ConsultationRowViewModel(await _appointmentApiClient.GetByCodeAsync(code), Confirming: false));

    [HttpPatch("{code:guid}/noshow")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NoShow(Guid code)
    {
        string? error = null;
        try
        {
            await _appointmentApiClient.NoShowAsync(code);
        }
        catch (ApiClientException ex)
        {
            error = ex.Message;
        }
        catch (HttpRequestException)
        {
            error = "Error al marcar inasistencia.";
        }

        var item = await _appointmentApiClient.GetByCodeAsync(code);
        return PartialView("_Row", new ConsultationRowViewModel(item, Confirming: false, error));
    }

    private async Task<ConsultationListViewModel> BuildListViewModelAsync(string? date, string? statusName, int page)
    {
        DateOnly? parsedDate = DateOnly.TryParse(date, out var d) ? d : null;
        var result = await _appointmentApiClient.GetDoctorAppointmentsAsync(
            page, PageSize, parsedDate, string.IsNullOrWhiteSpace(statusName) ? null : statusName);
        return new ConsultationListViewModel(result.Items, result.Total, result.Page, result.PageSize, date, statusName);
    }
}

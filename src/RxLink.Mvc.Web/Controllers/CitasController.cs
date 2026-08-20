using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Appointments;
using RxLink.Mvc.ApiClient.Availability;
using RxLink.Mvc.ApiClient.Lookups;
using RxLink.Mvc.ApiClient.Patients;
using RxLink.Mvc.ApiClient.Users;
using RxLink.Mvc.Web.ViewModels.Citas;

namespace RxLink.Mvc.Web.Controllers;

[Authorize(Roles = "Administrador")]
[Route("citas")]
public sealed partial class CitasController : Controller
{
    private const int PageSize = 10;
    private const int SearchPageSize = 8;

    private readonly IAppointmentApiClient _appointmentApiClient;
    private readonly IPatientApiClient _patientApiClient;
    private readonly IUserApiClient _userApiClient;
    private readonly IAvailabilityApiClient _availabilityApiClient;
    private readonly ILookupsApiClient _lookupsApiClient;

    public CitasController(
        IAppointmentApiClient appointmentApiClient,
        IPatientApiClient patientApiClient,
        IUserApiClient userApiClient,
        IAvailabilityApiClient availabilityApiClient,
        ILookupsApiClient lookupsApiClient)
    {
        _appointmentApiClient = appointmentApiClient;
        _patientApiClient = patientApiClient;
        _userApiClient = userApiClient;
        _availabilityApiClient = availabilityApiClient;
        _lookupsApiClient = lookupsApiClient;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? patientSearch = null, string? date = null, string? statusName = null, int page = 1)
    {
        var model = await BuildListViewModelAsync(patientSearch, date, statusName, page);
        return View(model);
    }

    /// <summary>Destino htmx para los filtros y la paginación.</summary>
    [HttpGet("table")]
    public async Task<IActionResult> Table(string? patientSearch = null, string? date = null, string? statusName = null, int page = 1)
    {
        var model = await BuildListViewModelAsync(patientSearch, date, statusName, page);
        return PartialView("_Table", model);
    }

    /// <summary>Abre el modal Seguro/Particular — destino htmx del botón "Marcar pagado" (ver ConfirmPaymentModal.svelte).</summary>
    [HttpGet("{code:guid}/confirm-payment-modal")]
    public async Task<IActionResult> ConfirmPaymentModal(
        Guid code, string paymentMode = "particular", Guid? insuranceCode = null,
        string? patientSearch = null, string? date = null, string? statusName = null, int page = 1)
    {
        var insurances = await LoadInsurancesAsync();
        var model = new CitasConfirmPaymentViewModel(code, paymentMode, insuranceCode, insurances, null, patientSearch, date, statusName, page);
        return PartialView("_ConfirmPaymentModal", model);
    }

    [HttpPatch("{code:guid}/confirm-payment")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmPayment(
        Guid code, string paymentMode, Guid? insuranceCode,
        string? patientSearch, string? date, string? statusName, int page)
    {
        try
        {
            await _appointmentApiClient.AdminConfirmPaymentAsync(code, paymentMode == "insurance" ? insuranceCode : null);
        }
        catch (ApiClientException ex)
        {
            return await ReopenConfirmPaymentModalAsync(code, paymentMode, insuranceCode, ex.Message, patientSearch, date, statusName, page);
        }
        catch (HttpRequestException)
        {
            return await ReopenConfirmPaymentModalAsync(code, paymentMode, insuranceCode, "Error al confirmar el pago.", patientSearch, date, statusName, page);
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(patientSearch, date, statusName, page);
        return PartialView("_Table", listModel);
    }

    [HttpPatch("{code:guid}/revert-payment")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> RevertPayment(Guid code, string? patientSearch, string? date, string? statusName, int page) =>
        TogglePaymentAsync(patientSearch, date, statusName, page, () => _appointmentApiClient.AdminRevertPaymentAsync(code));

    private async Task<IActionResult> ReopenConfirmPaymentModalAsync(
        Guid code, string paymentMode, Guid? insuranceCode, string error,
        string? patientSearch, string? date, string? statusName, int page)
    {
        var insurances = await LoadInsurancesAsync();
        Response.Headers.Append("HX-Retarget", "#modal");
        Response.Headers.Append("HX-Reswap", "innerHTML");
        var model = new CitasConfirmPaymentViewModel(code, paymentMode, insuranceCode, insurances, error, patientSearch, date, statusName, page);
        return PartialView("_ConfirmPaymentModal", model);
    }

    private async Task<InsuranceLookupItemResponse[]> LoadInsurancesAsync()
    {
        var lookups = await _lookupsApiClient.GetAppointmentLookupsAsync();
        return lookups.Insurances;
    }

    private async Task<IActionResult> TogglePaymentAsync(string? patientSearch, string? date, string? statusName, int page, Func<Task> toggle)
    {
        string? error = null;
        try
        {
            await toggle();
        }
        catch (ApiClientException ex)
        {
            error = ex.Message;
        }
        catch (HttpRequestException)
        {
            error = "Error al actualizar el pago.";
        }

        var model = await BuildListViewModelAsync(patientSearch, date, statusName, page);
        if (error is not null) model = model with { Error = error };
        return PartialView("_Table", model);
    }

    private async Task<AppointmentListViewModel> BuildListViewModelAsync(string? patientSearch, string? date, string? statusName, int page)
    {
        DateOnly? parsedDate = DateOnly.TryParse(date, out var d) ? d : null;
        var result = await _appointmentApiClient.GetAdminAppointmentsAsync(
            page, PageSize, parsedDate, string.IsNullOrWhiteSpace(statusName) ? null : statusName, patientSearch);
        return new AppointmentListViewModel(result.Items, result.Total, result.Page, result.PageSize, patientSearch, date, statusName);
    }
}

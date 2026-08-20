using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Appointments;
using RxLink.Mvc.ApiClient.Auth;
using RxLink.Mvc.ApiClient.Lookups;
using RxLink.Mvc.ApiClient.Patients;
using RxLink.Mvc.ApiClient.Prescriptions;
using RxLink.Mvc.Web.Models;
using RxLink.Mvc.Web.ViewModels.Inicio;

namespace RxLink.Mvc.Web.Controllers;

public class HomeController : Controller
{
    private const int NursePatientPageSize = 20;

    private readonly IAppointmentApiClient _appointmentApiClient;
    private readonly IPrescriptionApiClient _prescriptionApiClient;
    private readonly IPatientApiClient _patientApiClient;
    private readonly ILookupsApiClient _lookupsApiClient;

    public HomeController(
        IAppointmentApiClient appointmentApiClient,
        IPrescriptionApiClient prescriptionApiClient,
        IPatientApiClient patientApiClient,
        ILookupsApiClient lookupsApiClient)
    {
        _appointmentApiClient = appointmentApiClient;
        _prescriptionApiClient = prescriptionApiClient;
        _patientApiClient = patientApiClient;
        _lookupsApiClient = lookupsApiClient;
    }

    [AllowAnonymous]
    public IActionResult Index()
    {
        return User.Identity?.IsAuthenticated == true
            ? RedirectToAction(nameof(Inicio))
            : RedirectToAction(nameof(AuthController.Login), "Auth");
    }

    [Authorize]
    [HttpGet("inicio")]
    public async Task<IActionResult> Inicio()
    {
        AdminDashboardViewModel? admin = null;
        DoctorDashboardViewModel? doctor = null;
        NurseDashboardViewModel? nurse = null;

        if (User.IsInRole("Administrador")) admin = await BuildAdminDashboardAsync();
        else if (User.IsInRole("Doctor")) doctor = await BuildDoctorDashboardAsync();
        else if (User.IsInRole("Enfermero")) nurse = await BuildNurseDashboardAsync();

        return View(new InicioViewModel(admin, doctor, nurse));
    }

    /// <summary>Abre el modal Seguro/Particular — destino htmx del botón "Confirmar pago" (ver ConfirmPaymentModal.svelte).</summary>
    [HttpGet("inicio/pagos/{code:guid}/confirmar-modal")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ConfirmPaymentModal(Guid code, string paymentMode = "particular", Guid? insuranceCode = null)
    {
        var insurances = await LoadInsurancesAsync();
        var model = new AdminConfirmPaymentViewModel(code, paymentMode, insuranceCode, insurances, null);
        return PartialView("_ConfirmPaymentModal", model);
    }

    /// <summary>Destino htmx del botón "Confirmar" del modal — revalida y devuelve todo el panel de administrador.</summary>
    [HttpPatch("inicio/pagos/{code:guid}/confirmar")]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmPayment(Guid code, string paymentMode, Guid? insuranceCode)
    {
        try
        {
            await _appointmentApiClient.AdminConfirmPaymentAsync(code, paymentMode == "insurance" ? insuranceCode : null);
        }
        catch (ApiClientException ex)
        {
            return await ReopenConfirmPaymentModalAsync(code, paymentMode, insuranceCode, ex.Message);
        }
        catch (HttpRequestException)
        {
            return await ReopenConfirmPaymentModalAsync(code, paymentMode, insuranceCode, "Error al confirmar el pago.");
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var model = await BuildAdminDashboardAsync();
        return PartialView("_AdminDashboard", model);
    }

    private async Task<IActionResult> ReopenConfirmPaymentModalAsync(Guid code, string paymentMode, Guid? insuranceCode, string error)
    {
        var insurances = await LoadInsurancesAsync();
        Response.Headers.Append("HX-Retarget", "#modal");
        Response.Headers.Append("HX-Reswap", "innerHTML");
        var model = new AdminConfirmPaymentViewModel(code, paymentMode, insuranceCode, insurances, error);
        return PartialView("_ConfirmPaymentModal", model);
    }

    private async Task<InsuranceLookupItemResponse[]> LoadInsurancesAsync()
    {
        var lookups = await _lookupsApiClient.GetAppointmentLookupsAsync();
        return lookups.Insurances;
    }

    /// <summary>Destino htmx del buscador de pacientes del panel de enfermería.</summary>
    [HttpGet("inicio/pacientes")]
    [Authorize(Roles = "Enfermero")]
    public async Task<IActionResult> PatientSearch(int page = 1, string? search = null)
    {
        var model = await BuildPatientSearchAsync(page, search);
        return PartialView("_NursePatientResults", model);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private async Task<AdminDashboardViewModel> BuildAdminDashboardAsync(string? confirmError = null)
    {
        var today = DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime);
        var fullName = User.FindFirst(RxLinkClaimTypes.FullName)?.Value ?? string.Empty;
        string? error = confirmError;
        AppointmentResponse[] todayAppointments = [];

        try
        {
            var page = await _appointmentApiClient.GetAdminAppointmentsAsync(1, 50, today);
            todayAppointments = page.Items;
        }
        catch (ApiClientException ex)
        {
            error = error is null ? ex.Message : $"{error} {ex.Message}";
        }
        catch (HttpRequestException)
        {
            error ??= "No se pudieron cargar las citas de hoy.";
        }

        var confirmedToday = todayAppointments.Where(a => a.StatusName == "Confirmado").ToList();
        var pendingPayments = todayAppointments.Where(a => a.StatusName == "PendientePago").Take(5).ToList();

        var upcomingConfirmed = confirmedToday.ToList();
        if (upcomingConfirmed.Count < 5)
        {
            try
            {
                var backfill = await _appointmentApiClient.GetAdminAppointmentsAsync(
                    1, 5 - upcomingConfirmed.Count, statusName: "Confirmado");
                foreach (var item in backfill.Items)
                {
                    if (upcomingConfirmed.All(a => a.AppointmentCode != item.AppointmentCode))
                        upcomingConfirmed.Add(item);
                }
            }
            catch (ApiClientException)
            {
                // El panel de "próximas citas" simplemente queda más corto — no bloquea el resto del dashboard.
            }
            catch (HttpRequestException)
            {
            }
        }
        upcomingConfirmed = upcomingConfirmed.OrderBy(a => a.ScheduledAt).Take(5).ToList();

        var kpis = new List<DashboardKpiItem>
        {
            new("Citas hoy", todayAppointments.Length.ToString(), "bg-teal-50 dark:bg-teal-900/20"),
            new("Confirmadas", confirmedToday.Count.ToString(), "bg-teal-50 dark:bg-teal-900/20"),
            new("Pendientes de pago", pendingPayments.Count.ToString(), "bg-amber-50 dark:bg-amber-900/20"),
            new("Completadas", todayAppointments.Count(a => a.StatusName == "Completado").ToString(), "bg-stone-50 dark:bg-stone-800/40"),
        };

        return new AdminDashboardViewModel(fullName, kpis, pendingPayments, upcomingConfirmed, error);
    }

    private async Task<DoctorDashboardViewModel> BuildDoctorDashboardAsync()
    {
        var today = DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime);
        var fullName = User.FindFirst(RxLinkClaimTypes.FullName)?.Value ?? string.Empty;
        var doctorUserCode = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        AppointmentResponse[] agenda = [];
        IReadOnlyList<DoctorDraftPrescriptionResponse> drafts = [];
        var errors = new List<string>();

        try
        {
            var page = await _appointmentApiClient.GetDoctorAppointmentsAsync(1, 50, today);
            agenda = page.Items;
        }
        catch (ApiClientException ex)
        {
            errors.Add(ex.Message);
        }
        catch (HttpRequestException)
        {
            errors.Add("No se pudo cargar la agenda de hoy.");
        }

        try
        {
            drafts = await _prescriptionApiClient.GetDoctorDraftPrescriptionsAsync();
        }
        catch (ApiClientException ex)
        {
            errors.Add(ex.Message);
        }
        catch (HttpRequestException)
        {
            errors.Add("No se pudieron cargar las recetas en borrador.");
        }

        var kpis = new List<DashboardKpiItem>
        {
            new("Confirmadas hoy", agenda.Count(a => a.StatusName == "Confirmado").ToString(), "bg-teal-50 dark:bg-teal-900/20"),
            new("Completadas hoy", agenda.Count(a => a.StatusName == "Completado").ToString(), "bg-stone-50 dark:bg-stone-800/40"),
            new(
                "Recetas en borrador",
                drafts.Count.ToString(),
                drafts.Count > 0 ? "bg-amber-50 dark:bg-amber-900/20" : "bg-stone-50 dark:bg-stone-800/40"),
        };

        return new DoctorDashboardViewModel(
            fullName,
            kpis,
            agenda.OrderBy(a => a.ScheduledAt).ToList(),
            drafts.Take(3).ToList(),
            drafts.Count,
            doctorUserCode,
            errors.Count > 0 ? string.Join(" ", errors) : null);
    }

    private async Task<NurseDashboardViewModel> BuildNurseDashboardAsync()
    {
        var today = DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime);
        var fullName = User.FindFirst(RxLinkClaimTypes.FullName)?.Value ?? string.Empty;
        IReadOnlyList<NurseDispensationResponse> dispensations = [];
        string? error = null;

        try
        {
            dispensations = await _prescriptionApiClient.GetNurseDispensationsAsync(today);
        }
        catch (ApiClientException ex)
        {
            error = ex.Message;
        }
        catch (HttpRequestException)
        {
            error = "No se pudieron cargar las dispensaciones de hoy.";
        }

        var kpis = new List<DashboardKpiItem>
        {
            new("Dispensaciones hoy", dispensations.Count.ToString(), "bg-teal-50 dark:bg-teal-900/20"),
        };

        var emptySearch = new NursePatientSearchViewModel([], 1, NursePatientPageSize, 0, 0, null);
        return new NurseDashboardViewModel(fullName, kpis, dispensations, emptySearch, error);
    }

    private async Task<NursePatientSearchViewModel> BuildPatientSearchAsync(int page, string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
            return new NursePatientSearchViewModel([], page, NursePatientPageSize, 0, 0, search);

        var result = await _patientApiClient.GetPageAsync(page, NursePatientPageSize, search);
        return new NursePatientSearchViewModel(result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search);
    }
}

using RxLink.Mvc.ApiClient.Appointments;

namespace RxLink.Mvc.Web.ViewModels.Inicio;

public sealed record AdminDashboardViewModel(
    string FullName,
    IReadOnlyList<DashboardKpiItem> Kpis,
    IReadOnlyList<AppointmentResponse> PendingPayments,
    IReadOnlyList<AppointmentResponse> UpcomingConfirmed,
    string? Error);

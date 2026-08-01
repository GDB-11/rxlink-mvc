using RxLink.Mvc.ApiClient.Appointments;
using RxLink.Mvc.ApiClient.Prescriptions;

namespace RxLink.Mvc.Web.ViewModels.Inicio;

public sealed record DoctorDashboardViewModel(
    string FullName,
    IReadOnlyList<DashboardKpiItem> Kpis,
    IReadOnlyList<AppointmentResponse> TodayAgenda,
    IReadOnlyList<DoctorDraftPrescriptionResponse> DraftPrescriptions,
    int DraftTotalCount,
    string DoctorUserCode,
    string? Error);

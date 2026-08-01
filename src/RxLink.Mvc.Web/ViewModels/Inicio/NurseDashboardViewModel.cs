using RxLink.Mvc.ApiClient.Prescriptions;

namespace RxLink.Mvc.Web.ViewModels.Inicio;

public sealed record NurseDashboardViewModel(
    string FullName,
    IReadOnlyList<DashboardKpiItem> Kpis,
    IReadOnlyList<NurseDispensationResponse> Dispensations,
    NursePatientSearchViewModel PatientSearch,
    string? Error);

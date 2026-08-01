using RxLink.Mvc.ApiClient.Patients;

namespace RxLink.Mvc.Web.ViewModels.Inicio;

public sealed record NursePatientSearchViewModel(
    IReadOnlyList<PatientResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string? Search);

using RxLink.Mvc.ApiClient.Patients;

namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record PatientListViewModel(
    PatientResponse[] Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string? Search);

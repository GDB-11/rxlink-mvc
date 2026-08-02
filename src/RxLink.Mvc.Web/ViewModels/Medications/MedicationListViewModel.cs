using RxLink.Mvc.ApiClient.Medications;

namespace RxLink.Mvc.Web.ViewModels.Medications;

public sealed record MedicationListViewModel(
    MedicationResponse[] Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string? Search);

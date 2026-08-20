using RxLink.Mvc.ApiClient.Insurances;

namespace RxLink.Mvc.Web.ViewModels.Insurances;

public sealed record InsuranceListViewModel(
    InsuranceResponse[] Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string? Search);

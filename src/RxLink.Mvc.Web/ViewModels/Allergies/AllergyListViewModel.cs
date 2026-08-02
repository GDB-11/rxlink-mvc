using RxLink.Mvc.ApiClient.Allergies;

namespace RxLink.Mvc.Web.ViewModels.Allergies;

public sealed record AllergyListViewModel(
    AllergyResponse[] Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string? Search);

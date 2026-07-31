using RxLink.Mvc.ApiClient.Specialties;

namespace RxLink.Mvc.Web.ViewModels.Specialties;

public sealed record SpecialtyListViewModel(
    SpecialtyResponse[] Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string? Search);

using RxLink.Mvc.ApiClient.Persons;

namespace RxLink.Mvc.Web.ViewModels.Persons;

public sealed record PersonListViewModel(
    PersonResponse[] Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string? Search);

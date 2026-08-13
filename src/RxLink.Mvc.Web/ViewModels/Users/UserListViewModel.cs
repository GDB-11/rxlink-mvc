using RxLink.Mvc.ApiClient.Users;

namespace RxLink.Mvc.Web.ViewModels.Users;

public sealed record UserListViewModel(
    UserResponse[] Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string? Search);

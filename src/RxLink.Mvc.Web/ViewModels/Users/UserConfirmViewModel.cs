namespace RxLink.Mvc.Web.ViewModels.Users;

public sealed record UserConfirmViewModel(Guid UserCode, string FullName, string? Error = null);

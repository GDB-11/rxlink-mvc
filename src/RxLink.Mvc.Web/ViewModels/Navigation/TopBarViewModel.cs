using RxLink.Mvc.ApiClient.Navigation;

namespace RxLink.Mvc.Web.ViewModels.Navigation;

public sealed record TopBarViewModel(
    NavigationModule[] Modules,
    string? ActiveModuleCode,
    string FullName,
    string Initials);

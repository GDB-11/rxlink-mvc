namespace RxLink.Mvc.ApiClient.Navigation;

public sealed record NavigationItem(string ItemCode, string Label, string Icon, string Path, int Order);

public sealed record NavigationModule(string ModuleCode, string Label, string Icon, int Order, NavigationItem[] Items);

public sealed record NavigationResponse(NavigationModule[] Modules);

using RxLink.Mvc.ApiClient.Navigation;

namespace RxLink.Mvc.Web.Services;

public static class NavigationActiveModuleResolver
{
    public static NavigationModule? Resolve(IReadOnlyList<NavigationModule> modules, string pathname)
    {
        if (modules.Count == 0) return null;

        var match = modules.FirstOrDefault(m => m.Items.Any(item =>
            item.Path == "/" ? pathname == "/" : pathname.StartsWith(item.Path, StringComparison.Ordinal)));

        return match ?? modules[0];
    }
}

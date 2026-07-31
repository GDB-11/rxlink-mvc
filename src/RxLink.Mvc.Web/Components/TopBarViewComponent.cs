using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient.Auth;
using RxLink.Mvc.Web.Services;
using RxLink.Mvc.Web.ViewModels.Navigation;

namespace RxLink.Mvc.Web.Components;

public sealed class TopBarViewComponent : ViewComponent
{
    private readonly NavigationRequestCache _navigationCache;

    public TopBarViewComponent(NavigationRequestCache navigationCache)
    {
        _navigationCache = navigationCache;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var modules = await _navigationCache.GetModulesAsync();
        string currentPath = HttpContext.Request.Path.Value ?? "/";
        var activeModule = NavigationActiveModuleResolver.Resolve(modules, currentPath);

        string fullName = HttpContext.User.FindFirst(RxLinkClaimTypes.FullName)?.Value ?? string.Empty;

        var model = new TopBarViewModel(
            Modules: modules,
            ActiveModuleCode: activeModule?.ModuleCode,
            FullName: fullName,
            Initials: fullName.Length > 0 ? DisplayNameFormatter.Initials(fullName) : string.Empty);

        return View(model);
    }
}

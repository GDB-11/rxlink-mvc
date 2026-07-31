using RxLink.Mvc.ApiClient.Navigation;

namespace RxLink.Mvc.Web.Services;

/// <summary>
/// TopBarViewComponent y SidebarViewComponent necesitan el
/// mismo payload de GET /api/navigation — esto memoiza la única llamada durante el ciclo
/// de vida de la solicitud.
/// </summary>
public sealed class NavigationRequestCache
{
    private readonly INavigationApiClient _client;
    private NavigationResponse? _cached;

    public NavigationRequestCache(INavigationApiClient client)
    {
        _client = client;
    }

    public async Task<NavigationModule[]> GetModulesAsync(CancellationToken ct = default)
    {
        _cached ??= await _client.GetNavigationAsync(ct);
        return [.. _cached.Modules.OrderBy(m => m.Order)];
    }
}

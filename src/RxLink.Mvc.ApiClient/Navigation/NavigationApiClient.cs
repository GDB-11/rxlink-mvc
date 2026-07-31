using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Navigation;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class NavigationApiClient : INavigationApiClient
{
    private readonly HttpClient _httpClient;

    public NavigationApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<NavigationResponse> GetNavigationAsync(CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync("/api/navigation", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<NavigationResponse>(RxLinkJsonOptions.Default, ct))!;
    }
}

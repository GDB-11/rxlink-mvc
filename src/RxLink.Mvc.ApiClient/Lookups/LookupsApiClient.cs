using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Lookups;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class LookupsApiClient : ILookupsApiClient
{
    private readonly HttpClient _httpClient;

    public LookupsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<MedicationLookupsResponse> GetMedicationLookupsAsync(CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync("/api/lookups/medications", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<MedicationLookupsResponse>(RxLinkJsonOptions.Default, ct))!;
    }
}

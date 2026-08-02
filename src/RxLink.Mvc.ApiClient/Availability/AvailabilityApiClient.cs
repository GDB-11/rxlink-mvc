using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Availability;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class AvailabilityApiClient : IAvailabilityApiClient
{
    private readonly HttpClient _httpClient;

    public AvailabilityApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<AvailabilityResponse>> GetAvailabilityAsync(Guid doctorCode, string month, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"/api/doctor/{doctorCode}/availability?month={Uri.EscapeDataString(month)}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<List<AvailabilityResponse>>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<IReadOnlyList<AvailabilityResponse>> CreateAsync(Guid doctorCode, CreateAvailabilityRequest request, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync($"/api/doctor/{doctorCode}/availability", request, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<List<AvailabilityResponse>>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task DeleteAsync(Guid availabilityCode, CancellationToken ct = default)
    {
        var response = await _httpClient.DeleteAsync($"/api/availability/{availabilityCode}", ct);
        await response.EnsureApiSuccessAsync(ct);
    }
}

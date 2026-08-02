using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Medications;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class MedicationApiClient : IMedicationApiClient
{
    private readonly HttpClient _httpClient;

    public MedicationApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<MedicationPageResponse> GetPageAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken ct = default)
    {
        var query = new List<string>
        {
            $"page={Uri.EscapeDataString(page.ToString())}",
            $"pageSize={Uri.EscapeDataString(pageSize.ToString())}"
        };
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search.Trim())}");

        var response = await _httpClient.GetAsync($"/api/medication?{string.Join('&', query)}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<MedicationPageResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<MedicationResponse> CreateAsync(MedicationRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/medication", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<MedicationResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<MedicationResponse> UpdateAsync(
        string code,
        MedicationRequestBody body,
        CancellationToken ct = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/medication/{code}", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<MedicationResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task DeactivateAsync(string code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/medication/{code}/deactivate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task ActivateAsync(string code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/medication/{code}/activate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }
}

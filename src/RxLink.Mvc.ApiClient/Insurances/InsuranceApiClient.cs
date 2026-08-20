using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Insurances;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class InsuranceApiClient : IInsuranceApiClient
{
    private readonly HttpClient _httpClient;

    public InsuranceApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<InsurancePageResponse> GetPageAsync(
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

        var response = await _httpClient.GetAsync($"/api/insurance?{string.Join('&', query)}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<InsurancePageResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<InsuranceResponse> CreateAsync(InsuranceRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/insurance", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<InsuranceResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<InsuranceResponse> UpdateAsync(
        Guid code,
        InsuranceRequestBody body,
        CancellationToken ct = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/insurance/{code}", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<InsuranceResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task DeactivateAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/insurance/{code}/deactivate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task ActivateAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/insurance/{code}/activate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }
}

using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Allergies;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class AllergyApiClient : IAllergyApiClient
{
    private readonly HttpClient _httpClient;

    public AllergyApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AllergyPageResponse> GetPageAsync(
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

        var response = await _httpClient.GetAsync($"/api/allergy?{string.Join('&', query)}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<AllergyPageResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<AllergyResponse> CreateAsync(AllergyRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/allergy", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<AllergyResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<AllergyResponse> UpdateAsync(
        string code,
        AllergyRequestBody body,
        CancellationToken ct = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/allergy/{code}", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<AllergyResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task DeactivateAsync(string code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/allergy/{code}/deactivate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task ActivateAsync(string code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/allergy/{code}/activate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }
}

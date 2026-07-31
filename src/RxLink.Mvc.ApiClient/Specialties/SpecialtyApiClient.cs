using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Specialties;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class SpecialtyApiClient : ISpecialtyApiClient
{
    private readonly HttpClient _httpClient;

    public SpecialtyApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<SpecialtyPageResponse> GetPageAsync(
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

        var response = await _httpClient.GetAsync($"/api/specialty?{string.Join('&', query)}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<SpecialtyPageResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<SpecialtyResponse> CreateAsync(SpecialtyRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/specialty", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<SpecialtyResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<SpecialtyResponse> UpdateAsync(
        string code,
        SpecialtyRequestBody body,
        CancellationToken ct = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/specialty/{code}", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<SpecialtyResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task DeactivateAsync(string code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/specialty/{code}/deactivate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task ActivateAsync(string code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/specialty/{code}/activate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }
}

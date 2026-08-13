using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Persons;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class PersonApiClient : IPersonApiClient
{
    private readonly HttpClient _httpClient;

    public PersonApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PersonPageResponse> GetPageAsync(
        int page, int pageSize, string? search, CancellationToken ct = default)
    {
        var query = new List<string>
        {
            $"page={Uri.EscapeDataString(page.ToString())}",
            $"pageSize={Uri.EscapeDataString(pageSize.ToString())}"
        };
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search.Trim())}");

        var response = await _httpClient.GetAsync($"/api/person?{string.Join('&', query)}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PersonPageResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<PersonPageResponse> GetAvailableAsync(
        int page, int pageSize, string? search, bool excludeLinkedUsers, bool excludeLinkedPatients, CancellationToken ct = default)
    {
        var query = new List<string>
        {
            $"page={Uri.EscapeDataString(page.ToString())}",
            $"pageSize={Uri.EscapeDataString(pageSize.ToString())}"
        };
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search.Trim())}");
        if (excludeLinkedUsers) query.Add("excludeLinkedUsers=true");
        if (excludeLinkedPatients) query.Add("excludeLinkedPatients=true");

        var response = await _httpClient.GetAsync($"/api/person/available?{string.Join('&', query)}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PersonPageResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<PersonResponse> GetByCodeAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"/api/person/{code}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PersonResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<PersonResponse> CreateAsync(PersonRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/person", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PersonResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<PersonResponse> UpdateAsync(Guid code, PersonRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/person/{code}", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PersonResponse>(RxLinkJsonOptions.Default, ct))!;
    }
}

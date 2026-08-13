using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Users;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class UserApiClient : IUserApiClient
{
    private readonly HttpClient _httpClient;

    public UserApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<UserPageResponse> GetPageAsync(
        int page,
        int pageSize,
        string? search,
        string? role,
        string? specialtyCode,
        CancellationToken ct = default)
    {
        var query = new List<string>
        {
            $"page={Uri.EscapeDataString(page.ToString())}",
            $"pageSize={Uri.EscapeDataString(pageSize.ToString())}"
        };
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search.Trim())}");
        if (!string.IsNullOrWhiteSpace(role)) query.Add($"role={Uri.EscapeDataString(role)}");
        if (!string.IsNullOrWhiteSpace(specialtyCode)) query.Add($"specialtyCode={Uri.EscapeDataString(specialtyCode)}");

        var response = await _httpClient.GetAsync($"/api/user?{string.Join('&', query)}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<UserPageResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<UserResponse> GetByCodeAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"/api/user/{code}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<UserResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/user", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<UserResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<UserResponse> UpdateAsync(Guid code, UpdateUserRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/user/{code}", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<UserResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task DeactivateAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/user/{code}/deactivate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task ActivateAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/user/{code}/activate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }
}

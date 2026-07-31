using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Auth;

public sealed class AuthApiClient : IAuthApiClient
{
    private readonly HttpClient _httpClient;

    public AuthApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<LoginResponse> LoginAsync(string username, string password, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest(username, password),
            RxLinkJsonOptions.Default,
            ct);

        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<LoginResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<LoginResponse> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/api/auth/refresh",
            new RefreshTokenRequest(refreshToken),
            RxLinkJsonOptions.Default,
            ct);

        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<LoginResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task LogoutAsync(string refreshToken, string accessToken, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/logout");
        request.Content = JsonContent.Create(new LogoutRequest(refreshToken), options: RxLinkJsonOptions.Default);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request, ct);
        await response.EnsureApiSuccessAsync(ct);
    }
}

using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Profile;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class ProfileApiClient : IProfileApiClient
{
    private readonly HttpClient _httpClient;

    public ProfileApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<MyProfileResponse> GetMyProfileAsync(CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync("/api/profile", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<MyProfileResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task ChangePasswordAsync(ChangePasswordRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsJsonAsync("/api/profile/password", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
    }
}

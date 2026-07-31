namespace RxLink.Mvc.ApiClient.Auth;

public interface IAuthApiClient
{
    /// <summary>POST /api/auth/login</summary>
    Task<LoginResponse> LoginAsync(string username, string password, CancellationToken ct = default);

    /// <summary>POST /api/auth/refresh</summary>
    Task<LoginResponse> RefreshAsync(string refreshToken, CancellationToken ct = default);

    /// <summary>POST /api/auth/logout</summary>
    Task LogoutAsync(string refreshToken, string accessToken, CancellationToken ct = default);
}


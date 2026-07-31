namespace RxLink.Mvc.ApiClient.Auth;

public sealed record LoginRequest(string Username, string Password);

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed record LogoutRequest(string RefreshToken);

public sealed record UserInfo(string UserCode, string Username, string FullName, string RoleName);

public sealed record LoginResponse(string AccessToken, string RefreshToken, DateTimeOffset ExpiresAt, UserInfo User);

namespace RxLink.Mvc.ApiClient.Auth;

public static class RxLinkAuthConstants
{
    /// <summary>Nombre del esquema de autenticación por cookie usado por Program.cs y esta librería.</summary>
    public const string CookieScheme = "RxLink.Cookies";
}

public static class RxLinkClaimTypes
{
    public const string AccessToken = "rxlink:access_token";
    public const string RefreshToken = "rxlink:refresh_token";
    public const string ExpiresAt = "rxlink:expires_at";
    public const string FullName = "rxlink:full_name";
}

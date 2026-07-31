using System.Security.Claims;

namespace RxLink.Mvc.ApiClient.Auth;

/// <summary>
/// Única fuente de verdad para convertir un LoginResponse de rxlink-api en el
/// ClaimsPrincipal almacenado en la cookie de autenticación. Se usa en el login
/// (AuthController) y de nuevo en el refresh silencioso (AuthTokenHandler) para que
/// ambos lugares construyan la identidad de forma idéntica.
/// </summary>
public static class AuthClaimsFactory
{
    public static ClaimsPrincipal CreatePrincipal(LoginResponse response)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, response.User.UserCode),
            new(ClaimTypes.Name, response.User.Username),
            new(ClaimTypes.Role, response.User.RoleName),
            new(RxLinkClaimTypes.FullName, response.User.FullName),
            new(RxLinkClaimTypes.AccessToken, response.AccessToken),
            new(RxLinkClaimTypes.RefreshToken, response.RefreshToken),
            new(RxLinkClaimTypes.ExpiresAt, response.ExpiresAt.ToString("O"))
        };

        var identity = new ClaimsIdentity(claims, RxLinkAuthConstants.CookieScheme);
        return new ClaimsPrincipal(identity);
    }
}

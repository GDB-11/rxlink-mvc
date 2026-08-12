using RxLink.Mvc.ApiClient;

namespace RxLink.Mvc.Web.Services;

/// <summary>
/// Cuando la sesión de rxlink-api expira (access y refresh token inválidos), los clientes
/// tipados lanzan ApiClientException(401) que AuthTokenHandler no pudo refrescar — éste ya
/// limpió el cookie de sesión. En lugar de tumbar la página con un 500, se redirige al
/// login. Para requests htmx se usa HX-Redirect (la redirección 3xx desnuda reemplazaría
/// el target con el HTML del login).
/// </summary>
public sealed class SessionExpiredMiddleware
{
    private readonly RequestDelegate _next;

    public SessionExpiredMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ApiClientException ex) when (ex.StatusCode == StatusCodes.Status401Unauthorized)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }

            if (IsHtmxRequest(context))
            {
                context.Response.StatusCode = StatusCodes.Status200OK;
                context.Response.Headers["HX-Redirect"] = "/login";
            }
            else
            {
                context.Response.Redirect("/login");
            }
        }
    }

    private static bool IsHtmxRequest(HttpContext context) =>
        string.Equals(context.Request.Headers["HX-Request"], "true", StringComparison.OrdinalIgnoreCase);
}

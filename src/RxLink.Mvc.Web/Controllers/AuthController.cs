using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Auth;
using RxLink.Mvc.Web.ViewModels.Auth;

namespace RxLink.Mvc.Web.Controllers;

public sealed class AuthController : Controller
{
    private readonly IAuthApiClient _authApiClient;

    public AuthController(IAuthApiClient authApiClient)
    {
        _authApiClient = authApiClient;
    }

    [AllowAnonymous]
    [HttpGet("login")]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction(nameof(HomeController.Inicio), "Home");
        }

        return View(new LoginViewModel());
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var response = await _authApiClient.LoginAsync(model.Username.Trim(), model.Password);
            var principal = AuthClaimsFactory.CreatePrincipal(response);
            await HttpContext.SignInAsync(RxLinkAuthConstants.CookieScheme, principal);
            return RedirectToAction(nameof(HomeController.Inicio), "Home");
        }
        catch (ApiClientException ex) when (ex.StatusCode == 401)
        {
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return View(model);
        }
        catch (ApiClientException)
        {
            ModelState.AddModelError(string.Empty, "Error al iniciar sesión. Intente nuevamente.");
            return View(model);
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "Error de conexión. Verifique su red e intente nuevamente.");
            return View(model);
        }
    }

    [Authorize]
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = User.FindFirst(RxLinkClaimTypes.RefreshToken)?.Value;
        var accessToken = User.FindFirst(RxLinkClaimTypes.AccessToken)?.Value;

        if (refreshToken is not null && accessToken is not null)
        {
            try
            {
                await _authApiClient.LogoutAsync(refreshToken, accessToken);
            }
            catch (ApiClientException)
            {
                // Falla de red/API — igual se limpia la sesión local.
            }
        }

        await HttpContext.SignOutAsync(RxLinkAuthConstants.CookieScheme);
        return RedirectToAction(nameof(Login));
    }
}

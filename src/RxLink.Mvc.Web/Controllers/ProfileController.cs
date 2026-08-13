using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Profile;
using RxLink.Mvc.Web.ViewModels.Profile;

namespace RxLink.Mvc.Web.Controllers;

[Authorize]
[Route("perfil")]
public sealed class ProfileController : Controller
{
    private static readonly CultureInfo SpanishCulture = CultureInfo.GetCultureInfo("es-PE");

    private readonly IProfileApiClient _profileApiClient;

    public ProfileController(IProfileApiClient profileApiClient)
    {
        _profileApiClient = profileApiClient;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        MyProfileResponse? data = null;
        string? error = null;

        try
        {
            data = await _profileApiClient.GetMyProfileAsync();
        }
        catch (ApiClientException ex)
        {
            error = ex.Message;
        }
        catch (HttpRequestException)
        {
            error = "Error al cargar el perfil.";
        }

        string initials = data is null ? string.Empty : GetInitials(data.Names, data.Surnames);
        string? memberSinceLabel = data?.CreatedAt.ToString("d 'de' MMMM 'de' yyyy", SpanishCulture);

        return View(new ProfileViewModel(data, initials, memberSinceLabel, error));
    }

    [HttpGet("clave")]
    public IActionResult ChangePassword() =>
        View(new ChangePasswordPageViewModel(new ChangePasswordFormViewModel(), false, null));

    [HttpPost("clave")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(new ChangePasswordPageViewModel(form, false, null));
        }

        try
        {
            await _profileApiClient.ChangePasswordAsync(new ChangePasswordRequestBody(form.CurrentPassword, form.NewPassword));
        }
        catch (ApiClientException ex)
        {
            return View(new ChangePasswordPageViewModel(new ChangePasswordFormViewModel(), false, ex.Message));
        }
        catch (HttpRequestException)
        {
            return View(new ChangePasswordPageViewModel(new ChangePasswordFormViewModel(), false, "Error al cambiar la contraseña."));
        }

        return View(new ChangePasswordPageViewModel(new ChangePasswordFormViewModel(), true, null));
    }

    private static string GetInitials(string names, string surnames)
    {
        var words = $"{names} {surnames}".Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(words.Take(2).Select(w => char.ToUpperInvariant(w[0])));
    }
}

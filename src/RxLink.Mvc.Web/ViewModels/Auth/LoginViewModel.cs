using System.ComponentModel.DataAnnotations;

namespace RxLink.Mvc.Web.ViewModels.Auth;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Por favor ingrese su usuario.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Por favor ingrese su contraseña.")]
    public string Password { get; set; } = string.Empty;
}

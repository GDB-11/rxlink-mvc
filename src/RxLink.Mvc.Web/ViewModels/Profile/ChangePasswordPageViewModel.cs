namespace RxLink.Mvc.Web.ViewModels.Profile;

/// <summary>Envuelve el formulario junto con el resultado del último intento de guardado (ver ChangePassword.cshtml).</summary>
public sealed record ChangePasswordPageViewModel(ChangePasswordFormViewModel Form, bool SubmitSuccess, string? SubmitError);

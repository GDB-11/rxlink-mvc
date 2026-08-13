namespace RxLink.Mvc.Web.ViewModels.Users;

/// <summary>Envuelve un diálogo de confirmación junto con la página/búsqueda a la que volver una vez ejecutada la acción.</summary>
public sealed record UserConfirmModalViewModel(UserConfirmViewModel Confirm, int Page, string? Search);

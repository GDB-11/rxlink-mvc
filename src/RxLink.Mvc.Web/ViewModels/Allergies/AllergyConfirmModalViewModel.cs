namespace RxLink.Mvc.Web.ViewModels.Allergies;

/// <summary>Envuelve un diálogo de confirmación junto con la página/búsqueda a la que volver una vez ejecutada la acción.</summary>
public sealed record AllergyConfirmModalViewModel(AllergyConfirmViewModel Confirm, int Page, string? Search);

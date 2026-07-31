namespace RxLink.Mvc.Web.ViewModels.Specialties;

/// <summary>Envuelve un diálogo de confirmación junto con la página/búsqueda a la que volver una vez ejecutada la acción.</summary>
public sealed record SpecialtyConfirmModalViewModel(SpecialtyConfirmViewModel Confirm, int Page, string? Search);

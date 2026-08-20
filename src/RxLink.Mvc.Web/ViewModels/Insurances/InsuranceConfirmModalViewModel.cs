namespace RxLink.Mvc.Web.ViewModels.Insurances;

/// <summary>Envuelve un diálogo de confirmación junto con la página/búsqueda a la que volver una vez ejecutada la acción.</summary>
public sealed record InsuranceConfirmModalViewModel(InsuranceConfirmViewModel Confirm, int Page, string? Search);

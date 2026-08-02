namespace RxLink.Mvc.Web.ViewModels.Medications;

/// <summary>Envuelve un diálogo de confirmación junto con la página/búsqueda a la que volver una vez ejecutada la acción.</summary>
public sealed record MedicationConfirmModalViewModel(MedicationConfirmViewModel Confirm, int Page, string? Search);

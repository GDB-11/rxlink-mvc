namespace RxLink.Mvc.Web.ViewModels.Insurances;

/// <summary>Envuelve el formulario junto con la página/búsqueda a la que volver una vez guardado (ver _FormModal.cshtml).</summary>
public sealed record InsuranceFormModalViewModel(InsuranceFormViewModel Form, int Page, string? Search);

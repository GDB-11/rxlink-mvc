namespace RxLink.Mvc.Web.ViewModels.Allergies;

/// <summary>Envuelve el formulario junto con la página/búsqueda a la que volver una vez guardado (ver _FormModal.cshtml).</summary>
public sealed record AllergyFormModalViewModel(AllergyFormViewModel Form, int Page, string? Search);

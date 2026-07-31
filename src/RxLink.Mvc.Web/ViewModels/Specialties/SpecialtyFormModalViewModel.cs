namespace RxLink.Mvc.Web.ViewModels.Specialties;

/// <summary>Envuelve el formulario junto con la página/búsqueda a la que volver una vez guardado (ver _FormModal.cshtml).</summary>
public sealed record SpecialtyFormModalViewModel(SpecialtyFormViewModel Form, int Page, string? Search);

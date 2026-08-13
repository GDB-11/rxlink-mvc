using RxLink.Mvc.ApiClient.Lookups;

namespace RxLink.Mvc.Web.ViewModels.Users;

/// <summary>
/// Envuelve el formulario junto con el estado del buscador de personas, las listas de
/// Role/Specialty (GET /api/lookups/users) que alimentan los &lt;select&gt;, y la página/búsqueda
/// a la que volver una vez guardado (ver _FormModal.cshtml).
/// </summary>
public sealed record UserFormModalViewModel(
    UserFormViewModel Form,
    PersonPickerViewModel Picker,
    IReadOnlyList<GuidLookupItemResponse> Roles,
    IReadOnlyList<GuidLookupItemResponse> Specialties,
    int Page,
    string? Search);

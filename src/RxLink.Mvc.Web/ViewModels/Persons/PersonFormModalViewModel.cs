using RxLink.Mvc.ApiClient.Lookups;

namespace RxLink.Mvc.Web.ViewModels.Persons;

/// <summary>
/// Envuelve el formulario junto con las listas de Sex/DocumentType (GET /api/lookups/users)
/// que alimentan los &lt;select&gt;, y la página/búsqueda a la que volver una vez guardado.
/// </summary>
public sealed record PersonFormModalViewModel(
    PersonFormViewModel Form,
    IReadOnlyList<GuidLookupItemResponse> Sexes,
    IReadOnlyList<GuidLookupItemResponse> DocumentTypes,
    int Page,
    string? Search);

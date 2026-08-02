using RxLink.Mvc.ApiClient.Lookups;

namespace RxLink.Mvc.Web.ViewModels.Medications;

/// <summary>
/// Envuelve el formulario junto con la página/búsqueda a la que volver una vez guardado, más
/// las listas de PharmaceuticalForm/AdministrationRoute (GET /api/lookups/medications) que
/// alimentan los &lt;select&gt; del formulario (ver _FormModal.cshtml).
/// </summary>
public sealed record MedicationFormModalViewModel(
    MedicationFormViewModel Form,
    IReadOnlyList<LookupItemResponse> PharmaceuticalForms,
    IReadOnlyList<LookupItemResponse> AdministrationRoutes,
    int Page,
    string? Search);

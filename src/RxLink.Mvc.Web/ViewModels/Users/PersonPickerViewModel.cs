namespace RxLink.Mvc.Web.ViewModels.Users;

/// <summary>
/// Estado del buscador de personas embebido en el formulario de creación de usuarios
/// (ver _PersonPicker.cshtml / _PersonPickerResults.cshtml). Solo se usa en modo creación —
/// en modo edición la persona se muestra como una ficha fija, sin este componente.
/// </summary>
public sealed record PersonPickerViewModel(
    Guid? SelectedPersonCode,
    string? SelectedDisplayName,
    string? SelectedDocumentSummary,
    string? Query,
    IReadOnlyList<PersonPickerResultViewModel> Results,
    bool NoResults);

namespace RxLink.Mvc.Web.ViewModels.Patients;

/// <summary>Estado del buscador de alergias del catálogo, embebido en el formulario de alergia del paciente.</summary>
public sealed record AllergyPickerViewModel(
    Guid PatientCode,
    Guid? SelectedAllergyCode,
    string? SelectedAllergyName,
    string? Query,
    IReadOnlyList<AllergyPickerResultViewModel> Results,
    bool NoResults);

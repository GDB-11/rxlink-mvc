using RxLink.Mvc.Web.ViewModels.Users;

namespace RxLink.Mvc.Web.ViewModels.Patients;

/// <summary>Reutiliza PersonPickerViewModel de Users — mismo widget de búsqueda de personas.</summary>
public sealed record PatientFormModalViewModel(PatientFormViewModel Form, PersonPickerViewModel Picker, int Page, string? Search);

using RxLink.Mvc.ApiClient.Lookups;

namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record PatientAllergyFormModalViewModel(
    PatientAllergyFormViewModel Form,
    AllergyPickerViewModel Picker,
    IReadOnlyList<GuidLookupItemResponse> Severities,
    Guid PatientCode);

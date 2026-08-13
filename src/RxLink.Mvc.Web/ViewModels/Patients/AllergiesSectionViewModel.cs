using RxLink.Mvc.ApiClient.Patients;

namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record AllergiesSectionViewModel(IReadOnlyList<PatientAllergyResponse> Allergies, Guid PatientCode, bool IsDoctor);

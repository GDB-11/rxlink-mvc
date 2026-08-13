namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record PatientAllergyConfirmViewModel(Guid PatientCode, Guid PatientAllergyCode, string AllergyName, string? Error = null);

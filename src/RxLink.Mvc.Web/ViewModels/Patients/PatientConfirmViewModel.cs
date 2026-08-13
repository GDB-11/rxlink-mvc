namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record PatientConfirmViewModel(Guid PatientCode, string FullName, string? Error = null);

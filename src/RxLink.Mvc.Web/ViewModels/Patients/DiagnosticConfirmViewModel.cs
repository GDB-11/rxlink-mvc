namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record DiagnosticConfirmViewModel(Guid PatientCode, Guid DiagnosticCode, bool IsActive, int Page, string? Error = null);

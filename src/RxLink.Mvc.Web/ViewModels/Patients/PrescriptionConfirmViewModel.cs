namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record PrescriptionConfirmViewModel(Guid PatientCode, Guid DiagnosticCode, Guid PrescriptionCode, int Page, string? Error = null);

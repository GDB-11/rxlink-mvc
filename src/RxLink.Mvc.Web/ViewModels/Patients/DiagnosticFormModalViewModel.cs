namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record DiagnosticFormModalViewModel(DiagnosticFormViewModel Form, Guid PatientCode, int Page);

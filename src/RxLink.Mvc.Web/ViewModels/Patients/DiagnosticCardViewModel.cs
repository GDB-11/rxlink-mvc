using RxLink.Mvc.ApiClient.Diagnostics;

namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record DiagnosticCardViewModel(DiagnosticResponse Diagnostic, Guid PatientCode, bool IsDoctor, bool IsNurse, int Page);

using RxLink.Mvc.ApiClient.Diagnostics;

namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record PrescriptionSummaryCardViewModel(
    PrescriptionSummaryResponse Prescription,
    Guid DiagnosticCode,
    Guid PatientCode,
    bool IsDoctor,
    bool IsNurse,
    int Page);

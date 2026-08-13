using RxLink.Mvc.ApiClient.Patients;

namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record PatientProfileViewModel(
    PatientResponse? Patient,
    DiagnosticListViewModel? Diagnostics,
    bool IsDoctor,
    bool IsNurse,
    string? Error);

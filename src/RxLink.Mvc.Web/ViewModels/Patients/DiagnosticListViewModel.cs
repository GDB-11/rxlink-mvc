using RxLink.Mvc.ApiClient.Diagnostics;

namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record DiagnosticListViewModel(
    IReadOnlyList<DiagnosticResponse> Items,
    int Page,
    int TotalPages,
    int TotalCount,
    Guid PatientCode,
    bool IsDoctor,
    bool IsNurse,
    string? Error = null);

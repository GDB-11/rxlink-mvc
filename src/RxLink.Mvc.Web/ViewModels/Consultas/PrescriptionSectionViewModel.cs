using RxLink.Mvc.ApiClient.Diagnostics;

namespace RxLink.Mvc.Web.ViewModels.Consultas;

public sealed record PrescriptionSectionViewModel(
    Guid AppointmentCode,
    DiagnosticResponse Diagnostic,
    bool IsReadOnly,
    string? Error = null);

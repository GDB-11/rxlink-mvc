using RxLink.Mvc.ApiClient.Diagnostics;
using RxLink.Mvc.Web.ViewModels.Patients;

namespace RxLink.Mvc.Web.ViewModels.Consultas;

public sealed record DiagnosticSectionViewModel(
    Guid AppointmentCode,
    DiagnosticResponse? Diagnostic,
    bool IsReadOnly,
    bool EditMode,
    DiagnosticFormViewModel Form);

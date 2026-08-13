namespace RxLink.Mvc.ApiClient.Diagnostics;

/// <summary>Resumen de la receta asociada a un diagnóstico (si existe) — embebido en DiagnosticResponse.</summary>
public sealed record PrescriptionSummaryResponse(
    Guid PrescriptionCode,
    Guid StatusCode,
    string StatusName,
    DateOnly ValidUntil,
    int DetailCount);

public sealed record DiagnosticResponse(
    Guid DiagnosticCode,
    Guid AppointmentCode,
    Guid PatientCode,
    Guid StatusCode,
    string StatusName,
    string Description,
    DateOnly DiagnosedAt,
    string? Notes,
    DateTimeOffset CreatedAt,
    PrescriptionSummaryResponse? Prescription);

public sealed record DiagnosticPageResponse(
    List<DiagnosticResponse> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record UpdateDiagnosticRequestBody(string Description, DateOnly DiagnosedAt, string? Notes);

public sealed record CreateDiagnosticRequestBody(Guid AppointmentCode, string Description, DateOnly DiagnosedAt, string? Notes);

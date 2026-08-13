namespace RxLink.Mvc.ApiClient.Prescriptions;

public sealed record DoctorDraftPrescriptionResponse(
    Guid PrescriptionCode,
    Guid PatientCode,
    string PatientNames,
    string PatientSurnames,
    string DiagnosticDescription,
    DateTimeOffset CreatedAt,
    int DetailCount);

public sealed record NurseDispensationResponse(
    Guid PrescriptionCode,
    Guid PatientCode,
    string PatientNames,
    string PatientSurnames,
    string DiagnosticDescription,
    DateTimeOffset DispensedAt,
    int DetailCount,
    string MedicationNames);

public sealed record PrescriptionDetailResponse(
    Guid PrescriptionDetailCode,
    Guid MedicationCode,
    string MedicationName,
    string Dose,
    Guid AdministrationRouteCode,
    string AdministrationRouteName,
    Guid FrequencyCode,
    string FrequencyDescription,
    int DurationDays,
    string? Instructions);

public sealed record PrescriptionResponse(
    Guid PrescriptionCode,
    Guid DiagnosticCode,
    string DiagnosticDescription,
    Guid PatientCode,
    string StatusName,
    Guid StatusCode,
    string? Notes,
    DateOnly ValidUntil,
    DateTimeOffset CreatedAt,
    IReadOnlyList<PrescriptionDetailResponse> Details);

public sealed record PrescriptionDetailRequestBody(
    Guid MedicationCode,
    Guid AdministrationRouteCode,
    Guid FrequencyCode,
    string Dose,
    int DurationDays,
    string? Instructions);

public sealed record CreatePrescriptionRequestBody(
    Guid DiagnosticCode,
    string? Notes,
    DateOnly ValidUntil,
    IReadOnlyList<PrescriptionDetailRequestBody> Details);

public sealed record UpdatePrescriptionRequestBody(
    string? Notes,
    DateOnly ValidUntil,
    IReadOnlyList<PrescriptionDetailRequestBody> Details);

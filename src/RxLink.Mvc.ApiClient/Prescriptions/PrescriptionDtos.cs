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

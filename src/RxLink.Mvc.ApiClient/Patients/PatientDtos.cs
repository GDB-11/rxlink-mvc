namespace RxLink.Mvc.ApiClient.Patients;

/// <summary>Solo se modelan los campos que consume el buscador de pacientes del panel de enfermería.</summary>
public sealed record PatientResponse(
    Guid PatientCode,
    string MedicalRecordNumber,
    bool IsActive,
    string Names,
    string Surnames,
    string Phone);

public sealed record PatientPageResponse(
    PatientResponse[] Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

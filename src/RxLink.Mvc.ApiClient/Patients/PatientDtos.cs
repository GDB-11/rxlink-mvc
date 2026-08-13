namespace RxLink.Mvc.ApiClient.Patients;

/// <summary>Mismo shape que PatientAllergyResponse en rxlink-sv (patientApi.ts).</summary>
public sealed record PatientAllergyResponse(
    Guid PatientAllergyCode,
    Guid AllergyCode,
    string AllergyName,
    Guid? SeverityCode,
    string? SeverityName,
    string? Notes);

/// <summary>Mismo shape que PatientResponse en rxlink-sv (patientApi.ts).</summary>
public sealed record PatientResponse(
    Guid PatientCode,
    Guid PersonCode,
    string MedicalRecordNumber,
    bool IsActive,
    string Names,
    string Surnames,
    DateOnly BirthDate,
    string Phone,
    string? AlternativePhone,
    string Email,
    string? Address,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    List<PatientAllergyResponse> Allergies);

public sealed record PatientPageResponse(
    PatientResponse[] Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

/// <summary>Sin Allergies — se agregan después de crear el paciente, desde el perfil médico.</summary>
public sealed record CreatePatientRequestBody(Guid PersonCode);

public sealed record PatientAllergyRequestBody(Guid AllergyCode, Guid SeverityCode, string? Notes);

namespace RxLink.Mvc.ApiClient.Patients;

public interface IPatientApiClient
{
    Task<PatientPageResponse> GetPageAsync(int page, int pageSize, string? search = null, CancellationToken ct = default);

    Task<PatientResponse> GetByCodeAsync(Guid code, CancellationToken ct = default);

    Task<PatientResponse> CreateAsync(CreatePatientRequestBody body, CancellationToken ct = default);

    Task DeactivateAsync(Guid code, CancellationToken ct = default);

    Task ActivateAsync(Guid code, CancellationToken ct = default);

    Task<PatientAllergyResponse> AddAllergyAsync(Guid patientCode, PatientAllergyRequestBody body, CancellationToken ct = default);

    Task<PatientAllergyResponse> UpdateAllergyAsync(Guid patientCode, Guid allergyCode, PatientAllergyRequestBody body, CancellationToken ct = default);

    Task RemoveAllergyAsync(Guid patientCode, Guid allergyCode, CancellationToken ct = default);
}

namespace RxLink.Mvc.ApiClient.Medications;

public interface IMedicationApiClient
{
    Task<MedicationPageResponse> GetPageAsync(int page, int pageSize, string? search, CancellationToken ct = default);
    Task<MedicationResponse> CreateAsync(MedicationRequestBody body, CancellationToken ct = default);
    Task<MedicationResponse> UpdateAsync(string code, MedicationRequestBody body, CancellationToken ct = default);
    Task DeactivateAsync(string code, CancellationToken ct = default);
    Task ActivateAsync(string code, CancellationToken ct = default);
}

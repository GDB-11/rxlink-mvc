namespace RxLink.Mvc.ApiClient.Allergies;

public interface IAllergyApiClient
{
    Task<AllergyPageResponse> GetPageAsync(int page, int pageSize, string? search, CancellationToken ct = default);
    Task<AllergyResponse> CreateAsync(AllergyRequestBody body, CancellationToken ct = default);
    Task<AllergyResponse> UpdateAsync(string code, AllergyRequestBody body, CancellationToken ct = default);
    Task DeactivateAsync(string code, CancellationToken ct = default);
    Task ActivateAsync(string code, CancellationToken ct = default);
}

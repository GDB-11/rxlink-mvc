namespace RxLink.Mvc.ApiClient.Insurances;

public interface IInsuranceApiClient
{
    Task<InsurancePageResponse> GetPageAsync(int page, int pageSize, string? search, CancellationToken ct = default);
    Task<InsuranceResponse> CreateAsync(InsuranceRequestBody body, CancellationToken ct = default);
    Task<InsuranceResponse> UpdateAsync(Guid code, InsuranceRequestBody body, CancellationToken ct = default);
    Task DeactivateAsync(Guid code, CancellationToken ct = default);
    Task ActivateAsync(Guid code, CancellationToken ct = default);
}

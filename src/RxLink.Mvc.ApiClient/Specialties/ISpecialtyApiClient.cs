namespace RxLink.Mvc.ApiClient.Specialties;

public interface ISpecialtyApiClient
{
    Task<SpecialtyPageResponse> GetPageAsync(int page, int pageSize, string? search, CancellationToken ct = default);
    Task<SpecialtyResponse> CreateAsync(SpecialtyRequestBody body, CancellationToken ct = default);
    Task<SpecialtyResponse> UpdateAsync(string code, SpecialtyRequestBody body, CancellationToken ct = default);
    Task DeactivateAsync(string code, CancellationToken ct = default);
    Task ActivateAsync(string code, CancellationToken ct = default);
}

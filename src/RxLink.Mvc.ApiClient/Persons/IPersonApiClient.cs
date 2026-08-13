namespace RxLink.Mvc.ApiClient.Persons;

public interface IPersonApiClient
{
    Task<PersonPageResponse> GetPageAsync(int page, int pageSize, string? search, CancellationToken ct = default);

    /// <summary>GET /api/person/available — personas sin cuenta de usuario ligada, para el selector de creación de usuarios.</summary>
    Task<PersonPageResponse> GetAvailableAsync(
        int page, int pageSize, string? search, bool excludeLinkedUsers, bool excludeLinkedPatients, CancellationToken ct = default);

    Task<PersonResponse> GetByCodeAsync(Guid code, CancellationToken ct = default);

    Task<PersonResponse> CreateAsync(PersonRequestBody body, CancellationToken ct = default);

    Task<PersonResponse> UpdateAsync(Guid code, PersonRequestBody body, CancellationToken ct = default);
}

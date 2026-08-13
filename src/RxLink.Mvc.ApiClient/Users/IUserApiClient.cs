namespace RxLink.Mvc.ApiClient.Users;

public interface IUserApiClient
{
    Task<UserPageResponse> GetPageAsync(
        int page, int pageSize, string? search, string? role, string? specialtyCode, CancellationToken ct = default);

    Task<UserResponse> GetByCodeAsync(Guid code, CancellationToken ct = default);

    Task<UserResponse> CreateAsync(CreateUserRequestBody body, CancellationToken ct = default);

    Task<UserResponse> UpdateAsync(Guid code, UpdateUserRequestBody body, CancellationToken ct = default);

    Task DeactivateAsync(Guid code, CancellationToken ct = default);

    Task ActivateAsync(Guid code, CancellationToken ct = default);
}

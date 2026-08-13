namespace RxLink.Mvc.ApiClient.Profile;

public interface IProfileApiClient
{
    Task<MyProfileResponse> GetMyProfileAsync(CancellationToken ct = default);

    Task ChangePasswordAsync(ChangePasswordRequestBody body, CancellationToken ct = default);
}

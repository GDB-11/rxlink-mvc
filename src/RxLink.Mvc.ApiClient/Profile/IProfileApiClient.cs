namespace RxLink.Mvc.ApiClient.Profile;

public interface IProfileApiClient
{
    Task<MyProfileResponse> GetMyProfileAsync(CancellationToken ct = default);
}

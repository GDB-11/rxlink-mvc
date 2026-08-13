using RxLink.Mvc.ApiClient.Profile;

namespace RxLink.Mvc.Web.ViewModels.Profile;

public sealed record ProfileViewModel(MyProfileResponse? Data, string Initials, string? MemberSinceLabel, string? Error);

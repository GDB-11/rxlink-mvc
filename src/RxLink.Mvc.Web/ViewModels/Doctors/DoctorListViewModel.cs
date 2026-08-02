using RxLink.Mvc.ApiClient.Specialties;
using RxLink.Mvc.ApiClient.Users;

namespace RxLink.Mvc.Web.ViewModels.Doctors;

public sealed record DoctorListViewModel(
    UserResponse[] Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string? Search,
    string? SpecialtyCode,
    IReadOnlyList<SpecialtyResponse> Specialties);

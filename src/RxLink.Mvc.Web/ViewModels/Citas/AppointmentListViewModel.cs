using RxLink.Mvc.ApiClient.Appointments;

namespace RxLink.Mvc.Web.ViewModels.Citas;

public sealed record AppointmentListViewModel(
    AppointmentResponse[] Items,
    int Total,
    int Page,
    int PageSize,
    string? PatientSearch,
    string? Date,
    string? StatusName,
    string? Error = null);

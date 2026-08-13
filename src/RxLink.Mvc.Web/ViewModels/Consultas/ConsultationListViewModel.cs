using RxLink.Mvc.ApiClient.Appointments;

namespace RxLink.Mvc.Web.ViewModels.Consultas;

public sealed record ConsultationListViewModel(
    AppointmentResponse[] Items,
    int Total,
    int Page,
    int PageSize,
    string? Date,
    string? StatusName,
    string? Error = null);

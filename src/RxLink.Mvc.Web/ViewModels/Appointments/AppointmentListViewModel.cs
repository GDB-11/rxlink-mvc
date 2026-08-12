using RxLink.Mvc.ApiClient.Appointments;

namespace RxLink.Mvc.Web.ViewModels.Appointments;

/// <summary>
/// Listado paginado de citas del administrador. La API de citas usa <c>Total</c> (no
/// <c>TotalCount</c>) y no trae <c>TotalPages</c>; las páginas se calculan en el controller.
/// </summary>
public sealed record AppointmentListViewModel(
    AppointmentResponse[] Items,
    int Page,
    int PageSize,
    int Total,
    int TotalPages,
    DateOnly? Date,
    string? StatusName,
    string? Error = null);

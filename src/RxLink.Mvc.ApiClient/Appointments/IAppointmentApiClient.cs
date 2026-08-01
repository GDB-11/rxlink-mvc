namespace RxLink.Mvc.ApiClient.Appointments;

public interface IAppointmentApiClient
{
    Task<AppointmentPageResponse> GetAdminAppointmentsAsync(
        int page, int pageSize, DateOnly? date = null, string? statusName = null, CancellationToken ct = default);

    Task<AppointmentPageResponse> GetDoctorAppointmentsAsync(
        int page, int pageSize, DateOnly? date = null, string? statusName = null, CancellationToken ct = default);

    Task AdminConfirmPaymentAsync(Guid appointmentCode, CancellationToken ct = default);
}

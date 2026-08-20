namespace RxLink.Mvc.ApiClient.Appointments;

public interface IAppointmentApiClient
{
    Task<AppointmentPageResponse> GetAdminAppointmentsAsync(
        int page, int pageSize, DateOnly? date = null, string? statusName = null, string? patientSearch = null, CancellationToken ct = default);

    Task<AppointmentPageResponse> GetDoctorAppointmentsAsync(
        int page, int pageSize, DateOnly? date = null, string? statusName = null, CancellationToken ct = default);

    /// <summary>Null insuranceCode means "particular" (no insurance).</summary>
    Task AdminConfirmPaymentAsync(Guid appointmentCode, Guid? insuranceCode, CancellationToken ct = default);

    Task AdminRevertPaymentAsync(Guid appointmentCode, CancellationToken ct = default);

    Task<AppointmentResponse> AdminCreateAsync(AdminCreateAppointmentRequestBody body, CancellationToken ct = default);

    Task<AppointmentResponse> GetByCodeAsync(Guid code, CancellationToken ct = default);

    Task CompleteAsync(Guid code, CancellationToken ct = default);

    Task NoShowAsync(Guid code, CancellationToken ct = default);
}

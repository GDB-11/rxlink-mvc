namespace RxLink.Mvc.ApiClient.Appointments;

public interface IAppointmentApiClient
{
    Task<AppointmentPageResponse> GetAdminAppointmentsAsync(
        int page, int pageSize, DateOnly? date = null, string? statusName = null, CancellationToken ct = default);

    Task<AppointmentPageResponse> GetDoctorAppointmentsAsync(
        int page, int pageSize, DateOnly? date = null, string? statusName = null, CancellationToken ct = default);

    Task AdminConfirmPaymentAsync(Guid appointmentCode, CancellationToken ct = default);

    Task<IReadOnlyList<ConsultationTypeItem>> GetConsultationTypesAsync(CancellationToken ct = default);

    Task<AvailableDatesResponse> GetAvailableDatesAsync(Guid doctorCode, CancellationToken ct = default);

    Task<AvailableSlotsResponse> GetAvailableSlotsAsync(Guid doctorCode, DateOnly date, CancellationToken ct = default);

    Task<AppointmentResponse> CreateAsync(CreateAppointmentRequest request, CancellationToken ct = default);
}

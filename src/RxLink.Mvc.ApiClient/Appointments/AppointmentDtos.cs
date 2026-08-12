namespace RxLink.Mvc.ApiClient.Appointments;

public sealed record AppointmentResponse(
    Guid AppointmentCode,
    Guid PatientCode,
    string PatientNames,
    string PatientSurnames,
    Guid DoctorCode,
    string DoctorNames,
    string DoctorSurnames,
    string SpecialtyName,
    string ConsultationTypeName,
    string StatusName,
    Guid StatusCode,
    DateTimeOffset ScheduledAt,
    string Date,
    string Time,
    DateTimeOffset CreatedAt);

public sealed record AppointmentPageResponse(
    AppointmentResponse[] Items,
    int Total,
    int Page,
    int PageSize);

public sealed record ConsultationTypeItem(string Code, string Name);

public sealed record AvailableDatesResponse(Guid DoctorCode, string[] AvailableDates);

public sealed record AvailableSlotItem(Guid AvailabilityCode, string Time);

public sealed record AvailableSlotsResponse(Guid DoctorCode, string Date, AvailableSlotItem[] Slots);

public sealed record CreateAppointmentRequest(Guid PatientCode, Guid AvailabilityCode, Guid ConsultationTypeCode);

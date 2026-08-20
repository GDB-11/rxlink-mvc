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
    DateTimeOffset CreatedAt,
    string? InsuranceName,
    decimal? CoveragePercentage,
    decimal? BaseAmount,
    decimal? PatientAmount);

public sealed record AppointmentPageResponse(
    AppointmentResponse[] Items,
    int Total,
    int Page,
    int PageSize);

public sealed record AdminCreateAppointmentRequestBody(
    Guid PatientCode,
    Guid AvailabilityCode,
    Guid ConsultationTypeCode,
    bool PayNow,
    Guid? InsuranceCode);

/// <summary>Null InsuranceCode means "particular" (no insurance).</summary>
public sealed record ConfirmPaymentRequestBody(Guid? InsuranceCode);

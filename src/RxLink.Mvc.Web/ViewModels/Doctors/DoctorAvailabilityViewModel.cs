namespace RxLink.Mvc.Web.ViewModels.Doctors;

public sealed record DoctorAvailabilityViewModel(
    Guid DoctorUserCode,
    string DoctorFullName,
    string? DoctorSpecialtyName,
    string BackHref,
    string Month,
    string MonthLabel,
    string PreviousMonth,
    string NextMonth,
    bool CanGoPrev,
    IReadOnlyList<AvailabilityCalendarDayViewModel> Days,
    string? Error,
    string? SubmitError);

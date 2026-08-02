using RxLink.Mvc.ApiClient.Availability;

namespace RxLink.Mvc.Web.ViewModels.Doctors;

public sealed record AvailabilityCalendarDayViewModel(DateOnly Date, bool IsCurrentMonth, IReadOnlyList<AvailabilityResponse> Slots);

namespace RxLink.Mvc.ApiClient.Availability;

public sealed record AvailabilityResponse(Guid AvailabilityCode, DateOnly Date, string StartTime, bool IsBooked, bool CanDelete);

public sealed record AvailabilitySlotItem(DateOnly Date, string StartTime);

public sealed record CreateAvailabilityRequest(IReadOnlyList<AvailabilitySlotItem> Slots);

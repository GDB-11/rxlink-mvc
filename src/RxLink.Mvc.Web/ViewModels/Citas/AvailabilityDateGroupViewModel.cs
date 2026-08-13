using RxLink.Mvc.ApiClient.Availability;

namespace RxLink.Mvc.Web.ViewModels.Citas;

public sealed record AvailabilityDateGroupViewModel(DateOnly Date, IReadOnlyList<AvailabilityResponse> Slots);

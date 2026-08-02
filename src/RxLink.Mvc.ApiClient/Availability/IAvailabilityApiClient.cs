namespace RxLink.Mvc.ApiClient.Availability;

public interface IAvailabilityApiClient
{
    Task<IReadOnlyList<AvailabilityResponse>> GetAvailabilityAsync(Guid doctorCode, string month, CancellationToken ct = default);
    Task<IReadOnlyList<AvailabilityResponse>> CreateAsync(Guid doctorCode, CreateAvailabilityRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid availabilityCode, CancellationToken ct = default);
}

namespace RxLink.Mvc.ApiClient.Lookups;

public interface ILookupsApiClient
{
    Task<MedicationLookupsResponse> GetMedicationLookupsAsync(CancellationToken ct = default);
}

using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Lookups;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class LookupsApiClient : ILookupsApiClient
{
    private readonly HttpClient _httpClient;

    public LookupsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<MedicationLookupsResponse> GetMedicationLookupsAsync(CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync("/api/lookups/medications", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<MedicationLookupsResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<UserLookupsResponse> GetUserLookupsAsync(CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync("/api/lookups/users", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<UserLookupsResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<PatientLookupsResponse> GetPatientLookupsAsync(CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync("/api/lookups/patients", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PatientLookupsResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<PrescriptionLookupsResponse> GetPrescriptionLookupsAsync(CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync("/api/lookups/prescriptions", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PrescriptionLookupsResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<AppointmentLookupsResponse> GetAppointmentLookupsAsync(CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync("/api/lookups/appointments", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<AppointmentLookupsResponse>(RxLinkJsonOptions.Default, ct))!;
    }
}

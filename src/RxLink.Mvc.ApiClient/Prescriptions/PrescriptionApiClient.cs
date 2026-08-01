using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Prescriptions;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class PrescriptionApiClient : IPrescriptionApiClient
{
    private readonly HttpClient _httpClient;

    public PrescriptionApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<DoctorDraftPrescriptionResponse>> GetDoctorDraftPrescriptionsAsync(CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync("/api/doctor/prescriptions/drafts", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<List<DoctorDraftPrescriptionResponse>>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<IReadOnlyList<NurseDispensationResponse>> GetNurseDispensationsAsync(DateOnly? date = null, CancellationToken ct = default)
    {
        string query = date is not null ? $"?date={Uri.EscapeDataString(date.Value.ToString("yyyy-MM-dd"))}" : string.Empty;
        var response = await _httpClient.GetAsync($"/api/nurse/dispensations{query}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<List<NurseDispensationResponse>>(RxLinkJsonOptions.Default, ct))!;
    }
}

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

    public async Task<PrescriptionResponse> GetByCodeAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"/api/prescription/{code}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PrescriptionResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<PrescriptionResponse> CreateAsync(CreatePrescriptionRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/prescription", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PrescriptionResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<PrescriptionResponse> UpdateAsync(Guid code, UpdatePrescriptionRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/prescription/{code}", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PrescriptionResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task SignAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/prescription/{code}/sign", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task SuspendAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/prescription/{code}/suspend", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task ReactivateAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/prescription/{code}/reactivate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task CancelAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/prescription/{code}/cancel", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task DispenseAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/prescription/{code}/dispense", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }
}

using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Patients;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class PatientApiClient : IPatientApiClient
{
    private readonly HttpClient _httpClient;

    public PatientApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PatientPageResponse> GetPageAsync(int page, int pageSize, string? search = null, CancellationToken ct = default)
    {
        var query = new List<string>
        {
            $"page={Uri.EscapeDataString(page.ToString())}",
            $"pageSize={Uri.EscapeDataString(pageSize.ToString())}"
        };
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search.Trim())}");

        var response = await _httpClient.GetAsync($"/api/patient?{string.Join('&', query)}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PatientPageResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<PatientResponse> GetByCodeAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"/api/patient/{code}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PatientResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<PatientResponse> CreateAsync(CreatePatientRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/patient", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PatientResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task DeactivateAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/patient/{code}/deactivate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task ActivateAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/patient/{code}/activate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task<PatientAllergyResponse> AddAllergyAsync(Guid patientCode, PatientAllergyRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync($"/api/patient/{patientCode}/allergies", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PatientAllergyResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<PatientAllergyResponse> UpdateAllergyAsync(Guid patientCode, Guid allergyCode, PatientAllergyRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/patient/{patientCode}/allergies/{allergyCode}", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<PatientAllergyResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task RemoveAllergyAsync(Guid patientCode, Guid allergyCode, CancellationToken ct = default)
    {
        var response = await _httpClient.DeleteAsync($"/api/patient/{patientCode}/allergies/{allergyCode}", ct);
        await response.EnsureApiSuccessAsync(ct);
    }
}

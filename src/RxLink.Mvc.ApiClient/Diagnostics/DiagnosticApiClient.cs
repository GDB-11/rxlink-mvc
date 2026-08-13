using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Diagnostics;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class DiagnosticApiClient : IDiagnosticApiClient
{
    private readonly HttpClient _httpClient;

    public DiagnosticApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<DiagnosticPageResponse> GetPageAsync(Guid patientCode, int page, int pageSize, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync(
            $"/api/patient/{patientCode}/diagnostics?page={page}&pageSize={pageSize}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<DiagnosticPageResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<DiagnosticResponse> CreateAsync(CreateDiagnosticRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/diagnostic", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<DiagnosticResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<DiagnosticResponse> UpdateAsync(Guid code, UpdateDiagnosticRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/diagnostic/{code}", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<DiagnosticResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task DeactivateAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/diagnostic/{code}/deactivate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task ActivateAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/diagnostic/{code}/activate", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }
}

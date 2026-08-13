namespace RxLink.Mvc.ApiClient.Diagnostics;

public interface IDiagnosticApiClient
{
    Task<DiagnosticPageResponse> GetPageAsync(Guid patientCode, int page, int pageSize, CancellationToken ct = default);

    Task<DiagnosticResponse> CreateAsync(CreateDiagnosticRequestBody body, CancellationToken ct = default);

    Task<DiagnosticResponse> UpdateAsync(Guid code, UpdateDiagnosticRequestBody body, CancellationToken ct = default);

    Task DeactivateAsync(Guid code, CancellationToken ct = default);

    Task ActivateAsync(Guid code, CancellationToken ct = default);
}

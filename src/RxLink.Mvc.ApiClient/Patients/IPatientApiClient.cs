namespace RxLink.Mvc.ApiClient.Patients;

public interface IPatientApiClient
{
    Task<PatientPageResponse> GetPageAsync(int page, int pageSize, string? search = null, CancellationToken ct = default);
}

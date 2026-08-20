using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient.Appointments;

/// <summary>El HttpClient está registrado con AuthTokenHandler — el Bearer se adjunta automáticamente.</summary>
public sealed class AppointmentApiClient : IAppointmentApiClient
{
    private readonly HttpClient _httpClient;

    public AppointmentApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<AppointmentPageResponse> GetAdminAppointmentsAsync(
        int page, int pageSize, DateOnly? date = null, string? statusName = null, string? patientSearch = null, CancellationToken ct = default) =>
        GetPageAsync("/api/admin/appointments", page, pageSize, date, statusName, patientSearch, ct);

    public Task<AppointmentPageResponse> GetDoctorAppointmentsAsync(
        int page, int pageSize, DateOnly? date = null, string? statusName = null, CancellationToken ct = default) =>
        GetPageAsync("/api/doctor/appointments", page, pageSize, date, statusName, patientSearch: null, ct);

    public async Task AdminConfirmPaymentAsync(Guid appointmentCode, Guid? insuranceCode, CancellationToken ct = default)
    {
        var content = JsonContent.Create(new ConfirmPaymentRequestBody(insuranceCode), options: RxLinkJsonOptions.Default);
        var response = await _httpClient.PatchAsync($"/api/appointment/{appointmentCode}/admin-confirm-payment", content, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task AdminRevertPaymentAsync(Guid appointmentCode, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/appointment/{appointmentCode}/admin-revert-payment", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task<AppointmentResponse> AdminCreateAsync(AdminCreateAppointmentRequestBody body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/admin/appointment", body, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<AppointmentResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<AppointmentResponse> GetByCodeAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"/api/appointment/{code}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<AppointmentResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task CompleteAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/appointment/{code}/complete", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task NoShowAsync(Guid code, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/appointment/{code}/no-show", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    private async Task<AppointmentPageResponse> GetPageAsync(
        string path, int page, int pageSize, DateOnly? date, string? statusName, string? patientSearch, CancellationToken ct)
    {
        var query = new List<string>
        {
            $"page={Uri.EscapeDataString(page.ToString())}",
            $"pageSize={Uri.EscapeDataString(pageSize.ToString())}"
        };
        if (date is not null) query.Add($"date={Uri.EscapeDataString(date.Value.ToString("yyyy-MM-dd"))}");
        if (!string.IsNullOrWhiteSpace(statusName)) query.Add($"statusName={Uri.EscapeDataString(statusName)}");
        if (!string.IsNullOrWhiteSpace(patientSearch)) query.Add($"patientSearch={Uri.EscapeDataString(patientSearch.Trim())}");

        var response = await _httpClient.GetAsync($"{path}?{string.Join('&', query)}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<AppointmentPageResponse>(RxLinkJsonOptions.Default, ct))!;
    }
}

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
        int page, int pageSize, DateOnly? date = null, string? statusName = null, CancellationToken ct = default) =>
        GetPageAsync("/api/admin/appointments", page, pageSize, date, statusName, ct);

    public Task<AppointmentPageResponse> GetDoctorAppointmentsAsync(
        int page, int pageSize, DateOnly? date = null, string? statusName = null, CancellationToken ct = default) =>
        GetPageAsync("/api/doctor/appointments", page, pageSize, date, statusName, ct);

    public async Task AdminConfirmPaymentAsync(Guid appointmentCode, CancellationToken ct = default)
    {
        var response = await _httpClient.PatchAsync($"/api/appointment/{appointmentCode}/admin-confirm-payment", content: null, ct);
        await response.EnsureApiSuccessAsync(ct);
    }

    public async Task<IReadOnlyList<ConsultationTypeItem>> GetConsultationTypesAsync(CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync("/api/consultationtype", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<ConsultationTypeItem[]>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<AvailableDatesResponse> GetAvailableDatesAsync(Guid doctorCode, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"/api/doctor/{doctorCode}/available-dates", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<AvailableDatesResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<AvailableSlotsResponse> GetAvailableSlotsAsync(Guid doctorCode, DateOnly date, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"/api/doctor/{doctorCode}/available-slots?date={date:yyyy-MM-dd}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<AvailableSlotsResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    public async Task<AppointmentResponse> CreateAsync(CreateAppointmentRequest request, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/admin/appointment", request, RxLinkJsonOptions.Default, ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<AppointmentResponse>(RxLinkJsonOptions.Default, ct))!;
    }

    private async Task<AppointmentPageResponse> GetPageAsync(
        string path, int page, int pageSize, DateOnly? date, string? statusName, CancellationToken ct)
    {
        var query = new List<string>
        {
            $"page={Uri.EscapeDataString(page.ToString())}",
            $"pageSize={Uri.EscapeDataString(pageSize.ToString())}"
        };
        if (date is not null) query.Add($"date={Uri.EscapeDataString(date.Value.ToString("yyyy-MM-dd"))}");
        if (!string.IsNullOrWhiteSpace(statusName)) query.Add($"statusName={Uri.EscapeDataString(statusName)}");

        var response = await _httpClient.GetAsync($"{path}?{string.Join('&', query)}", ct);
        await response.EnsureApiSuccessAsync(ct);
        return (await response.Content.ReadFromJsonAsync<AppointmentPageResponse>(RxLinkJsonOptions.Default, ct))!;
    }
}

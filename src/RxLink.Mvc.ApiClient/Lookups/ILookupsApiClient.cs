namespace RxLink.Mvc.ApiClient.Lookups;

public interface ILookupsApiClient
{
    Task<MedicationLookupsResponse> GetMedicationLookupsAsync(CancellationToken ct = default);

    Task<UserLookupsResponse> GetUserLookupsAsync(CancellationToken ct = default);

    Task<PatientLookupsResponse> GetPatientLookupsAsync(CancellationToken ct = default);

    Task<PrescriptionLookupsResponse> GetPrescriptionLookupsAsync(CancellationToken ct = default);

    Task<AppointmentLookupsResponse> GetAppointmentLookupsAsync(CancellationToken ct = default);
}

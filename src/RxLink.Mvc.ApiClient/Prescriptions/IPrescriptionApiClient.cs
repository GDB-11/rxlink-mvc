namespace RxLink.Mvc.ApiClient.Prescriptions;

public interface IPrescriptionApiClient
{
    Task<IReadOnlyList<DoctorDraftPrescriptionResponse>> GetDoctorDraftPrescriptionsAsync(CancellationToken ct = default);

    Task<IReadOnlyList<NurseDispensationResponse>> GetNurseDispensationsAsync(DateOnly? date = null, CancellationToken ct = default);
}

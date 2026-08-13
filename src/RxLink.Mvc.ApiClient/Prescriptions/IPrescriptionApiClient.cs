namespace RxLink.Mvc.ApiClient.Prescriptions;

public interface IPrescriptionApiClient
{
    Task<IReadOnlyList<DoctorDraftPrescriptionResponse>> GetDoctorDraftPrescriptionsAsync(CancellationToken ct = default);

    Task<IReadOnlyList<NurseDispensationResponse>> GetNurseDispensationsAsync(DateOnly? date = null, CancellationToken ct = default);

    Task<PrescriptionResponse> GetByCodeAsync(Guid code, CancellationToken ct = default);

    Task<PrescriptionResponse> CreateAsync(CreatePrescriptionRequestBody body, CancellationToken ct = default);

    Task<PrescriptionResponse> UpdateAsync(Guid code, UpdatePrescriptionRequestBody body, CancellationToken ct = default);

    Task SignAsync(Guid code, CancellationToken ct = default);

    Task SuspendAsync(Guid code, CancellationToken ct = default);

    Task ReactivateAsync(Guid code, CancellationToken ct = default);

    Task CancelAsync(Guid code, CancellationToken ct = default);

    Task DispenseAsync(Guid code, CancellationToken ct = default);
}

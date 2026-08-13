using RxLink.Mvc.ApiClient.Lookups;

namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed record PrescriptionFormModalViewModel(
    PrescriptionFormViewModel Form,
    int VisibleRowCount,
    IReadOnlyList<MedicationLookupItem> Medications,
    IReadOnlyList<GuidLookupItemResponse> AdministrationRoutes,
    IReadOnlyList<GuidLookupItemResponse> Frequencies,
    Guid PatientCode,
    int Page);

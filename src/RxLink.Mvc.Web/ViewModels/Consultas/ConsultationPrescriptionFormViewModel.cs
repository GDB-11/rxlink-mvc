using RxLink.Mvc.ApiClient.Lookups;
using RxLink.Mvc.Web.ViewModels.Patients;

namespace RxLink.Mvc.Web.ViewModels.Consultas;

public sealed record ConsultationPrescriptionFormViewModel(
    PrescriptionFormViewModel Form,
    int VisibleRowCount,
    IReadOnlyList<MedicationLookupItem> Medications,
    IReadOnlyList<GuidLookupItemResponse> AdministrationRoutes,
    IReadOnlyList<GuidLookupItemResponse> Frequencies,
    Guid AppointmentCode);

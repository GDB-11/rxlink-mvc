using RxLink.Mvc.ApiClient.Appointments;

namespace RxLink.Mvc.Web.ViewModels.Consultas;

public sealed record ConsultationRoomViewModel(
    AppointmentResponse? Appointment,
    DiagnosticSectionViewModel? DiagnosticSection,
    PrescriptionSectionViewModel? PrescriptionSection,
    CompleteSectionViewModel? CompleteSection,
    string? Error = null);

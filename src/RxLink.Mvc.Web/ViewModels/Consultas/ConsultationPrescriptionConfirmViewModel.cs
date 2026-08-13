namespace RxLink.Mvc.Web.ViewModels.Consultas;

public sealed record ConsultationPrescriptionConfirmViewModel(Guid AppointmentCode, Guid PrescriptionCode, string? Error = null);

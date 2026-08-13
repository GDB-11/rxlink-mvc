using RxLink.Mvc.ApiClient.Appointments;

namespace RxLink.Mvc.Web.ViewModels.Consultas;

public sealed record ConsultationRowViewModel(AppointmentResponse Item, bool Confirming, string? Error = null);

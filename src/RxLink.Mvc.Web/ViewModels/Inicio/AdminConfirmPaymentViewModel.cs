using RxLink.Mvc.ApiClient.Lookups;

namespace RxLink.Mvc.Web.ViewModels.Inicio;

/// <summary>Resuelve el pago de una cita PendientePago desde el panel de administrador (ver _ConfirmPaymentModal.cshtml).</summary>
public sealed record AdminConfirmPaymentViewModel(
    Guid AppointmentCode,
    string PaymentMode,
    Guid? InsuranceCode,
    InsuranceLookupItemResponse[] Insurances,
    string? Error);

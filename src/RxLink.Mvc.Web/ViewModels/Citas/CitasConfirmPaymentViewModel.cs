using RxLink.Mvc.ApiClient.Lookups;

namespace RxLink.Mvc.Web.ViewModels.Citas;

/// <summary>
/// Resuelve el pago de una cita PendientePago — el admin elige Seguro/Particular (ver
/// _ConfirmPaymentModal.cshtml). Basta con AppointmentCode/PaymentMode/InsuranceCode para
/// resolver, pero se conserva el contexto de filtros de la lista para poder repintar
/// _Table.cshtml tal como estaba una vez confirmado.
/// </summary>
public sealed record CitasConfirmPaymentViewModel(
    Guid AppointmentCode,
    string PaymentMode,
    Guid? InsuranceCode,
    InsuranceLookupItemResponse[] Insurances,
    string? Error,
    string? PatientSearch,
    string? Date,
    string? StatusName,
    int Page);

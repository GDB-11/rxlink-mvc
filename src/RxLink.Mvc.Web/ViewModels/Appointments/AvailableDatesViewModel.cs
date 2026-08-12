using RxLink.Mvc.ApiClient.Appointments;

namespace RxLink.Mvc.Web.ViewModels.Appointments;

/// <summary>
/// Fechas disponibles de un médico para el selector en cascada de nueva cita.
/// <c>ResetSlots</c> solo es true cuando el partial se devuelve como respuesta htmx del
/// selector de médico (para limpiar el horario vía OOB); en el render de página completa
/// queda inerte y evita ids duplicados.
/// </summary>
public sealed record AvailableDatesViewModel(
    AvailableDatesResponse? Data,
    DateOnly? SelectedDate,
    string? Error = null,
    bool ResetSlots = false);

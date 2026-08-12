using RxLink.Mvc.ApiClient.Appointments;

namespace RxLink.Mvc.Web.ViewModels.Appointments;

/// <summary>Horarios disponibles de un médico para una fecha — selector en cascada de nueva cita.</summary>
public sealed record AvailableSlotsViewModel(AvailableSlotsResponse? Data, Guid? SelectedAvailabilityCode, string? Error = null);

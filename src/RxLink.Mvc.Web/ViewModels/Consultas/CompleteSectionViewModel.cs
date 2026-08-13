namespace RxLink.Mvc.Web.ViewModels.Consultas;

public sealed record CompleteSectionViewModel(
    Guid AppointmentCode,
    bool CanComplete,
    bool Confirming,
    string? Error = null);

namespace RxLink.Mvc.Web.ViewModels.Inicio;

/// <summary>Solo la propiedad correspondiente al rol del usuario autenticado viene poblada.</summary>
public sealed record InicioViewModel(
    AdminDashboardViewModel? Admin,
    DoctorDashboardViewModel? Doctor,
    NurseDashboardViewModel? Nurse);

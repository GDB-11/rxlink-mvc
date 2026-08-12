using RxLink.Mvc.ApiClient.Patients;

namespace RxLink.Mvc.Web.ViewModels.Appointments;

/// <summary>Resultados del buscador de pacientes del formulario de nueva cita.</summary>
public sealed record AppointmentPatientSearchViewModel(
    IReadOnlyList<PatientResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string? Search);

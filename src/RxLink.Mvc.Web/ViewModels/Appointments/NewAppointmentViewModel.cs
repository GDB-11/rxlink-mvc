using RxLink.Mvc.ApiClient.Appointments;
using RxLink.Mvc.ApiClient.Users;

namespace RxLink.Mvc.Web.ViewModels.Appointments;

/// <summary>Página de creación de cita: formulario + datos de los selectores (médicos, tipos de consulta, fechas y horarios).</summary>
public sealed record NewAppointmentViewModel(
    AppointmentFormViewModel Form,
    AppointmentPatientSearchViewModel PatientSearch,
    UserResponse[] Doctors,
    IReadOnlyList<ConsultationTypeItem> ConsultationTypes,
    AvailableDatesViewModel? Dates,
    AvailableSlotsViewModel? Slots,
    string? Error = null);

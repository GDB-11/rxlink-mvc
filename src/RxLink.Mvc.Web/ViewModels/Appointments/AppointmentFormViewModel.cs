using System.ComponentModel.DataAnnotations;

namespace RxLink.Mvc.Web.ViewModels.Appointments;

/// <summary>Formulario de creación de cita desde el panel del administrador.</summary>
public sealed class AppointmentFormViewModel
{
    [Required(ErrorMessage = "Seleccione el paciente.")]
    public Guid? PatientCode { get; set; }

    /// <summary>Nombre en pantalla del paciente elegido (viaja como campo oculto para repintar la ficha tras un error).</summary>
    public string? PatientDisplayName { get; set; }

    [Required(ErrorMessage = "Seleccione el médico.")]
    public Guid? DoctorCode { get; set; }

    [Required(ErrorMessage = "Seleccione la fecha.")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Seleccione el horario.")]
    public Guid? AvailabilityCode { get; set; }

    [Required(ErrorMessage = "Seleccione el tipo de consulta.")]
    public Guid? ConsultationTypeCode { get; set; }
}

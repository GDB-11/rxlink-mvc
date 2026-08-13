using System.ComponentModel.DataAnnotations;

namespace RxLink.Mvc.Web.ViewModels.Patients;

/// <summary>
/// Reutilizado por PatientsController (solo edición — esa página nunca tiene un
/// AppointmentCode para crear) y por ConsultasController (creación y edición, ya que
/// ahí sí existe un AppointmentCode real).
/// </summary>
public sealed class DiagnosticFormViewModel
{
    /// <summary>Null en modo creación (solo posible desde Consultas); el código en edición.</summary>
    public Guid? DiagnosticCode { get; set; }

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(1000, ErrorMessage = "La descripción no debe superar 1000 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateOnly? DiagnosedAt { get; set; }

    public string? Notes { get; set; }
}

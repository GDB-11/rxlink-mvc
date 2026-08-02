using System.ComponentModel.DataAnnotations;

namespace RxLink.Mvc.Web.ViewModels.Medications;

public sealed class MedicationFormViewModel
{
    /// <summary>Null en modo creación; el código que se está editando en modo edición.</summary>
    public string? MedicationCode { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una forma farmacéutica.")]
    public int PharmaceuticalFormId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una vía de administración.")]
    public int AdministrationRouteId { get; set; }

    [Required(ErrorMessage = "El nombre genérico es obligatorio.")]
    [StringLength(200, ErrorMessage = "El nombre genérico no debe superar 200 caracteres.")]
    public string GenericName { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "El nombre comercial no debe superar 200 caracteres.")]
    public string? CommercialName { get; set; }

    [Required(ErrorMessage = "La concentración es obligatoria.")]
    [StringLength(50, ErrorMessage = "La concentración no debe superar 50 caracteres.")]
    public string Concentration { get; set; } = string.Empty;

    public bool IsEditMode => MedicationCode is not null;
}

using System.ComponentModel.DataAnnotations;

namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed class PrescriptionFormViewModel
{
    /// <summary>Null en modo creación; el código que se está editando (solo posible en estado Borrador).</summary>
    public Guid? PrescriptionCode { get; set; }

    public Guid DiagnosticCode { get; set; }

    public string? Notes { get; set; }

    [Required(ErrorMessage = "La fecha de vigencia es obligatoria.")]
    public DateOnly? ValidUntil { get; set; }

    public List<PrescriptionDetailLineViewModel> Lines { get; set; } = [];

    public bool IsEditMode => PrescriptionCode is not null;
}

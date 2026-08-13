using System.ComponentModel.DataAnnotations;

namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed class PatientAllergyFormViewModel
{
    /// <summary>Null en modo creación; el código de PatientAllergy que se está editando en modo edición.</summary>
    public Guid? PatientAllergyCode { get; set; }

    public Guid? AllergyCode { get; set; }
    public string? AllergyName { get; set; }

    [Required(ErrorMessage = "Seleccione la severidad.")]
    public Guid? SeverityCode { get; set; }

    public string? Notes { get; set; }

    public bool IsEditMode => PatientAllergyCode is not null;
}

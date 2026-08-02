using System.ComponentModel.DataAnnotations;

namespace RxLink.Mvc.Web.ViewModels.Allergies;

public sealed class AllergyFormViewModel
{
    /// <summary>Null en modo creación; el código que se está editando en modo edición.</summary>
    public string? AllergyCode { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no debe superar 150 caracteres.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsEditMode => AllergyCode is not null;
}

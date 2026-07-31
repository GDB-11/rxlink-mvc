using System.ComponentModel.DataAnnotations;

namespace RxLink.Mvc.Web.ViewModels.Specialties;

public sealed class SpecialtyFormViewModel
{
    /// <summary>Null en modo creación; el código que se está editando en modo edición.</summary>
    public string? SpecialtyCode { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no debe superar 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    public bool IsEditMode => SpecialtyCode is not null;
}

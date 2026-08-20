using System.ComponentModel.DataAnnotations;

namespace RxLink.Mvc.Web.ViewModels.Insurances;

public sealed class InsuranceFormViewModel
{
    /// <summary>Null en modo creación; el código que se está editando en modo edición.</summary>
    public Guid? InsuranceCode { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no debe superar 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "Ingrese un porcentaje de cobertura entre 0 y 100.")]
    public decimal CoveragePercentage { get; set; }

    public bool IsEditMode => InsuranceCode is not null;
}

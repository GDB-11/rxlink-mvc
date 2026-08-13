using System.ComponentModel.DataAnnotations;

namespace RxLink.Mvc.Web.ViewModels.Persons;

public sealed class PersonFormViewModel
{
    /// <summary>Null en modo creación; el código que se está editando en modo edición.</summary>
    public Guid? PersonCode { get; set; }

    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(200, ErrorMessage = "Los nombres no deben superar 200 caracteres.")]
    public string Names { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(150, ErrorMessage = "Los apellidos no deben superar 150 caracteres.")]
    public string Surnames { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    public DateOnly? BirthDate { get; set; }

    [Required(ErrorMessage = "Seleccione el sexo.")]
    public Guid? SexCode { get; set; }

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(30, ErrorMessage = "El teléfono no debe superar 30 caracteres.")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(30, ErrorMessage = "El teléfono alternativo no debe superar 30 caracteres.")]
    public string? AlternativePhone { get; set; }

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [StringLength(254, ErrorMessage = "El correo no debe superar 254 caracteres.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    public string Email { get; set; } = string.Empty;

    public string? Address { get; set; }

    [StringLength(200, ErrorMessage = "El nombre de contacto de emergencia no debe superar 200 caracteres.")]
    public string? EmergencyContactName { get; set; }

    [StringLength(30, ErrorMessage = "El teléfono de emergencia no debe superar 30 caracteres.")]
    public string? EmergencyContactPhone { get; set; }

    [Required(ErrorMessage = "Seleccione el tipo de documento.")]
    public Guid? DocumentTypeCode { get; set; }

    [Required(ErrorMessage = "El número de documento es obligatorio.")]
    [StringLength(50, ErrorMessage = "El número de documento no debe superar 50 caracteres.")]
    public string DocumentNumber { get; set; } = string.Empty;

    public bool IsEditMode => PersonCode is not null;
}

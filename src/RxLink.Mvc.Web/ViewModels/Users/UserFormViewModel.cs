using System.ComponentModel.DataAnnotations;

namespace RxLink.Mvc.Web.ViewModels.Users;

public sealed class UserFormViewModel
{
    /// <summary>Null en modo creación; el código que se está editando en modo edición.</summary>
    public Guid? UserCode { get; set; }

    // Persona — elegida vía el buscador en modo creación; fija (solo lectura) en modo edición.
    public Guid? PersonCode { get; set; }
    public string? PersonDisplayName { get; set; }
    public string? PersonDocumentSummary { get; set; }

    [Required(ErrorMessage = "Seleccione el rol.")]
    public string RoleName { get; set; } = string.Empty;

    public Guid? SpecialtyCode { get; set; }

    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre de usuario no debe superar 100 caracteres.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo de cuenta es obligatorio.")]
    [StringLength(254, ErrorMessage = "El correo no debe superar 254 caracteres.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Solo se exige en modo creación (verificación manual en el controlador) — la API no la expone en modo edición.</summary>
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    public string? Password { get; set; }

    [StringLength(100, ErrorMessage = "El número de licencia no debe superar 100 caracteres.")]
    public string? LicenseNumber { get; set; }

    public bool IsEditMode => UserCode is not null;
}

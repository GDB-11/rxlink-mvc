namespace RxLink.Mvc.Web.ViewModels.Patients;

/// <summary>
/// Solo modo creación — el original (rxlink-sv) tiene un modo edición para el N.° de
/// historia clínica pero su botón "Editar" está deshabilitado/comentado en el código
/// fuente y nunca se invoca; se omite aquí para no construir una ruta muerta.
/// </summary>
public sealed class PatientFormViewModel
{
    public Guid? PersonCode { get; set; }
    public string? PersonDisplayName { get; set; }
    public string? PersonDocumentSummary { get; set; }
}

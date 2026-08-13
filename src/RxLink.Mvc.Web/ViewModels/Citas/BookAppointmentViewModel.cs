using RxLink.Mvc.ApiClient.Lookups;

namespace RxLink.Mvc.Web.ViewModels.Citas;

/// <summary>
/// Estado completo del asistente de 3 pasos para registrar una cita — reconstruido en
/// cada petición a partir de los campos ocultos posteados/enviados por query string
/// (no hay sesión de servidor; ver CitasController).
/// </summary>
public sealed class BookAppointmentViewModel
{
    public int Step { get; set; } = 1;

    // Paso 1 — Paciente
    public Guid? PatientCode { get; set; }
    public string? PatientDisplayName { get; set; }

    // Paso 2 — Médico y horario
    public Guid? DoctorCode { get; set; }
    public string? DoctorDisplayName { get; set; }
    public string CurrentMonth { get; set; } = DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime).ToString("yyyy-MM");
    public IReadOnlyList<AvailabilityDateGroupViewModel> SlotGroups { get; set; } = [];
    public string? SlotsError { get; set; }

    public Guid? AvailabilityCode { get; set; }
    public DateOnly? SlotDate { get; set; }
    public string? SlotStartTime { get; set; }

    // Paso 3 — Tipo de consulta y pago
    public IReadOnlyList<GuidLookupItemResponse> ConsultationTypes { get; set; } = [];
    public Guid? ConsultationTypeCode { get; set; }
    public bool IsPaid { get; set; }

    public string? Error { get; set; }
}

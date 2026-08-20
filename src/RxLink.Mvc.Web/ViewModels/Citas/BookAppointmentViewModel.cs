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
    public Guid? DoctorSpecialtyCode { get; set; }
    public string CurrentMonth { get; set; } = DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime).ToString("yyyy-MM");
    public IReadOnlyList<AvailabilityDateGroupViewModel> SlotGroups { get; set; } = [];
    public string? SlotsError { get; set; }

    public Guid? AvailabilityCode { get; set; }
    public DateOnly? SlotDate { get; set; }
    public string? SlotStartTime { get; set; }

    // Paso 3 — Tipo de consulta y pago
    public IReadOnlyList<GuidLookupItemResponse> ConsultationTypes { get; set; } = [];
    public Guid? ConsultationTypeCode { get; set; }

    /// <summary>"insurance" | "particular" | "later" — mirrors bookAppointment.svelte.ts's PaymentMode.</summary>
    public string PaymentMode { get; set; } = "later";
    public Guid? InsuranceCode { get; set; }
    public IReadOnlyList<InsuranceLookupItemResponse> Insurances { get; set; } = [];
    public IReadOnlyList<SpecialtyPricingLookupItemResponse> SpecialtyPricing { get; set; } = [];

    public string? Error { get; set; }

    /// <summary>Base price for the selected doctor's specialty + consultation type (null until both are known).</summary>
    public decimal? BasePrice
    {
        get
        {
            if (DoctorSpecialtyCode is not Guid specialtyCode || ConsultationTypeCode is not Guid consultationTypeCode) return null;
            var pricing = SpecialtyPricing.FirstOrDefault(s => s.Code == specialtyCode);
            if (pricing is null) return null;
            var consultationType = ConsultationTypes.FirstOrDefault(ct => ct.Code == consultationTypeCode);
            return consultationType?.Name == "Presencial" ? pricing.PriceInPerson : pricing.PriceVirtual;
        }
    }

    public InsuranceLookupItemResponse? SelectedInsurance =>
        InsuranceCode is Guid code ? Insurances.FirstOrDefault(i => i.Code == code) : null;

    public decimal CoveragePercentage =>
        PaymentMode == "insurance" && SelectedInsurance is not null ? SelectedInsurance.CoveragePercentage : 0;

    public decimal? CoveredAmount =>
        BasePrice is decimal basePrice ? Math.Round(basePrice * CoveragePercentage / 100m, 2) : null;

    public decimal? PatientAmount =>
        BasePrice is decimal basePrice && CoveredAmount is decimal coveredAmount ? basePrice - coveredAmount : null;

    public bool PaymentResolved =>
        PaymentMode == "particular" || (PaymentMode == "insurance" && InsuranceCode is not null);

    public bool ShowBreakdown => BasePrice is not null && PaymentResolved;
    public bool PriceUnknown => BasePrice is null && PaymentResolved;
}

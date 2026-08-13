namespace RxLink.Mvc.Web.ViewModels.Patients;

public sealed class PrescriptionDetailLineViewModel
{
    public Guid? MedicationCode { get; set; }
    public string? Dose { get; set; }
    public Guid? AdministrationRouteCode { get; set; }
    public Guid? FrequencyCode { get; set; }
    public int? DurationDays { get; set; }
    public string? Instructions { get; set; }

    public bool HasAnyValue =>
        MedicationCode is not null || !string.IsNullOrWhiteSpace(Dose) ||
        AdministrationRouteCode is not null || FrequencyCode is not null ||
        DurationDays is not null || !string.IsNullOrWhiteSpace(Instructions);

    public bool IsComplete =>
        MedicationCode is not null && !string.IsNullOrWhiteSpace(Dose) &&
        AdministrationRouteCode is not null && FrequencyCode is not null &&
        DurationDays is > 0;
}

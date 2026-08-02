namespace RxLink.Mvc.Web.ViewModels.Medications;

public sealed record MedicationConfirmViewModel(string MedicationCode, string GenericName, string? Error = null);

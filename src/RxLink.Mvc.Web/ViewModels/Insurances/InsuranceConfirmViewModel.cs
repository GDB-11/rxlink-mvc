namespace RxLink.Mvc.Web.ViewModels.Insurances;

public sealed record InsuranceConfirmViewModel(Guid InsuranceCode, string Name, string? Error = null);

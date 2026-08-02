namespace RxLink.Mvc.ApiClient.Lookups;

public sealed record LookupItemResponse(int Id, string Name);

public sealed record MedicationLookupsResponse(
    LookupItemResponse[] PharmaceuticalForms,
    LookupItemResponse[] AdministrationRoutes);

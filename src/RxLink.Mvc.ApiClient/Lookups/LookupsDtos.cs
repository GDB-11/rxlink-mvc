namespace RxLink.Mvc.ApiClient.Lookups;

public sealed record LookupItemResponse(int Id, string Name);

public sealed record MedicationLookupsResponse(
    LookupItemResponse[] PharmaceuticalForms,
    LookupItemResponse[] AdministrationRoutes);

public sealed record GuidLookupItemResponse(Guid Code, string Name);

public sealed record UserLookupsResponse(
    GuidLookupItemResponse[] Sexes,
    GuidLookupItemResponse[] DocumentTypes,
    GuidLookupItemResponse[] Roles,
    GuidLookupItemResponse[] Specialties);

public sealed record PatientLookupsResponse(GuidLookupItemResponse[] AllergySeverities);

public sealed record MedicationLookupItem(Guid Code, string Name, string DefaultDose, Guid DefaultAdministrationRouteCode);

public sealed record PrescriptionLookupsResponse(
    GuidLookupItemResponse[] PrescriptionStatuses,
    MedicationLookupItem[] Medications,
    GuidLookupItemResponse[] AdministrationRoutes,
    GuidLookupItemResponse[] Frequencies);

public sealed record InsuranceLookupItemResponse(Guid Code, string Name, decimal CoveragePercentage);

public sealed record SpecialtyPricingLookupItemResponse(Guid Code, decimal PriceInPerson, decimal PriceVirtual);

public sealed record AppointmentLookupsResponse(
    GuidLookupItemResponse[] ConsultationTypes,
    InsuranceLookupItemResponse[] Insurances,
    SpecialtyPricingLookupItemResponse[] Specialties);

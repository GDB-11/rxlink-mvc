namespace RxLink.Mvc.ApiClient.Medications;

public sealed record MedicationResponse(
    string MedicationCode,
    int PharmaceuticalFormId,
    string PharmaceuticalFormName,
    int AdministrationRouteId,
    string AdministrationRouteName,
    string GenericName,
    string? CommercialName,
    string Concentration,
    bool IsActive);

public sealed record MedicationPageResponse(
    MedicationResponse[] Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record MedicationRequestBody(
    int PharmaceuticalFormId,
    int AdministrationRouteId,
    string GenericName,
    string? CommercialName,
    string Concentration);

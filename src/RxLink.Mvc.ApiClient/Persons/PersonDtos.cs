namespace RxLink.Mvc.ApiClient.Persons;

/// <summary>Mismo shape que PersonResponse en rxlink-sv (personApi.ts).</summary>
public sealed record PersonResponse(
    Guid PersonCode,
    string Names,
    string Surnames,
    DateOnly BirthDate,
    Guid SexCode,
    string SexName,
    string Phone,
    string? AlternativePhone,
    string Email,
    string? Address,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    Guid? DocumentTypeCode,
    string? DocumentTypeName,
    string? DocumentNumber);

public sealed record PersonPageResponse(PersonResponse[] Items, int TotalCount, int Page, int PageSize, int TotalPages);

public sealed record PersonRequestBody(
    string Names,
    string Surnames,
    DateOnly BirthDate,
    Guid SexCode,
    string Phone,
    string? AlternativePhone,
    string Email,
    string? Address,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    Guid DocumentTypeCode,
    string DocumentNumber);

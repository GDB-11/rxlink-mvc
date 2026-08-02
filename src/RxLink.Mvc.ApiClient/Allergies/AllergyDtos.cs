namespace RxLink.Mvc.ApiClient.Allergies;

public sealed record AllergyResponse(string AllergyCode, string Name, string? Description, bool IsActive);

public sealed record AllergyPageResponse(
    AllergyResponse[] Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record AllergyRequestBody(string Name, string? Description);

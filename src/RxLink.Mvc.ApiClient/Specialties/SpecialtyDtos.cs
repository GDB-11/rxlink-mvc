namespace RxLink.Mvc.ApiClient.Specialties;

public sealed record SpecialtyResponse(string SpecialtyCode, string Name, bool IsActive);

public sealed record SpecialtyPageResponse(
    SpecialtyResponse[] Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record SpecialtyRequestBody(string Name);

namespace RxLink.Mvc.ApiClient.Insurances;

public sealed record InsuranceResponse(Guid InsuranceCode, string Name, decimal CoveragePercentage, bool IsActive);

public sealed record InsurancePageResponse(
    InsuranceResponse[] Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record InsuranceRequestBody(string Name, decimal CoveragePercentage);

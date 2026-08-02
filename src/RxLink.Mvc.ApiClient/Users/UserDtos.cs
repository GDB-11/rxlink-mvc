namespace RxLink.Mvc.ApiClient.Users;

/// <summary>Solo se modelan los campos que consume el directorio de doctores y el encabezado de disponibilidad.</summary>
public sealed record UserResponse(Guid UserCode, string Names, string Surnames, string? SpecialtyName, string? LicenseNumber, bool IsActive);

public sealed record UserPageResponse(UserResponse[] Items, int TotalCount, int Page, int PageSize, int TotalPages);

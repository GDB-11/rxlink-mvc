namespace RxLink.Mvc.ApiClient.Users;

/// <summary>Perfil completo de un usuario — mismo shape que UserResponse en rxlink-sv (userApi.ts).</summary>
public sealed record UserResponse(
    Guid UserCode,
    Guid PersonCode,
    string Names,
    string Surnames,
    DateOnly BirthDate,
    Guid SexCode,
    string SexName,
    string Phone,
    string? AlternativePhone,
    string PersonEmail,
    string? Address,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    Guid? DocumentTypeCode,
    string? DocumentTypeName,
    string? DocumentNumber,
    DateOnly? DocumentIssueDate,
    DateOnly? DocumentExpirationDate,
    Guid RoleCode,
    string RoleName,
    Guid? SpecialtyCode,
    string? SpecialtyName,
    string Username,
    string Email,
    string? LicenseNumber,
    bool IsActive,
    DateTime CreatedAt);

public sealed record UserPageResponse(UserResponse[] Items, int TotalCount, int Page, int PageSize, int TotalPages);

public sealed record CreateUserRequestBody(
    Guid PersonCode,
    string RoleName,
    Guid? SpecialtyCode,
    string Username,
    string Email,
    string Password,
    string? LicenseNumber);

public sealed record UpdateUserRequestBody(
    string RoleName,
    Guid? SpecialtyCode,
    string Username,
    string Email,
    string? LicenseNumber);

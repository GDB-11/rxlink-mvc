namespace RxLink.Mvc.ApiClient.Profile;

/// <summary>Perfil completo del usuario autenticado (GET /api/profile) — mismo shape que UserResponse en rxlink-sv.</summary>
public sealed record MyProfileResponse(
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

public sealed record ChangePasswordRequestBody(string CurrentPassword, string NewPassword);

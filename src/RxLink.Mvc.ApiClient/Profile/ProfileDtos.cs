namespace RxLink.Mvc.ApiClient.Profile;

/// <summary>Solo se modelan los campos que consume el encabezado de "Mi disponibilidad" para el rol Doctor.</summary>
public sealed record MyProfileResponse(Guid UserCode, string Names, string Surnames, string? SpecialtyName);

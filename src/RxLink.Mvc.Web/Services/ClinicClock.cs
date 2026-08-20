namespace RxLink.Mvc.Web.Services;

/// <summary>
/// Resuelve la fecha de "hoy" en la zona horaria de la clínica (America/Lima), no la del
/// servidor/contenedor. Los contenedores corren en UTC por defecto, así que
/// DateTime.UtcNow directamente como fecha produce el día equivocado durante varias
/// horas alrededor de la medianoche en Lima (UTC-5).
/// </summary>
public static class ClinicClock
{
    private static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Lima");

    public static DateOnly Today() =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZone));
}

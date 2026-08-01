using System.Globalization;

namespace RxLink.Mvc.Web.Services;

public static class DashboardGreetingFormatter
{
    private static readonly CultureInfo SpanishCulture = CultureInfo.GetCultureInfo("es-PE");

    public static string Salutation(DateTimeOffset now) => now.Hour switch
    {
        >= 5 and < 12 => "Buenos días",
        >= 12 and < 19 => "Buenas tardes",
        _ => "Buenas noches"
    };

    public static string FormattedDate(DateTimeOffset now)
    {
        string formatted = now.ToString("dddd, d 'de' MMMM", SpanishCulture);
        return char.ToUpperInvariant(formatted[0]) + formatted[1..];
    }
}

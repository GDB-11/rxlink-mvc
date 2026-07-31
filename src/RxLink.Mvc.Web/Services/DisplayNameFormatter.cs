namespace RxLink.Mvc.Web.Services;

public static class DisplayNameFormatter
{
    public static string Initials(string fullName) =>
        string.Concat(fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(n => char.ToUpperInvariant(n[0])));
}

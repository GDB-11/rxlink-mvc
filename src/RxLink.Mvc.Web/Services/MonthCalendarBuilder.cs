using RxLink.Mvc.ApiClient.Availability;
using RxLink.Mvc.Web.ViewModels.Doctors;

namespace RxLink.Mvc.Web.Services;

public static class MonthCalendarBuilder
{
    /// <summary>Cuadrícula mensual (lunes primero), rellenada con días del mes anterior/siguiente para completar semanas.</summary>
    public static IReadOnlyList<AvailabilityCalendarDayViewModel> BuildDays(
        DateOnly firstOfMonth,
        IReadOnlyDictionary<DateOnly, List<AvailabilityResponse>> slotsByDate)
    {
        var lastOfMonth = firstOfMonth.AddMonths(1).AddDays(-1);

        var start = firstOfMonth;
        while (start.DayOfWeek != DayOfWeek.Monday) start = start.AddDays(-1);

        var end = lastOfMonth;
        while (end.DayOfWeek != DayOfWeek.Sunday) end = end.AddDays(1);

        var days = new List<AvailabilityCalendarDayViewModel>();
        for (var date = start; date <= end; date = date.AddDays(1))
        {
            bool isCurrentMonth = date.Month == firstOfMonth.Month && date.Year == firstOfMonth.Year;
            IReadOnlyList<AvailabilityResponse> slots = isCurrentMonth && slotsByDate.TryGetValue(date, out var list)
                ? list
                : [];
            days.Add(new AvailabilityCalendarDayViewModel(date, isCurrentMonth, slots));
        }

        return days;
    }
}

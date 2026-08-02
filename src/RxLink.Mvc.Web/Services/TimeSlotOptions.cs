namespace RxLink.Mvc.Web.Services;

public static class TimeSlotOptions
{
    /// <summary>Franjas de 30 minutos entre startHour y endHourInclusive, ambos en punto (formato "HH:mm").</summary>
    public static IReadOnlyList<string> HalfHourSlots(int startHour, int endHourInclusive)
    {
        var options = new List<string>();
        for (var time = new TimeOnly(startHour, 0); time <= new TimeOnly(endHourInclusive, 0); time = time.AddMinutes(30))
            options.Add(time.ToString("HH:mm"));
        return options;
    }
}

namespace Quaply.Ui.Utilities;

/// <summary>
/// Formats the span between two dates as a short "2y 3m" label.
/// </summary>
public static class DateSpanFormatter
{
    /// <summary>
    /// Counts whole calendar months from <paramref name="start"/> to
    /// <paramref name="end"/>, counting both boundary months.
    /// When <paramref name="end"/> is null, <paramref name="today"/> is used.
    /// </summary>
    public static int CountMonths(DateOnly start, DateOnly? end, DateOnly today)
    {
        DateOnly to = end ?? today;
        int months = (to.Year - start.Year) * 12 + (to.Month - start.Month) + 1;
        return Math.Max(months, 0);
    }

    public static string Format(DateOnly start, DateOnly? end, DateOnly today)
    {
        int total = CountMonths(start, end, today);
        int years = total / 12;
        int months = total % 12;

        return (years, months) switch
        {
            (0, _) => $"{months}m",
            (_, 0) => $"{years}y",
            _ => $"{years}y {months}m",
        };
    }
}

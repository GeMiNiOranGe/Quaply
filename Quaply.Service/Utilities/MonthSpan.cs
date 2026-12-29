namespace Quaply.Service.Utilities;

/// <summary>
/// Calendar-month arithmetic shared by the service and the UI so that every
/// duration uses the same convention: both boundary months are counted.
/// </summary>
public static class MonthSpan
{
    /// <summary>
    /// Converts a date to a sortable month number (year * 12 + month - 1).
    /// </summary>
    public static int ToMonthIndex(DateOnly date)
    {
        return (date.Year * 12) + date.Month - 1;
    }

    /// <summary>
    /// Counts calendar months from <paramref name="start"/> to
    /// <paramref name="end"/>, counting both boundary months.
    /// When <paramref name="end"/> is null, <paramref name="today"/> is used.
    /// </summary>
    public static int CountMonths(DateOnly start, DateOnly? end, DateOnly today)
    {
        DateOnly to = end ?? today;
        int months = ToMonthIndex(to) - ToMonthIndex(start) + 1;
        return Math.Max(months, 0);
    }
}

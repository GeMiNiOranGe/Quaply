using Quaply.Service.Utilities;

namespace Quaply.Ui.Utilities;

/// <summary>
/// Formats the span between two dates as a short "2y 3m" label.
/// </summary>
public static class DateSpanFormatter
{
    public static string Format(DateOnly start, DateOnly? end, DateOnly today)
    {
        int total = MonthSpan.CountMonths(start, end, today);
        int years = total / 12;
        int months = total % 12;

        return (years, months) switch
        {
            (0, _) => $"{months}m",
            (_, 0) => $"{years}y",
            _ => $"{years}y {months}m",
        };
    }

    /// <summary>
    /// Formats a month count as "X years Y months", omitting zero parts.
    /// </summary>
    public static string FormatMonths(int totalMonths)
    {
        if (totalMonths <= 0)
        {
            return "0 months";
        }

        int years = totalMonths / 12;
        int months = totalMonths % 12;

        return (years, months) switch
        {
            (0, _) => $"{months} months",
            (_, 0) => $"{years} years",
            _ => $"{years} years {months} months",
        };
    }
}

using System.ComponentModel;
using System.Globalization;

namespace Quaply.Ui.Foundations;

/// <summary>
/// Lets XAML write <c>Breakpoints="0;500;700"</c> directly as an attribute.
/// </summary>
public sealed class BreakpointSetConverter : TypeConverter
{
    public override bool CanConvertFrom(
        ITypeDescriptorContext? context,
        Type sourceType
    )
    {
        return sourceType == typeof(string)
            || base.CanConvertFrom(context, sourceType);
    }

    public override object? ConvertFrom(
        ITypeDescriptorContext? context,
        CultureInfo? culture,
        object value
    )
    {
        return value is string text
            ? BreakpointSet.Parse(text)
            : base.ConvertFrom(context, culture, value);
    }
}

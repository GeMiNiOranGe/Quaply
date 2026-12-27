using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using Quaply.Ui.Utilities;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Converters;

/// <summary>
/// Converts an icon prototype into a new, independent copy of it.
/// </summary>
public sealed class IconCloneConverter : MarkupExtension, IValueConverter
{
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return this;
    }

    /// <inheritdoc />
    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture
    )
    {
        return IconCloner.Clone(value as IconElement);
    }

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture
    )
    {
        throw new NotSupportedException();
    }
}

using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace Quaply.Ui.Converters;

/// <summary>
/// Converts any value to <see langword="true"/> when it is not
/// <see langword="null"/>.
/// </summary>
/// <remarks>
/// <para>
/// Lets a <c>DataTrigger</c> apply a setter only when an optional override
/// is present. This converter is one-way only.
/// </para>
/// </remarks>
public sealed class IsNotNullConverter : MarkupExtension, IValueConverter
{
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return this;
    }

    public object Convert(
        object? value,
        Type targetType,
        object parameter,
        CultureInfo culture
    )
    {
        return value is not null;
    }

    public object ConvertBack(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture
    )
    {
        throw new NotSupportedException(
            $"{nameof(IsNotNullConverter)} does not support two-way binding."
        );
    }
}

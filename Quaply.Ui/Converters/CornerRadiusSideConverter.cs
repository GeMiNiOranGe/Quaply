using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace Quaply.Ui.Converters;

public sealed class CornerRadiusSideConverter : MarkupExtension, IValueConverter
{
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return this;
    }

    public object Convert(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture
    )
    {
        if (value is not CornerRadius r)
        {
            return DependencyProperty.UnsetValue;
        }

        return (parameter as string) switch
        {
            "Top" => new CornerRadius(r.TopLeft, r.TopRight, 0, 0),
            "Bottom" => new CornerRadius(0, 0, r.BottomRight, r.BottomLeft),
            _ => r,
        };
    }

    public object ConvertBack(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture
    )
    {
        throw new NotSupportedException();
    }
}

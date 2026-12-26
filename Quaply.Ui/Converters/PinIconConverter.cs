using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Converters;

/// <summary>
/// Converts a pinned state to a pin icon: <see cref="SymbolRegular.PinOff24"/>
/// when pinned (the action is to unpin), otherwise
/// <see cref="SymbolRegular.Pin24"/>.
/// </summary>
public class PinIconConverter : MarkupExtension, IValueConverter
{
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return this;
    }

    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture
    )
    {
        return value is true ? SymbolRegular.PinOff24 : SymbolRegular.Pin24;
    }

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

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a start date, a separator and
/// either an end date or an open-end label.
/// </summary>
///
/// <remarks>
/// <para>The control only formats and arranges the values it is given. The
/// separator, the date format and the open-end text are all empty by default
/// and must be supplied by the consumer.</para>
/// <para>When <see cref="EndDate"/> is <see langword="null"/>, the end date is
/// hidden and <see cref="OpenEndText"/> is shown in a badge instead. The badge
/// stays hidden while <see cref="OpenEndText"/> is empty.</para>
/// <para>The visual structure lives in the default
/// <see cref="ControlTemplate"/> (Themes/Generic.xaml) and can be replaced by
/// the consumer.</para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:DateRangeDisplay
///   StartDate="{Binding RangeStart}"
///   EndDate="{Binding RangeEnd}"
///   DateFormat="MMM yyyy"
///   Separator="-"
///   OpenEndText="Present"
/// /&gt;
/// </code>
/// </remarks>
[DependencyProperty<IconElement>(
    "Icon",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Icon"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the icon displayed. The default is <see langword="null"/>,
        in which case the icon area is collapsed.
        </summary>
        """
)]
[DependencyProperty<DateOnly?>(
    "StartDate",
    OnChanged = nameof(OnDisplayValueChanged),
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="StartDate"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the first date of the range. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<DateOnly?>(
    "EndDate",
    OnChanged = nameof(OnDisplayValueChanged),
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="EndDate"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the last date of the range. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "DateFormat",
    OnChanged = nameof(OnDisplayValueChanged),
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="DateFormat"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the format string used to display both dates. The default
        is <see langword="null"/>, which uses the short date format of the
        current culture.
        </summary>
        """
)]
[DependencyProperty<string>(
    "Separator",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Separator"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the text displayed between the two values. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "OpenEndText",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="OpenEndText"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the text of the badge displayed when
        <see cref="EndDate"/> is <see langword="null"/>. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "StartText",
    DefaultValue = "",
    IsReadOnly = true,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="StartText"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets the formatted <see cref="StartDate"/>. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "EndText",
    DefaultValue = "",
    IsReadOnly = true,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="EndText"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets the formatted <see cref="EndDate"/>. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<bool>(
    "IsOpenEnded",
    DefaultValue = true,
    IsReadOnly = true,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="IsOpenEnded"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets whether <see cref="EndDate"/> is <see langword="null"/>. The
        default is <see langword="true"/>.
        </summary>
        """
)]
public partial class DateRangeDisplay : Control
{
    static DateRangeDisplay()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(DateRangeDisplay),
            new FrameworkPropertyMetadata(typeof(DateRangeDisplay))
        );
    }

    private void OnDisplayValueChanged()
    {
        DateRangeDisplay control = this;
        string? format = control.DateFormat;

        control.SetValue(
            StartTextPropertyKey,
            Format(control.StartDate, format)
        );
        control.SetValue(EndTextPropertyKey, Format(control.EndDate, format));
        control.SetValue(IsOpenEndedPropertyKey, control.EndDate is null);
    }

    private static string Format(DateOnly? value, string? format)
    {
        return value?.ToString(format, CultureInfo.CurrentCulture)
            ?? string.Empty;
    }
}

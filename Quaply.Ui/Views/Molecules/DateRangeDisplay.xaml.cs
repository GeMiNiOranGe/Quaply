using System.Globalization;
using System.Windows;
using System.Windows.Controls;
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
public class DateRangeDisplay : Control
{
    static DateRangeDisplay()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(DateRangeDisplay),
            new FrameworkPropertyMetadata(typeof(DateRangeDisplay))
        );
    }

    /// <summary>
    /// Identifies the <see cref="Icon"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(
            nameof(Icon),
            typeof(IconElement),
            typeof(DateRangeDisplay),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="StartDate"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty StartDateProperty =
        DependencyProperty.Register(
            nameof(StartDate),
            typeof(DateOnly?),
            typeof(DateRangeDisplay),
            new PropertyMetadata(null, OnDisplayValueChanged)
        );

    /// <summary>
    /// Identifies the <see cref="EndDate"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty EndDateProperty =
        DependencyProperty.Register(
            nameof(EndDate),
            typeof(DateOnly?),
            typeof(DateRangeDisplay),
            new PropertyMetadata(null, OnDisplayValueChanged)
        );

    /// <summary>
    /// Identifies the <see cref="DateFormat"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty DateFormatProperty =
        DependencyProperty.Register(
            nameof(DateFormat),
            typeof(string),
            typeof(DateRangeDisplay),
            new PropertyMetadata(null, OnDisplayValueChanged)
        );

    /// <summary>
    /// Identifies the <see cref="Separator"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SeparatorProperty =
        DependencyProperty.Register(
            nameof(Separator),
            typeof(string),
            typeof(DateRangeDisplay),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="OpenEndText"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty OpenEndTextProperty =
        DependencyProperty.Register(
            nameof(OpenEndText),
            typeof(string),
            typeof(DateRangeDisplay),
            new PropertyMetadata(string.Empty)
        );

    private static readonly DependencyPropertyKey StartTextPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(StartText),
            typeof(string),
            typeof(DateRangeDisplay),
            new PropertyMetadata(string.Empty)
        );

    private static readonly DependencyPropertyKey EndTextPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(EndText),
            typeof(string),
            typeof(DateRangeDisplay),
            new PropertyMetadata(string.Empty)
        );

    private static readonly DependencyPropertyKey IsOpenEndedPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(IsOpenEnded),
            typeof(bool),
            typeof(DateRangeDisplay),
            new PropertyMetadata(true)
        );

    /// <summary>
    /// Identifies the <see cref="StartText"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty StartTextProperty =
        StartTextPropertyKey.DependencyProperty;

    /// <summary>
    /// Identifies the <see cref="EndText"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty EndTextProperty =
        EndTextPropertyKey.DependencyProperty;

    /// <summary>
    /// Identifies the <see cref="IsOpenEnded"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsOpenEndedProperty =
        IsOpenEndedPropertyKey.DependencyProperty;

    /// <summary>
    /// Gets or sets the icon displayed. The default is <see langword="null"/>,
    /// in which case the icon area is collapsed.
    /// </summary>
    /// <remarks>
    /// Usage in XAML: <c>Icon="{ui:SymbolIcon Briefcase24}"</c>. The control
    /// applies its own size and foreground; set them on the icon only to override.
    /// </remarks>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Gets or sets the first date of the range. The default is
    /// <see langword="null"/>.
    /// </summary>
    public DateOnly? StartDate
    {
        get => (DateOnly?)GetValue(StartDateProperty);
        set => SetValue(StartDateProperty, value);
    }

    /// <summary>
    /// Gets or sets the last date of the range. The default is
    /// <see langword="null"/>.
    /// </summary>
    public DateOnly? EndDate
    {
        get => (DateOnly?)GetValue(EndDateProperty);
        set => SetValue(EndDateProperty, value);
    }

    /// <summary>
    /// Gets or sets the format string used to display both dates. The default
    /// is <see langword="null"/>, which uses the short date format of the
    /// current culture
    /// </summary>
    public string? DateFormat
    {
        get => (string?)GetValue(DateFormatProperty);
        set => SetValue(DateFormatProperty, value);
    }

    /// <summary>
    /// Gets or sets the text displayed between the two values. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string Separator
    {
        get => (string)GetValue(SeparatorProperty);
        set => SetValue(SeparatorProperty, value);
    }

    /// <summary>
    /// Gets or sets the text of the badge displayed when
    /// <see cref="EndDate"/> is <see langword="null"/>. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string OpenEndText
    {
        get => (string)GetValue(OpenEndTextProperty);
        set => SetValue(OpenEndTextProperty, value);
    }

    /// <summary>
    /// Gets the formatted <see cref="StartDate"/>. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string StartText => (string)GetValue(StartTextProperty);

    /// <summary>
    /// Gets the formatted <see cref="EndDate"/>. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string EndText => (string)GetValue(EndTextProperty);

    /// <summary>
    /// Gets whether <see cref="EndDate"/> is <see langword="null"/>. The
    /// default is <see langword="true"/>.
    /// </summary>
    public bool IsOpenEnded => (bool)GetValue(IsOpenEndedProperty);

    private static void OnDisplayValueChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        var control = (DateRangeDisplay)d;
        var format = control.DateFormat;

        control.SetValue(
            StartTextPropertyKey,
            Format(control.StartDate, format)
        );
        control.SetValue(EndTextPropertyKey, Format(control.EndDate, format));
        control.SetValue(IsOpenEndedPropertyKey, control.EndDate is null);
    }

    private static string Format(DateOnly? value, string? format) =>
        value?.ToString(format, CultureInfo.CurrentCulture) ?? string.Empty;
}

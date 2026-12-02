using System.Windows;
using System.Windows.Controls;
using Quaply.Ui.Utilities;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A presentational atom that displays the elapsed time between a start date
/// and an optional end date.
/// </summary>
///
/// <remarks>
/// <para>The displayed text stays empty while <see cref="StartDate"/> is
/// <see langword="null"/>. When <see cref="EndDate"/> is
/// <see langword="null"/>, the span is measured up to today.</para>
/// <para>The text is computed when <see cref="StartDate"/> or
/// <see cref="EndDate"/> changes, so it is not refreshed as time passes.</para>
/// <para>The visual structure lives in the default
/// <see cref="ControlTemplate"/> (Themes/Generic.xaml) and can be replaced by
/// the consumer.</para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;atoms:DateSpanLabel
///   StartDate="{Binding RangeStart}"
///   EndDate="{Binding RangeEnd}"
/// /&gt;
/// </code>
/// </remarks>
public class DateSpanLabel : Control
{
    static DateSpanLabel()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(DateSpanLabel),
            new FrameworkPropertyMetadata(typeof(DateSpanLabel))
        );
    }

    /// <summary>
    /// Identifies the <see cref="StartDate"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty StartDateProperty =
        DependencyProperty.Register(
            nameof(StartDate),
            typeof(DateOnly?),
            typeof(DateSpanLabel),
            new PropertyMetadata(null, OnDisplayValueChanged)
        );

    /// <summary>
    /// Identifies the <see cref="EndDate"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty EndDateProperty =
        DependencyProperty.Register(
            nameof(EndDate),
            typeof(DateOnly?),
            typeof(DateSpanLabel),
            new PropertyMetadata(null, OnDisplayValueChanged)
        );

    private static readonly DependencyPropertyKey SpanTextPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(SpanText),
            typeof(string),
            typeof(DateSpanLabel),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="SpanText"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SpanTextProperty =
        SpanTextPropertyKey.DependencyProperty;

    /// <summary>
    /// Gets or sets the first date of the span. The default is
    /// <see langword="null"/>.
    /// </summary>
    public DateOnly? StartDate
    {
        get => (DateOnly?)GetValue(StartDateProperty);
        set => SetValue(StartDateProperty, value);
    }

    /// <summary>
    /// Gets or sets the last date of the span. The default is
    /// <see langword="null"/>, which measures the span up to today.
    /// </summary>
    public DateOnly? EndDate
    {
        get => (DateOnly?)GetValue(EndDateProperty);
        set => SetValue(EndDateProperty, value);
    }

    /// <summary>
    /// Gets the formatted elapsed time between <see cref="StartDate"/> and
    /// <see cref="EndDate"/>. The default is <see cref="string.Empty"/>.
    /// </summary>
    public string SpanText => (string)GetValue(SpanTextProperty);

    private static void OnDisplayValueChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        DateSpanLabel control = (DateSpanLabel)d;

        string text = control.StartDate is { } start
            ? DateSpanFormatter.Format(
                start,
                control.EndDate,
                DateOnly.FromDateTime(DateTime.Today)
            )
            : string.Empty;

        control.SetValue(SpanTextPropertyKey, text);
    }
}

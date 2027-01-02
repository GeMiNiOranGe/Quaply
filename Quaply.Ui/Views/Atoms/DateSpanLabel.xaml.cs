using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;
using Quaply.Ui.Utilities;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A label that displays the elapsed time between a start date and an optional
/// end date.
/// </summary>
///
/// <remarks>
/// <para>
/// The displayed text is computed when <see cref="StartDate"/> or
/// <see cref="EndDate"/> changes, so it is not refreshed as time passes.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;atoms:DateSpanLabel
///   StartDate="{Binding RangeStart}"
///   EndDate="{Binding RangeEnd}"
/// /&gt;
/// </code>
/// </remarks>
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
        Gets or sets the first date of the span. The default is
        <see langword="null"/>, which leaves <see cref="SpanText"/> empty.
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
        Gets or sets the last date of the span. The default is
        <see langword="null"/>, which measures the span up to today.
        </summary>
        """
)]
[DependencyProperty<string>(
    "SpanText",
    DefaultValue = "",
    IsReadOnly = true,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="SpanText"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets the formatted elapsed time between <see cref="StartDate"/> and
        <see cref="EndDate"/>. The default is <see cref="string.Empty"/>, which
        is also the value while <see cref="StartDate"/> is <see langword="null"/>.
        </summary>
        """
)]
public partial class DateSpanLabel : Control
{
    static DateSpanLabel()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(DateSpanLabel),
            new FrameworkPropertyMetadata(typeof(DateSpanLabel))
        );
    }

    private void OnDisplayValueChanged()
    {
        DateSpanLabel control = this;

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

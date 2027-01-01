using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DependencyPropertyGenerator;
using Quaply.Ui.Foundations;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a label, a value and an optional
/// caption, with an optional icon badge.
/// </summary>
///
/// <remarks>
/// <para>
/// The control does not decide when its layout changes: it compares
/// <see cref="ReferenceLength"/> against <see cref="Breakpoints"/>. Both are
/// inherited, so a container such as <c>MetricGrid</c> can publish them once
/// to every card it hosts (it publishes a height), and a value set on a card
/// overrides the inherited one. They are attached properties so inheritance
/// crosses intermediate panels, presenters, and borders. While
/// <see cref="ReferenceLength"/> is
/// <see cref="double.NaN"/>, the control measures its own width, and while
/// <see cref="Breakpoints"/> is <see langword="null"/>, it uses
/// <see cref="BreakpointSet.Default"/>.
/// </para>
/// <para>
/// The icon badge is hidden while <see cref="Icon"/> is
/// <see langword="null"/>, and the caption is hidden while
/// <see cref="Caption"/> is empty. The caption is shown in every size class;
/// in the compact layout it is limited to one line and trimmed. When
/// <see cref="IconForeground"/> or <see cref="ValueForeground"/> is
/// <see langword="null"/>, the brush falls back to the one chosen by
/// <see cref="Tone"/> or by the theme.
/// </para>
/// <para>
/// The visual structure lives in the default
/// <see cref="ControlTemplate"/> (Themes/Generic.xaml) and can be replaced by
/// the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:MetricCard
///   Caption="{Binding CaptionText}"
///   Icon="{ui:SymbolIcon Star24}"
///   Label="{Binding LabelText}"
///   Tone="Success"
///   Value="{Binding ValueNumber}"
/// /&gt;
/// </code>
/// </remarks>
// Content properties.
[DependencyProperty<string>(
    "Label",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Label"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the text that names what is displayed. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "Value",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Value"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the main value. The default is <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "Caption",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Caption"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the secondary text below the value. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
// Other properties.
[DependencyProperty<IconElement>(
    "Icon",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Icon"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the icon shown in the badge. The default is
        <see langword="null"/>, which hides the badge.
        </summary>
        """
)]
[DependencyProperty<Brush>(
    "IconForeground",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="IconForeground"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the brush that overrides the badge colors chosen by
        <see cref="Tone"/>. The default is <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<MetricTone>(
    "Tone",
    DefaultValue = MetricTone.Neutral,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Tone"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the tone that selects the badge colors. The default is
        <see cref="MetricTone.Neutral"/>.
        </summary>
        """
)]
[DependencyProperty<Brush>(
    "ValueForeground",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="ValueForeground"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the brush of the value text. The default is
        <see langword="null"/>, which uses the theme's primary text brush.
        </summary>
        """
)]
[AttachedDependencyProperty<double, DependencyObject>(
    "ReferenceLength",
    DefaultValue = double.NaN,
    Inherits = true,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="ReferenceLength"/> dependency property.
        </summary>
        """
)]
[AttachedDependencyProperty<BreakpointSet, DependencyObject>(
    "Breakpoints",
    DefaultValueExpression = "global::Quaply.Ui.Foundations.BreakpointSet.Default",
    Inherits = true,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Breakpoints"/> dependency property.
        </summary>
        """
)]
public sealed partial class MetricCard : Control
{
    static MetricCard()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(MetricCard),
            new FrameworkPropertyMetadata(typeof(MetricCard))
        );
    }

    /// <summary>
    /// Gets or sets the length compared against <see cref="Breakpoints"/> to
    /// choose the layout. The value is inherited by descendants. The default is
    /// <see cref="double.NaN"/>, which measures the control's own width.
    /// </summary>
    public double ReferenceLength
    {
        get => (double)GetValue(ReferenceLengthProperty);
        set => SetValue(ReferenceLengthProperty, value);
    }

    /// <summary>
    /// Gets or sets the thresholds that separate the size classes, compared
    /// against <see cref="ReferenceLength"/>. The value is inherited by
    /// descendants. The default is
    /// <see cref="BreakpointSet.Default"/>.
    /// </summary>
    public BreakpointSet? Breakpoints
    {
        get => (BreakpointSet?)GetValue(BreakpointsProperty);
        set => SetValue(BreakpointsProperty, value);
    }
}

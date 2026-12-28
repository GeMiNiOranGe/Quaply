using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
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
/// overrides the inherited one. While <see cref="ReferenceLength"/> is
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
public sealed class MetricCard : Control
{
    static MetricCard()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(MetricCard),
            new FrameworkPropertyMetadata(typeof(MetricCard))
        );
    }

    /// <summary>
    /// Identifies the <see cref="Label"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(
            nameof(Label),
            typeof(string),
            typeof(MetricCard),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="Value"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(
            nameof(Value),
            typeof(object),
            typeof(MetricCard),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="Caption"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CaptionProperty =
        DependencyProperty.Register(
            nameof(Caption),
            typeof(string),
            typeof(MetricCard),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="Icon"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(
            nameof(Icon),
            typeof(IconElement),
            typeof(MetricCard),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="Tone"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ToneProperty =
        DependencyProperty.Register(
            nameof(Tone),
            typeof(MetricTone),
            typeof(MetricCard),
            new PropertyMetadata(MetricTone.Neutral)
        );

    /// <summary>
    /// Identifies the <see cref="IconForeground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IconForegroundProperty =
        DependencyProperty.Register(
            nameof(IconForeground),
            typeof(Brush),
            typeof(MetricCard),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="ValueForeground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ValueForegroundProperty =
        DependencyProperty.Register(
            nameof(ValueForeground),
            typeof(Brush),
            typeof(MetricCard),
            new PropertyMetadata(null)
        );

    // Registered as attached on purpose: WPF only guarantees property value
    // inheritance across every element in between (panels, presenters,
    // borders) for attached properties, as with TextElement.FontSize. A plain
    // Register with Inherits silently stops short of the card.
    /// <summary>
    /// Identifies the <see cref="ReferenceLength"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ReferenceLengthProperty =
        DependencyProperty.RegisterAttached(
            nameof(ReferenceLength),
            typeof(double),
            typeof(MetricCard),
            new FrameworkPropertyMetadata(
                double.NaN,
                FrameworkPropertyMetadataOptions.Inherits
            )
        );

    /// <summary>
    /// Identifies the <see cref="Breakpoints"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BreakpointsProperty =
        DependencyProperty.RegisterAttached(
            nameof(Breakpoints),
            typeof(BreakpointSet),
            typeof(MetricCard),
            new FrameworkPropertyMetadata(
                BreakpointSet.Default,
                FrameworkPropertyMetadataOptions.Inherits
            )
        );

    /// <summary>
    /// Gets or sets the text that names what is displayed. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the main value. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Gets or sets the secondary text below the value. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string? Caption
    {
        get => (string?)GetValue(CaptionProperty);
        set => SetValue(CaptionProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon shown in the badge. The default is
    /// <see langword="null"/>, which hides the badge.
    /// </summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Gets or sets the tone that selects the badge colors. The default is
    /// <see cref="MetricTone.Neutral"/>.
    /// </summary>
    public MetricTone Tone
    {
        get => (MetricTone)GetValue(ToneProperty);
        set => SetValue(ToneProperty, value);
    }

    /// <summary>
    /// Gets or sets the brush that overrides the badge colors chosen by
    /// <see cref="Tone"/>. The default is <see langword="null"/>.
    /// </summary>
    public Brush? IconForeground
    {
        get => (Brush?)GetValue(IconForegroundProperty);
        set => SetValue(IconForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the brush of the value text. The default is
    /// <see langword="null"/>, which uses the theme's primary text brush.
    /// </summary>
    public Brush? ValueForeground
    {
        get => (Brush?)GetValue(ValueForegroundProperty);
        set => SetValue(ValueForegroundProperty, value);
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
    /// descendants. The default is <see langword="null"/>, which resolves to
    /// <see cref="BreakpointSet.Default"/>.
    /// </summary>
    public BreakpointSet? Breakpoints
    {
        get => (BreakpointSet?)GetValue(BreakpointsProperty);
        set => SetValue(BreakpointsProperty, value);
    }
}

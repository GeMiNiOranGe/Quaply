using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.AttachedProperties;

/// <summary>
/// Adds a gap between the children of a panel.
/// </summary>
///
/// <remarks>
/// <para>
/// The gap is added as trailing margin to every child except the last: on the
/// right for a horizontal <see cref="StackPanel"/>, and at the bottom for any
/// other <see cref="Panel"/>. It is applied when the panel is loaded and when a
/// gap value changes, so children added later are not adjusted until then.
/// </para>
/// <para>
/// The original margin of each child is captured the first time the gap is
/// applied; a margin set on a child afterwards is overwritten by the next
/// application.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;StackPanel behaviors:Gap.Vertical="8"&gt;
///   &lt;TextBlock Text="First" /&gt;
///   &lt;TextBlock Text="Second" /&gt;
/// &lt;/StackPanel&gt;
/// </code>
/// </remarks>
[AttachedDependencyProperty<double, DependencyObject>(
    "Vertical",
    OnChanged = nameof(OnGapChanged),
    XmlDocumentation = """
        <summary>
        Identifies the Vertical attached dependency property.
        </summary>
        """,
    GetterXmlDocumentation = """
        <summary>
        Gets the vertical gap inserted after each child of the panel, except the
        last. The default is <c>0</c>. It applies to every panel except a
        horizontal <see cref="StackPanel"/>.
        </summary>
        """
)]
[AttachedDependencyProperty<double, DependencyObject>(
    "Horizontal",
    OnChanged = nameof(OnGapChanged),
    XmlDocumentation = """
        <summary>
        Identifies the Horizontal attached dependency property.
        </summary>
        """,
    GetterXmlDocumentation = """
        <summary>
        Gets the horizontal gap inserted after each child of the panel, except
        the last. The default is <c>0</c>. It applies only to a horizontal
        <see cref="StackPanel"/>.
        </summary>
        """
)]
[AttachedDependencyProperty<double, DependencyObject>(
    "Uniform",
    XmlDocumentation = """
        <summary>
        Identifies the Uniform attached dependency property.
        </summary>
        """,
    GetterXmlDocumentation = """
        <summary>
        Gets the gap applied in both directions. The default is <c>0</c>.
        Setting it sets <see cref="VerticalProperty"/> and
        <see cref="HorizontalProperty"/> on the same element.
        </summary>
        """
)]
public static partial class Gap
{
    // Store the original margin of each child so that Apply() is always idempotent.
    private static readonly ConditionalWeakTable<
        FrameworkElement,
        BaseMarginState
    > BaseMargins = [];

    static partial void OnUniformChanged(
        DependencyObject dependencyObject,
        double newValue
    )
    {
        // Setting both Vertical and Horizontal here triggers OnGapChanged twice
        // (once per property), so Apply() runs twice. This is intentional and
        // harmless - Apply() is idempotent - not a bug to "optimize" away.
        dependencyObject.SetValue(VerticalProperty, newValue);
        dependencyObject.SetValue(HorizontalProperty, newValue);
    }

    // --- Layout application (internal)---

    private static void OnGapChanged(DependencyObject dependencyObject)
    {
        if (dependencyObject is not Panel panel)
        {
            return;
        }

        // Avoid duplicate registrations if the Vertical/Horizontal changes frequently.
        panel.Loaded -= OnPanelLoaded;
        panel.Loaded += OnPanelLoaded;

        if (panel.IsLoaded)
        {
            Apply(panel);
        }
    }

    private static void OnPanelLoaded(object sender, RoutedEventArgs e)
    {
        Apply((Panel)sender);
    }

    private static Thickness GetOrCaptureBaseMargin(FrameworkElement child)
    {
        return BaseMargins
            .GetValue(
                child,
                static element => new BaseMarginState(element.Margin)
            )
            .Margin;
    }

    private static void Apply(Panel panel)
    {
        double vGap = GetVertical(panel);
        double hGap = GetHorizontal(panel);
        if (vGap == 0 && hGap == 0)
        {
            return;
        }

        bool horizontal =
            panel is StackPanel sp && sp.Orientation == Orientation.Horizontal;
        double gap = horizontal ? hGap : vGap;

        List<FrameworkElement> children =
        [
            .. panel.Children.OfType<FrameworkElement>(),
        ];

        for (int i = 0; i < children.Count; i++)
        {
            FrameworkElement child = children[i];
            Thickness baseMargin = GetOrCaptureBaseMargin(child);
            double trailing = i == children.Count - 1 ? 0 : gap;

            child.Margin = horizontal
                ? new Thickness(
                    baseMargin.Left,
                    baseMargin.Top,
                    baseMargin.Right + trailing,
                    baseMargin.Bottom
                )
                : new Thickness(
                    baseMargin.Left,
                    baseMargin.Top,
                    baseMargin.Right,
                    baseMargin.Bottom + trailing
                );
        }
    }

    private sealed class BaseMarginState(Thickness margin)
    {
        public Thickness Margin { get; } = margin;
    }
}

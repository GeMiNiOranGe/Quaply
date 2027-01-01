using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.AttachedProperties;

[AttachedDependencyProperty<double, DependencyObject>(
    "Vertical",
    OnChanged = nameof(OnGapChanged),
    XmlDocumentation = """
        <summary>
        Identifies the Vertical attached dependency property.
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
        """
)]
[AttachedDependencyProperty<double, DependencyObject>(
    "Uniform",
    XmlDocumentation = """
        <summary>
        Identifies the Uniform attached dependency property.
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

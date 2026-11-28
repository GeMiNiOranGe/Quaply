using System.Windows;

namespace Quaply.Ui.AttachedProperties;

/// <summary>
/// Reports the rendered width of an element through a bindable property.
/// </summary>
///
/// <remarks>
/// <para>
/// <see cref="ActualWidth"/> cannot be the target of a binding, so this
/// helper copies it into <see cref="ObservedWidthProperty"/>. Bind that
/// property with <c>Mode=OneWayToSource</c> to push the width to a source.
/// </para>
/// <para>
/// Observation starts when <see cref="ObserveWidthProperty"/> is set to
/// <see langword="true"/>. Observe an element whose width does not depend
/// on its own content, otherwise the reported width can feed back into
/// layout.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;Grid
///   local:SizeObserver.ObserveWidth="True"
///   local:SizeObserver.ObservedWidth="{Binding AreaWidth, Mode=OneWayToSource}"
/// /&gt;
/// </code>
/// </remarks>
public static class SizeObserver
{
    /// <summary>
    /// Identifies the ObserveWidth attached dependency property.
    /// </summary>
    public static readonly DependencyProperty ObserveWidthProperty =
        DependencyProperty.RegisterAttached(
            "ObserveWidth",
            typeof(bool),
            typeof(SizeObserver),
            new PropertyMetadata(false, OnObserveWidthChanged)
        );

    /// <summary>
    /// Identifies the ObservedWidth attached dependency property.
    /// </summary>
    public static readonly DependencyProperty ObservedWidthProperty =
        DependencyProperty.RegisterAttached(
            "ObservedWidth",
            typeof(double),
            typeof(SizeObserver),
            new PropertyMetadata(double.NaN)
        );

    /// <summary>
    /// Gets whether the width of the element is observed. The default is
    /// <see langword="false"/>.
    /// </summary>
    public static bool GetObserveWidth(DependencyObject d)
    {
        return (bool)d.GetValue(ObserveWidthProperty);
    }

    /// <summary>
    /// Sets whether the width of the element is observed.
    /// </summary>
    public static void SetObserveWidth(DependencyObject d, bool value)
    {
        d.SetValue(ObserveWidthProperty, value);
    }

    /// <summary>
    /// Gets the last observed width. The default is <see cref="double.NaN"/>.
    /// </summary>
    public static double GetObservedWidth(DependencyObject d)
    {
        return (double)d.GetValue(ObservedWidthProperty);
    }

    /// <summary>
    /// Sets the observed width.
    /// </summary>
    public static void SetObservedWidth(DependencyObject d, double value)
    {
        d.SetValue(ObservedWidthProperty, value);
    }

    private static void OnObserveWidthChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        if (d is not FrameworkElement element)
        {
            return;
        }

        element.SizeChanged -= OnSizeChanged;

        if ((bool)e.NewValue)
        {
            element.SizeChanged += OnSizeChanged;
        }
    }

    private static void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (e.WidthChanged)
        {
            // SetCurrentValue keeps the OneWayToSource binding alive.
            ((FrameworkElement)sender).SetCurrentValue(
                ObservedWidthProperty,
                e.NewSize.Width
            );
        }
    }
}

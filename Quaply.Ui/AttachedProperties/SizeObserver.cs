using System.Windows;
using DependencyPropertyGenerator;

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
[AttachedDependencyProperty<bool, DependencyObject>(
    "ObserveWidth",
    XmlDocumentation = """
        <summary>
        Identifies the ObserveWidth attached dependency property.
        </summary>
        """,
    GetterXmlDocumentation = """
        <summary>
        Gets whether the width of the element is observed. The default is
        <see langword="false"/>.
        </summary>
        """,
    SetterXmlDocumentation = """
        <summary>
        Sets whether the width of the element is observed.
        </summary>
        """
)]
[AttachedDependencyProperty<double, DependencyObject>(
    "ObservedWidth",
    DefaultValue = double.NaN,
    XmlDocumentation = """
        <summary>
        Identifies the ObservedWidth attached dependency property.
        </summary>
        """,
    GetterXmlDocumentation = """
        <summary>
        Gets the last observed width. The default is <see cref="double.NaN"/>.
        </summary>
        """,
    SetterXmlDocumentation = """
        <summary>
        Sets the observed width.
        </summary>
        """
)]
public static partial class SizeObserver
{
    static partial void OnObserveWidthChanged(
        DependencyObject dependencyObject,
        bool newValue
    )
    {
        if (dependencyObject is not FrameworkElement element)
        {
            return;
        }

        element.SizeChanged -= OnSizeChanged;

        if (newValue)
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

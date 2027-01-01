using DependencyPropertyGenerator;
using UiButton = Wpf.Ui.Controls.Button;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays one option in a segmented button.
/// </summary>
///
/// <remarks>
/// <para>
/// The item exposes a value for its parent to use when reporting selection;
/// it does not manage selection itself.
/// </para>
/// <para>
/// The item uses the WPF-UI <see cref="Wpf.Ui.Controls.Button"/> style.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:SegmentedButtonItem Content="Sort" Value="sort" /&gt;
/// </code>
/// </remarks>
[DependencyProperty<object>(
    "Value",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Value"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the value represented by this segment. The default is
        <see langword="null"/>.
        </summary>
        """
)]
public sealed partial class SegmentedButtonItem : UiButton
{
    public SegmentedButtonItem()
    {
        // Same style as a plain ui:Button, resolved at runtime
        // (no merge-order dependency).
        SetResourceReference(StyleProperty, typeof(UiButton));
    }
}

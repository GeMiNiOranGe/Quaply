using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A control that displays a horizontal or vertical visual divider.
/// </summary>
///
/// <remarks>
/// <para><b>Example</b></para>
/// <code>
/// &lt;atoms:Divider Orientation="Vertical" /&gt;
/// </code>
/// </remarks>
[DependencyProperty<Orientation>(
    "Orientation",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Orientation"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the orientation of the divider line. The default is
        <see cref="Orientation.Horizontal"/>.
        </summary>
        """
)]
public partial class Divider : Control
{
    static Divider()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(Divider),
            new FrameworkPropertyMetadata(typeof(Divider))
        );
    }
}

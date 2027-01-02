using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A label that displays a date and time relative to now.
/// </summary>
///
/// <remarks>
/// <para>
/// The full date and time is shown in a tooltip.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;atoms:RelativeDateTimeLabel
///   Prefix="Modified"
///   Value="{Binding SortDate}"
/// /&gt;
/// </code>
/// </remarks>
[DependencyProperty<DateTime?>(
    "Value",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Value"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the date and time to display. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "Prefix",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Prefix"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the text shown before the relative time. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
public partial class RelativeDateTimeLabel : Control
{
    static RelativeDateTimeLabel()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(RelativeDateTimeLabel),
            new FrameworkPropertyMetadata(typeof(RelativeDateTimeLabel))
        );
    }
}

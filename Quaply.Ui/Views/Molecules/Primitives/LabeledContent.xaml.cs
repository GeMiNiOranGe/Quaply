using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.Views.Molecules.Primitives;

/// <summary>
/// A presentational molecule that displays a label beside a single piece of
/// content on one row.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only arranges the label and the content. It does not style,
/// trim or interpret the content; the consumer supplies it through
/// <see cref="ContentControl.Content"/>.
/// </para>
/// <para>
/// The content is left-aligned by default, so it keeps its natural width and
/// only fills the remaining width when
/// <see cref="Control.HorizontalContentAlignment"/> is set to
/// <see cref="HorizontalAlignment.Stretch"/>.
/// </para>
/// <para>
/// The label column joins a shared size group only when
/// <see cref="LabelSharedSizeGroup"/> is set. Instances with the same group
/// name inside an element that sets <c>Grid.IsSharedSizeScope="True"</c> use
/// the width of the widest label; otherwise each instance sizes its label
/// column to its own text.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;primitives:LabeledContent Label="Sort by"&gt;
///   &lt;ComboBox ItemsSource="{Binding SortOptions}" /&gt;
/// &lt;/primitives:LabeledContent&gt;
/// </code>
/// </remarks>
[DependencyProperty<bool>(
    "IsOutlined",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="IsOutlined"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets whether an outline is drawn around the whole row. The
        default is <see langword="false"/>.
        </summary>
        """
)]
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
        Gets or sets the text displayed as the label. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "LabelSharedSizeGroup",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="LabelSharedSizeGroup"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the name of the shared size group of the label column. The
        name may contain only letters, digits and underscores, and must not
        start with a digit. The default is <see langword="null"/>, which means
        the label column is not shared.
        </summary>
        """
)]
public partial class LabeledContent : ContentControl
{
    static LabeledContent()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(LabeledContent),
            new FrameworkPropertyMetadata(typeof(LabeledContent))
        );
    }
}

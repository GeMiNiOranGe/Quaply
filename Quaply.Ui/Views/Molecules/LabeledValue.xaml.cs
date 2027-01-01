using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;
using Quaply.Ui.Views.Molecules.Primitives;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a label alongside a single
/// value on one row.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only presents the text it is given. It does not hide itself
/// when <see cref="Value"/> is empty; the consumer decides that through
/// <see cref="UIElement.Visibility"/>.
/// </para>
/// <para>
/// The label column is part of a shared size group. Instances placed inside
/// the same element that sets <c>Grid.IsSharedSizeScope="True"</c> use the
/// width of the widest label; outside such a scope, each instance sizes its
/// label column to its own content.
/// </para>
/// <para>
/// <see cref="Value"/> is trimmed with an ellipsis when it does not fit,
/// and its full text is shown in a tooltip. Both <see cref="Label"/> and
/// <see cref="Value"/> are empty by default.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;StackPanel Grid.IsSharedSizeScope="True"&gt;
///   &lt;molecules:LabeledValue Label="Summary" Value="{Binding SummaryText}" /&gt;
///   &lt;molecules:LabeledValue Label="Details" Value="{Binding DetailsText}" /&gt;
/// &lt;/StackPanel&gt;
/// </code>
/// </remarks>
[AddOwner<string, LabeledContent>(
    "Label",
    XmlDocumentation = "<inheritdoc cref=\"LabeledContent.LabelProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"LabeledContent.Label\"/>"
)]
[DependencyProperty<string>(
    "Value",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Value"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the text displayed as the value. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
public partial class LabeledValue : Control
{
    static LabeledValue()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(LabeledValue),
            new FrameworkPropertyMetadata(typeof(LabeledValue))
        );
    }
}

using System.Collections;
using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;
using Quaply.Ui.Views.Molecules.Primitives;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a label next to a combo box.
/// </summary>
///
/// <remarks>
/// <para>
/// The control is responsible only for presenting the supplied label and items.
/// The consumer provides the label, the items to choose from and the currently
/// selected item.
/// </para>
/// <para>
/// <see cref="SelectedItem"/> binds two-way by default, so the selection made by
/// the user flows back to the consumer without specifying <c>Mode=TwoWay</c>.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:LabeledComboBox
///   Label="Sort by"
///   ItemsSource="{Binding SortOptions}"
///   SelectedItem="{Binding SelectedSortOption}"
/// /&gt;
/// </code>
/// </remarks>
[AddOwner<bool, LabeledContent>(
    "IsOutlined",
    XmlDocumentation = "<inheritdoc cref=\"LabeledContent.IsOutlinedProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"LabeledContent.IsOutlined\"/>"
)]
[AddOwner<string, LabeledContent>(
    "Label",
    XmlDocumentation = "<inheritdoc cref=\"LabeledContent.LabelProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"LabeledContent.Label\"/>"
)]
[DependencyProperty<double>(
    "ComboBoxMinWidth",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="ComboBoxMinWidth"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the minimum width of the combo box. The default is 0.
        </summary>
        """
)]
[AddOwner<DataTemplate, ComboBox>(
    "ItemTemplate",
    XmlDocumentation = "<inheritdoc cref=\"ComboBox.ItemTemplateProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"ComboBox.ItemTemplate\"/>"
)]
[AddOwner<IEnumerable, ComboBox>(
    "ItemsSource",
    XmlDocumentation = "<inheritdoc cref=\"ItemsControl.ItemsSourceProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"ItemsControl.ItemsSource\"/>"
)]
[AddOwner<object, ComboBox>(
    "SelectedItem",
    XmlDocumentation = "<inheritdoc cref=\"Selector.SelectedItemProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Selector.SelectedItem\"/>"
)]
public partial class LabeledComboBox : Control
{
    static LabeledComboBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(LabeledComboBox),
            new FrameworkPropertyMetadata(typeof(LabeledComboBox))
        );
    }
}

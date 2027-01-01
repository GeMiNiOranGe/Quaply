using System.Collections;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DependencyPropertyGenerator;
using Quaply.Ui.Views.Molecules.Primitives;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a label beside a row of mutually
/// exclusive segmented buttons.
/// </summary>
///
/// <remarks>
/// <para>
/// The control forwards its properties to a <see cref="SegmentedButton"/> in
/// its template and decides nothing itself. <see cref="Control.Padding"/> is
/// applied to the frame of that <see cref="SegmentedButton"/>. Items must be
/// supplied through <see cref="ItemsSource"/>; segments declared directly in
/// XAML are not supported.
/// </para>
/// <para>
/// Every forwarded property starts with the default of the matching
/// <see cref="SegmentedButton"/> property, so both controls look the same
/// until a value is set. <see cref="SelectedValue"/> binds two-way by default.
/// The label is empty by default.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:LabeledSegmentedButton
///   Label="Sort by"
///   ItemsSource="{Binding SortOptions}"
///   SelectedValue="{Binding SelectedSortOption}"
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
[AddOwner<IEnumerable, SegmentedButton>(
    "ItemsSource",
    XmlDocumentation = "<inheritdoc cref=\"SegmentedButton.ItemsSourceProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"SegmentedButton.ItemsSource\"/>"
)]
[AddOwner<DataTemplate, SegmentedButton>(
    "ItemTemplate",
    XmlDocumentation = "<inheritdoc cref=\"SegmentedButton.ItemTemplateProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"SegmentedButton.ItemTemplate\"/>"
)]
[AddOwner<double, SegmentedButton>(
    "ItemSpacing",
    DefaultValueExpression = "DefaultOf<double>(SegmentedButton.ItemSpacingProperty)",
    XmlDocumentation = "<inheritdoc cref=\"SegmentedButton.ItemSpacingProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"SegmentedButton.ItemSpacing\"/>"
)]
[AddOwner<Thickness, SegmentedButton>(
    "ItemPadding",
    DefaultValueExpression = "DefaultOf<global::System.Windows.Thickness>(SegmentedButton.ItemPaddingProperty)",
    XmlDocumentation = "<inheritdoc cref=\"SegmentedButton.ItemPaddingProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"SegmentedButton.ItemPadding\"/>"
)]
[AddOwner<CornerRadius, SegmentedButton>(
    "ItemCornerRadius",
    DefaultValueExpression = "DefaultOf<global::System.Windows.CornerRadius>(SegmentedButton.ItemCornerRadiusProperty)",
    XmlDocumentation = "<inheritdoc cref=\"SegmentedButton.ItemCornerRadiusProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"SegmentedButton.ItemCornerRadius\"/>"
)]
// DefaultValueExpression = "null" is required: without it the generator
// passes typeMetadata: null and BindsTwoWayByDefault is lost.
[AddOwner<object, SegmentedButton>(
    "SelectedValue",
    DefaultValueExpression = "null",
    DefaultBindingMode = DefaultBindingMode.TwoWay,
    XmlDocumentation = "<inheritdoc cref=\"SegmentedButton.SelectedValueProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"SegmentedButton.SelectedValue\"/>"
)]
[AddOwner<ICommand, SegmentedButton>(
    "Command",
    XmlDocumentation = "<inheritdoc cref=\"SegmentedButton.CommandProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"SegmentedButton.Command\"/>"
)]
[AddOwner<ControlAppearance, SegmentedButton>(
    "Appearance",
    DefaultValueExpression = "DefaultOf<global::Wpf.Ui.Controls.ControlAppearance>(SegmentedButton.AppearanceProperty)",
    XmlDocumentation = "<inheritdoc cref=\"SegmentedButton.AppearanceProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"SegmentedButton.Appearance\"/>"
)]
[AddOwner<ControlAppearance, SegmentedButton>(
    "SelectedAppearance",
    DefaultValueExpression = "DefaultOf<global::Wpf.Ui.Controls.ControlAppearance>(SegmentedButton.SelectedAppearanceProperty)",
    XmlDocumentation = "<inheritdoc cref=\"SegmentedButton.SelectedAppearanceProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"SegmentedButton.SelectedAppearance\"/>"
)]
public sealed partial class LabeledSegmentedButton : Control
{
    static LabeledSegmentedButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(LabeledSegmentedButton),
            new FrameworkPropertyMetadata(typeof(LabeledSegmentedButton))
        );

        // The frame padding is forwarded too, so it starts from the same
        // default as the SegmentedButton instead of the Control default.
        PaddingProperty.OverrideMetadata(
            typeof(LabeledSegmentedButton),
            new FrameworkPropertyMetadata(DefaultOf<Thickness>(PaddingProperty))
        );
    }

    // Reads the default declared by SegmentedButton, so the numbers live in
    // one place. The class constructor is run first because Padding is only
    // overridden there.
    private static T DefaultOf<T>(DependencyProperty property)
    {
        RuntimeHelpers.RunClassConstructor(typeof(SegmentedButton).TypeHandle);
        return (T)property.GetMetadata(typeof(SegmentedButton)).DefaultValue;
    }
}

using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DependencyPropertyGenerator;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational organism that displays a single-choice list in a layout
/// that adapts to the available width.
/// </summary>
///
/// <remarks>
/// <para>
/// The control owns no selection logic beyond writing the chosen item to
/// <see cref="SelectedValue"/>; the consumer decides what a change means.
/// </para>
/// <para>
/// <see cref="SelectedValue"/> is two-way by default. When
/// <see cref="ExpandedTemplate"/> is <see langword="null"/>, the expanded
/// layout falls back to a labeled combo box. The narrower layouts show a
/// button that opens a menu built from <see cref="ItemsSource"/>.
/// </para>
/// <para>
/// The data context of <see cref="ExpandedTemplate"/> is the picker itself,
/// so the template binds to <see cref="ItemsSource"/>,
/// <see cref="ItemTemplate"/>, <see cref="SelectedValue"/> and
/// <see cref="Label"/> instead of the consumer's view model.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;organisms:AdaptivePicker
///   ItemsSource="{Binding SortOptions}"
///   ItemTemplate="{StaticResource OptionTemplate}"
///   Label="Sort by"
///   SelectedValue="{Binding SelectedSortOption}"
/// /&gt;
/// </code>
/// </remarks>
[AddOwner<IEnumerable, ItemsControl>(
    "ItemsSource",
    XmlDocumentation = "<inheritdoc cref=\"ItemsControl.ItemsSourceProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"ItemsControl.ItemsSource\"/>"
)]
[DependencyProperty<object>(
    "SelectedValue",
    DefaultBindingMode = DefaultBindingMode.TwoWay,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="SelectedValue"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the chosen item. The default is <see langword="null"/>.
        </summary>
        """
)]
[AddOwner<DataTemplate, ItemsControl>(
    "ItemTemplate",
    XmlDocumentation = "<inheritdoc cref=\"ItemsControl.ItemTemplateProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"ItemsControl.ItemTemplate\"/>"
)]
[AddOwner<string, LabeledComboBox>(
    "Label",
    XmlDocumentation = "<inheritdoc cref=\"LabeledComboBox.LabelProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"LabeledComboBox.Label\"/>"
)]
[DependencyProperty<IconElement>(
    "Icon",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Icon"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the icon shown on the medium and compact buttons. The
        default is <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "ButtonToolTip",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="ButtonToolTip"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the tooltip of the medium and compact buttons. The
        default is <see langword="null"/>.
        </summary>
        """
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
        Gets or sets the minimum width of the default expanded combo box. The
        default is <c>0</c>.
        </summary>
        """
)]
[DependencyProperty<double>(
    "MediumMinWidth",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="MediumMinWidth"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the minimum width of the medium layout button. The default
        is <c>0</c>.
        </summary>
        """
)]
[DependencyProperty<double>(
    "CompactMinWidth",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="CompactMinWidth"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the minimum width of the compact layout button. The
        default is <c>0</c>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "Breakpoints",
    DefaultValue = "0;720;1120",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Breakpoints"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the semicolon-separated width thresholds that switch
        between layouts. The default is <c>"0;720;1120"</c>.
        </summary>
        """
)]
[DependencyProperty<double>(
    "ReferenceWidth",
    DefaultValue = double.NaN,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="ReferenceWidth"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the width compared against <see cref="Breakpoints"/>. The
        default is <see cref="double.NaN"/>, which measures the picker itself.
        </summary>
        """
)]
[DependencyProperty<DataTemplate>(
    "ExpandedTemplate",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="ExpandedTemplate"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the template of the expanded layout. The default is
        <see langword="null"/>, which uses a labeled combo box.
        </summary>
        """
)]
public partial class AdaptivePicker : Control
{
    static AdaptivePicker()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(AdaptivePicker),
            new FrameworkPropertyMetadata(typeof(AdaptivePicker))
        );

        CommandManager.RegisterClassCommandBinding(
            typeof(AdaptivePicker),
            new CommandBinding(
                SelectItemCommand,
                OnSelectItemExecuted,
                OnSelectItemCanExecute
            )
        );
    }

    /// <summary>
    /// Represents the command that writes its parameter to
    /// <see cref="SelectedValue"/>. The menu items of the medium and compact
    /// layouts execute it with the chosen item as the parameter.
    /// </summary>
    public static readonly RoutedCommand SelectItemCommand = new(
        nameof(SelectItemCommand),
        typeof(AdaptivePicker)
    );

    private static void OnSelectItemExecuted(
        object sender,
        ExecutedRoutedEventArgs e
    )
    {
        ((AdaptivePicker)sender).SelectedValue = e.Parameter;
        e.Handled = true;
    }

    private static void OnSelectItemCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e
    )
    {
        e.CanExecute = e.Parameter is not null;
        e.Handled = true;
    }
}

using System.Collections;
using System.Windows;
using System.Windows.Controls;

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
public class LabeledComboBox : Control
{
    static LabeledComboBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(LabeledComboBox),
            new FrameworkPropertyMetadata(typeof(LabeledComboBox))
        );
    }

    /// <summary>
    /// Identifies the <see cref="IsOutlined"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsOutlinedProperty =
        DependencyProperty.Register(
            nameof(IsOutlined),
            typeof(bool),
            typeof(LabeledComboBox),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="Label"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(
            nameof(Label),
            typeof(string),
            typeof(LabeledComboBox),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="ComboBoxMinWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ComboBoxMinWidthProperty =
        DependencyProperty.Register(
            nameof(ComboBoxMinWidth),
            typeof(double),
            typeof(LabeledComboBox),
            new PropertyMetadata(0d)
        );

    /// <summary>
    /// Identifies the <see cref="ItemTemplate"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemTemplateProperty =
        DependencyProperty.Register(
            nameof(ItemTemplate),
            typeof(DataTemplate),
            typeof(LabeledComboBox),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="ItemsSource"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemsSourceProperty =
        DependencyProperty.Register(
            nameof(ItemsSource),
            typeof(IEnumerable),
            typeof(LabeledComboBox),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="SelectedItem"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SelectedItemProperty =
        DependencyProperty.Register(
            nameof(SelectedItem),
            typeof(object),
            typeof(LabeledComboBox),
            new FrameworkPropertyMetadata(
                null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
            )
        );

    /// <summary>
    /// Gets or sets whether an outline is drawn around the whole row. The
    /// default is <see langword="false"/>.
    /// </summary>
    public bool IsOutlined
    {
        get => (bool)GetValue(IsOutlinedProperty);
        set => SetValue(IsOutlinedProperty, value);
    }

    /// <summary>
    /// Gets or sets the label displayed beside the combo box. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the minimum width of the combo box. The default is 0.
    /// </summary>
    public double ComboBoxMinWidth
    {
        get => (double)GetValue(ComboBoxMinWidthProperty);
        set => SetValue(ComboBoxMinWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the template used to display each item in the combo box.
    /// The default is <see langword="null"/>, which uses the default item
    /// presentation.
    /// </summary>
    public DataTemplate? ItemTemplate
    {
        get => (DataTemplate?)GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the collection of items the user can choose from.
    /// The default is <see langword="null"/>.
    /// </summary>
    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets the currently selected item. The default is
    /// <see langword="null"/>, which means no item is selected.
    /// </summary>
    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }
}

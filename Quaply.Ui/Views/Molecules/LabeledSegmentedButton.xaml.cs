using System.Collections;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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
public sealed class LabeledSegmentedButton : Control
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
            new FrameworkPropertyMetadata(DefaultOf(PaddingProperty))
        );
    }

    /// <summary>
    /// Identifies the <see cref="IsOutlined"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsOutlinedProperty =
        DependencyProperty.Register(
            nameof(IsOutlined),
            typeof(bool),
            typeof(LabeledSegmentedButton),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="Label"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(
            nameof(Label),
            typeof(string),
            typeof(LabeledSegmentedButton),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="ItemsSource"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemsSourceProperty =
        DependencyProperty.Register(
            nameof(ItemsSource),
            typeof(IEnumerable),
            typeof(LabeledSegmentedButton),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="ItemTemplate"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemTemplateProperty =
        DependencyProperty.Register(
            nameof(ItemTemplate),
            typeof(DataTemplate),
            typeof(LabeledSegmentedButton),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="ItemSpacing"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemSpacingProperty =
        DependencyProperty.Register(
            nameof(ItemSpacing),
            typeof(double),
            typeof(LabeledSegmentedButton),
            new PropertyMetadata(DefaultOf(SegmentedButton.ItemSpacingProperty))
        );

    /// <summary>
    /// Identifies the <see cref="ItemPadding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemPaddingProperty =
        DependencyProperty.Register(
            nameof(ItemPadding),
            typeof(Thickness),
            typeof(LabeledSegmentedButton),
            new PropertyMetadata(DefaultOf(SegmentedButton.ItemPaddingProperty))
        );

    /// <summary>
    /// Identifies the <see cref="ItemCornerRadius"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemCornerRadiusProperty =
        DependencyProperty.Register(
            nameof(ItemCornerRadius),
            typeof(CornerRadius),
            typeof(LabeledSegmentedButton),
            new PropertyMetadata(
                DefaultOf(SegmentedButton.ItemCornerRadiusProperty)
            )
        );

    /// <summary>
    /// Identifies the <see cref="SelectedValue"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SelectedValueProperty =
        DependencyProperty.Register(
            nameof(SelectedValue),
            typeof(object),
            typeof(LabeledSegmentedButton),
            new FrameworkPropertyMetadata(
                null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
            )
        );

    /// <summary>
    /// Identifies the <see cref="Command"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.Register(
            nameof(Command),
            typeof(ICommand),
            typeof(LabeledSegmentedButton),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="Appearance"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty AppearanceProperty =
        DependencyProperty.Register(
            nameof(Appearance),
            typeof(ControlAppearance),
            typeof(LabeledSegmentedButton),
            new PropertyMetadata(DefaultOf(SegmentedButton.AppearanceProperty))
        );

    /// <summary>
    /// Identifies the <see cref="SelectedAppearance"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SelectedAppearanceProperty =
        DependencyProperty.Register(
            nameof(SelectedAppearance),
            typeof(ControlAppearance),
            typeof(LabeledSegmentedButton),
            new PropertyMetadata(
                DefaultOf(SegmentedButton.SelectedAppearanceProperty)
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
    /// Gets or sets the text displayed as the label. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the collection of items shown as segments. The default is
    /// <see langword="null"/>.
    /// </summary>
    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets the template used to display each item. The default is
    /// <see langword="null"/>, which uses the default item presentation.
    /// </summary>
    public DataTemplate? ItemTemplate
    {
        get => (DataTemplate?)GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the horizontal gap between adjacent segments. The default
    /// is the default of <see cref="SegmentedButton.ItemSpacing"/>.
    /// </summary>
    public double ItemSpacing
    {
        get => (double)GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets the space between the content of a segment and its edge.
    /// The default is the default of
    /// <see cref="SegmentedButton.ItemPadding"/>.
    /// </summary>
    public Thickness ItemPadding
    {
        get => (Thickness)GetValue(ItemPaddingProperty);
        set => SetValue(ItemPaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius of every segment. The default is
    /// <c>4</c>.
    /// </summary>
    public CornerRadius ItemCornerRadius
    {
        get => (CornerRadius)GetValue(ItemCornerRadiusProperty);
        set => SetValue(ItemCornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the value of the selected segment. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? SelectedValue
    {
        get => GetValue(SelectedValueProperty);
        set => SetValue(SelectedValueProperty, value);
    }

    /// <summary>
    /// Gets or sets the command executed with the clicked segment's value as
    /// parameter. The default is <see langword="null"/>.
    /// </summary>
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the appearance of segments that are not selected. The
    /// default is the default of <see cref="SegmentedButton.Appearance"/>.
    /// </summary>
    public ControlAppearance Appearance
    {
        get => (ControlAppearance)GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>
    /// Gets or sets the appearance of the selected segment. The default is the
    /// default of <see cref="SegmentedButton.SelectedAppearance"/>.
    /// </summary>
    public ControlAppearance SelectedAppearance
    {
        get => (ControlAppearance)GetValue(SelectedAppearanceProperty);
        set => SetValue(SelectedAppearanceProperty, value);
    }

    // Reads the default declared by SegmentedButton, so the numbers live in
    // one place. The class constructor is run first because Padding is only
    // overridden there.
    private static object? DefaultOf(DependencyProperty property)
    {
        RuntimeHelpers.RunClassConstructor(typeof(SegmentedButton).TypeHandle);
        return property.GetMetadata(typeof(SegmentedButton)).DefaultValue;
    }
}

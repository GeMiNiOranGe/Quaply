using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Views.Organisms;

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
public class AdaptivePicker : Control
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
    /// Identifies the <see cref="ItemsSource"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemsSourceProperty =
        DependencyProperty.Register(
            nameof(ItemsSource),
            typeof(IEnumerable),
            typeof(AdaptivePicker),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="SelectedValue"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SelectedValueProperty =
        DependencyProperty.Register(
            nameof(SelectedValue),
            typeof(object),
            typeof(AdaptivePicker),
            new FrameworkPropertyMetadata(
                null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
            )
        );

    /// <summary>
    /// Identifies the <see cref="ItemTemplate"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemTemplateProperty =
        DependencyProperty.Register(
            nameof(ItemTemplate),
            typeof(DataTemplate),
            typeof(AdaptivePicker),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="Label"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(
            nameof(Label),
            typeof(string),
            typeof(AdaptivePicker),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="Icon"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(
            nameof(Icon),
            typeof(IconElement),
            typeof(AdaptivePicker),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="ButtonToolTip"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ButtonToolTipProperty =
        DependencyProperty.Register(
            nameof(ButtonToolTip),
            typeof(object),
            typeof(AdaptivePicker),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="ComboBoxMinWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ComboBoxMinWidthProperty =
        DependencyProperty.Register(
            nameof(ComboBoxMinWidth),
            typeof(double),
            typeof(AdaptivePicker),
            new PropertyMetadata(0d)
        );

    /// <summary>
    /// Identifies the <see cref="MediumMinWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MediumMinWidthProperty =
        DependencyProperty.Register(
            nameof(MediumMinWidth),
            typeof(double),
            typeof(AdaptivePicker),
            new PropertyMetadata(0d)
        );

    /// <summary>
    /// Identifies the <see cref="CompactMinWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CompactMinWidthProperty =
        DependencyProperty.Register(
            nameof(CompactMinWidth),
            typeof(double),
            typeof(AdaptivePicker),
            new PropertyMetadata(0d)
        );

    /// <summary>
    /// Identifies the <see cref="Breakpoints"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BreakpointsProperty =
        DependencyProperty.Register(
            nameof(Breakpoints),
            typeof(string),
            typeof(AdaptivePicker),
            new PropertyMetadata("0;720;1120")
        );

    /// <summary>
    /// Identifies the <see cref="ReferenceWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ReferenceWidthProperty =
        DependencyProperty.Register(
            nameof(ReferenceWidth),
            typeof(double),
            typeof(AdaptivePicker),
            new PropertyMetadata(double.NaN)
        );

    /// <summary>
    /// Identifies the <see cref="ExpandedTemplate"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ExpandedTemplateProperty =
        DependencyProperty.Register(
            nameof(ExpandedTemplate),
            typeof(DataTemplate),
            typeof(AdaptivePicker),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Represents the command that writes its parameter to
    /// <see cref="SelectedValue"/>. The menu items of the medium and compact
    /// layouts execute it with the chosen item as the parameter.
    /// </summary>
    public static readonly RoutedCommand SelectItemCommand = new(
        nameof(SelectItemCommand),
        typeof(AdaptivePicker)
    );

    /// <summary>
    /// Gets or sets the items to choose from. The default is
    /// <see langword="null"/>.
    /// </summary>
    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets the chosen item. The default is <see langword="null"/>.
    /// </summary>
    public object? SelectedValue
    {
        get => GetValue(SelectedValueProperty);
        set => SetValue(SelectedValueProperty, value);
    }

    /// <summary>
    /// Gets or sets the template used to display each item. The default is
    /// <see langword="null"/>.
    /// </summary>
    public DataTemplate? ItemTemplate
    {
        get => (DataTemplate?)GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the label shown in the expanded layout. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon shown on the medium and compact buttons. The
    /// default is <see langword="null"/>.
    /// </summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Gets or sets the tooltip of the medium and compact buttons. The
    /// default is <see langword="null"/>.
    /// </summary>
    public object? ButtonToolTip
    {
        get => GetValue(ButtonToolTipProperty);
        set => SetValue(ButtonToolTipProperty, value);
    }

    /// <summary>
    /// Gets or sets the minimum width of the default expanded combo box. The
    /// default is <c>0</c>.
    /// </summary>
    public double ComboBoxMinWidth
    {
        get => (double)GetValue(ComboBoxMinWidthProperty);
        set => SetValue(ComboBoxMinWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the minimum width of the medium layout button. The default
    /// is <c>0</c>.
    /// </summary>
    public double MediumMinWidth
    {
        get => (double)GetValue(MediumMinWidthProperty);
        set => SetValue(MediumMinWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the minimum width of the compact layout button. The
    /// default is <c>0</c>.
    /// </summary>
    public double CompactMinWidth
    {
        get => (double)GetValue(CompactMinWidthProperty);
        set => SetValue(CompactMinWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the semicolon-separated width thresholds that switch
    /// between layouts. The default is <c>"0;720;1120"</c>.
    /// </summary>
    public string Breakpoints
    {
        get => (string)GetValue(BreakpointsProperty);
        set => SetValue(BreakpointsProperty, value);
    }

    /// <summary>
    /// Gets or sets the width compared against <see cref="Breakpoints"/>. The
    /// default is <see cref="double.NaN"/>, which measures the picker itself.
    /// </summary>
    public double ReferenceWidth
    {
        get => (double)GetValue(ReferenceWidthProperty);
        set => SetValue(ReferenceWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the template of the expanded layout. The default is
    /// <see langword="null"/>, which uses a labeled combo box.
    /// </summary>
    public DataTemplate? ExpandedTemplate
    {
        get => (DataTemplate?)GetValue(ExpandedTemplateProperty);
        set => SetValue(ExpandedTemplateProperty, value);
    }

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

using System.Collections.Specialized;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays 2-3 mutually exclusive buttons in
/// a single row.
/// </summary>
///
/// <remarks>
/// <para>
/// The control does not decide what a selection means; it only reports the
/// clicked value through <see cref="SelectedValue"/> and
/// <see cref="Command"/>. For more options use ComboBox or DropDownButton.
/// </para>
/// <para>
/// <see cref="SelectedValue"/> binds two-way by default. The frame's fill
/// comes from <see cref="Control.Background"/>, which the default style sets
/// to a theme brush. The space between the frame and the segments comes from
/// <see cref="Control.Padding"/> (<c>2</c> by default) and the gap between
/// segments from <see cref="ItemSpacing"/> (<c>2</c> by default). The space
/// inside each segment comes from <see cref="ItemPadding"/>, which together
/// with the font decides the height of the control.
/// </para>
/// <para>
/// The corner radius of the segments comes from <see cref="ItemCornerRadius"/>
/// (<c>4</c> by default). The frame's radius is derived from it plus
/// the padding and is exposed read-only as <see cref="FrameCornerRadius"/>,
/// so corners stay concentric.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:SegmentedButton
///   Padding="0"
///   ItemSpacing="0"
///   SelectedValue="{Binding SelectedMode}"
/// &gt;
///   ...
/// &lt;/molecules:SegmentedButton&gt;
/// </code>
/// </remarks>
public sealed class SegmentedButton : ItemsControl
{
    private const int MinItems = 2;
    private const int MaxItems = 3;

    // Default corner radius of every segment. Single source of truth for the
    // ItemCornerRadius metadata. The frame's radius is derived from it.
    private const double DefaultItemCornerRadius = 4;

    // Defaults of the frame padding and the gap between segments. They live in
    // the property metadata (not in the style) so that LabeledSegmentedButton
    // can mirror them without repeating the numbers.
    private const double DefaultFramePadding = 2;
    private const double DefaultItemSpacing = 2;

    // Default space inside each segment. Single source of truth for the
    // ItemPadding metadata.
    private static readonly Thickness DefaultItemPadding = new(16, 6, 16, 7);

    static SegmentedButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SegmentedButton),
            new FrameworkPropertyMetadata(typeof(SegmentedButton))
        );

        // Frame radius depends on padding, so recompute when padding changes.
        PaddingProperty.OverrideMetadata(
            typeof(SegmentedButton),
            new FrameworkPropertyMetadata(
                new Thickness(DefaultFramePadding),
                OnPaddingChanged
            )
        );
    }

    /// <summary>
    /// Identifies the <see cref="ItemSpacing"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemSpacingProperty =
        DependencyProperty.Register(
            nameof(ItemSpacing),
            typeof(double),
            typeof(SegmentedButton),
            new PropertyMetadata(DefaultItemSpacing, OnSegmentsPropertyChanged)
        );

    /// <summary>
    /// Identifies the <see cref="ItemPadding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemPaddingProperty =
        DependencyProperty.Register(
            nameof(ItemPadding),
            typeof(Thickness),
            typeof(SegmentedButton),
            new PropertyMetadata(DefaultItemPadding, OnSegmentsPropertyChanged)
        );

    /// <summary>
    /// Identifies the <see cref="ItemCornerRadius"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemCornerRadiusProperty =
        DependencyProperty.Register(
            nameof(ItemCornerRadius),
            typeof(CornerRadius),
            typeof(SegmentedButton),
            new PropertyMetadata(
                new CornerRadius(DefaultItemCornerRadius),
                OnItemCornerRadiusChanged
            )
        );

    /// <summary>
    /// Identifies the <see cref="SelectedValue"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SelectedValueProperty =
        DependencyProperty.Register(
            nameof(SelectedValue),
            typeof(object),
            typeof(SegmentedButton),
            new FrameworkPropertyMetadata(
                null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnSegmentsPropertyChanged
            )
        );

    /// <summary>
    /// Identifies the <see cref="Command"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.Register(
            nameof(Command),
            typeof(ICommand),
            typeof(SegmentedButton)
        );

    /// <summary>
    /// Identifies the <see cref="Appearance"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty AppearanceProperty =
        DependencyProperty.Register(
            nameof(Appearance),
            typeof(ControlAppearance),
            typeof(SegmentedButton),
            new PropertyMetadata(
                ControlAppearance.Transparent,
                OnSegmentsPropertyChanged
            )
        );

    /// <summary>
    /// Identifies the <see cref="SelectedAppearance"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SelectedAppearanceProperty =
        DependencyProperty.Register(
            nameof(SelectedAppearance),
            typeof(ControlAppearance),
            typeof(SegmentedButton),
            new PropertyMetadata(
                ControlAppearance.Secondary,
                OnSegmentsPropertyChanged
            )
        );

    private static readonly DependencyPropertyKey FrameCornerRadiusPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(FrameCornerRadius),
            typeof(CornerRadius),
            typeof(SegmentedButton),
            // Segment radius + the default frame padding.
            new PropertyMetadata(
                new CornerRadius(DefaultItemCornerRadius + DefaultFramePadding)
            )
        );

    /// <summary>
    /// Identifies the <see cref="FrameCornerRadius"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty FrameCornerRadiusProperty =
        FrameCornerRadiusPropertyKey.DependencyProperty;

    public SegmentedButton()
    {
        AddHandler(
            ButtonBase.ClickEvent,
            new RoutedEventHandler(OnSegmentClick)
        );
        ItemContainerGenerator.StatusChanged += OnGeneratorStatusChanged;
        Loaded += OnLoaded;
    }

    /// <summary>
    /// Gets or sets the horizontal gap between adjacent segments. The default
    /// is <c>2</c>.
    /// </summary>
    public double ItemSpacing
    {
        get => (double)GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets the space between the content of a segment and its edge.
    /// The default is <c>16,6,16,7</c>.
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
    /// default is <see cref="ControlAppearance.Transparent"/>.
    /// </summary>
    public ControlAppearance Appearance
    {
        get => (ControlAppearance)GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>
    /// Gets or sets the appearance of the selected segment. The default is
    /// <see cref="ControlAppearance.Secondary"/>.
    /// </summary>
    public ControlAppearance SelectedAppearance
    {
        get => (ControlAppearance)GetValue(SelectedAppearanceProperty);
        set => SetValue(SelectedAppearanceProperty, value);
    }

    /// <summary>
    /// Gets the corner radius of the frame around the segments. It is the
    /// segment radius plus the frame padding, so corners stay concentric. The
    /// default is <c>6</c>.
    /// </summary>
    public CornerRadius FrameCornerRadius =>
        (CornerRadius)GetValue(FrameCornerRadiusProperty);

    protected override bool IsItemItsOwnContainerOverride(object item)
    {
        return item is SegmentedButtonItem;
    }

    protected override DependencyObject GetContainerForItemOverride()
    {
        return new SegmentedButtonItem();
    }

    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        base.OnItemsChanged(e);

        if (Items.Count > MaxItems)
        {
            throw new InvalidOperationException(
                $"{nameof(SegmentedButton)} supports at most {MaxItems} items. "
                    + "Use a ComboBox or DropDownButton for more options."
            );
        }

        RefreshSegments();
    }

    private static void OnPaddingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((SegmentedButton)d).UpdateFrameCornerRadius();
    }

    private static void OnItemCornerRadiusChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        var control = (SegmentedButton)d;
        control.UpdateFrameCornerRadius();
        control.RefreshSegments();
    }

    private static void OnSegmentsPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((SegmentedButton)d).RefreshSegments();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Debug.Assert(
            Items.Count is >= MinItems and <= MaxItems,
            $"{nameof(SegmentedButton)} expects {MinItems}-{MaxItems} items, got {Items.Count}."
        );
    }

    private void OnGeneratorStatusChanged(object? sender, EventArgs e)
    {
        if (
            ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated
        )
        {
            RefreshSegments();
        }
    }

    private void OnSegmentClick(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is not SegmentedButtonItem container)
        {
            return;
        }

        object item = ItemContainerGenerator.ItemFromContainer(container);
        if (item == DependencyProperty.UnsetValue)
        {
            return;
        }

        object? value = ValueOf(item);
        if (Equals(value, SelectedValue))
        {
            return;
        }

        SetCurrentValue(SelectedValueProperty, value);

        if (Command?.CanExecute(value) == true)
        {
            Command.Execute(value);
        }
    }

    private void UpdateFrameCornerRadius()
    {
        // Concentric corners: outer radius = inner radius + padding.
        // Padding may be non-uniform; the smallest side keeps the frame
        // from being rounder than any gap allows.
        double inset = Math.Min(
            Math.Min(Padding.Left, Padding.Top),
            Math.Min(Padding.Right, Padding.Bottom)
        );

        CornerRadius item = ItemCornerRadius;

        SetValue(
            FrameCornerRadiusPropertyKey,
            new CornerRadius(
                item.TopLeft + inset,
                item.TopRight + inset,
                item.BottomRight + inset,
                item.BottomLeft + inset
            )
        );
    }

    private void RefreshSegments()
    {
        int count = Items.Count;

        for (int i = 0; i < count; i++)
        {
            if (
                ItemContainerGenerator.ContainerFromIndex(i)
                is not SegmentedButtonItem segment
            )
            {
                continue;
            }

            bool isSelected = Equals(ValueOf(Items[i]), SelectedValue);

            segment.Appearance = isSelected ? SelectedAppearance : Appearance;
            segment.CornerRadius = ItemCornerRadius;
            segment.BorderThickness = new Thickness(0);
            segment.Padding = ItemPadding;
            segment.Margin = new Thickness(i == 0 ? 0 : ItemSpacing, 0, 0, 0);
        }
    }

    private static object? ValueOf(object item)
    {
        return item is SegmentedButtonItem s ? s.Value : item;
    }
}

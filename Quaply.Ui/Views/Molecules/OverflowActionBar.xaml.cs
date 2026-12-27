using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Quaply.Ui.Foundations;
using Quaply.Ui.Utilities;
using Quaply.Ui.Views.Molecules.Primitives;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a row of icon-only buttons and
/// moves the ones that do not fit the available width into an overflow menu.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only decides which items are shown as buttons and which are
/// listed in the menu. It does not decide when an action is available; each
/// command's <c>CanExecute</c> does, and an item without a command is shown
/// disabled. Items are meant to be shared by many bars, so their placement
/// cannot differ from one bar to another.
/// </para>
/// <para>
/// The size class is resolved from <see cref="ReferenceWidth"/> and
/// <see cref="Breakpoints"/>, never from the width of the control itself, so
/// the control is safe in an auto-sized container. While
/// <see cref="ReferenceWidth"/> is <see cref="double.NaN"/>, the
/// <see cref="SizeClass.Compact"/> size class is used. An item is shown as a
/// button when the size class is at least its
/// <see cref="OverflowActionBarItem.MinSizeClass"/>; otherwise it is listed in
/// the menu. Both lists keep the order of <see cref="Items"/>.
/// </para>
/// <para>
/// A separator is kept only between two items that end up in the same place
/// and is dropped otherwise, so none is shown first, last or twice in a row.
/// The overflow button is collapsed while the menu would be empty.
/// </para>
/// <para>
/// <see cref="CommandParameter"/> is shared by all buttons and menu entries.
/// Every button and menu entry receives its own copy of the icon of its item,
/// so one <see cref="Items"/> can be assigned to any number of bars. The menu
/// is created when the overflow button is clicked and discarded afterwards.
/// The placement is computed when <see cref="Items"/> is assigned or the size
/// class changes; adding or removing entries later is not tracked.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer. A replacement
/// template should present <see cref="InlineItems"/> and name its overflow
/// button <c>PART_OverflowButton</c>, because the control opens the menu from
/// it.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:OverflowActionBar
///   Breakpoints="0;640;1280"
///   CommandParameter="{Binding}"
///   Items="{StaticResource ItemActions}"
///   OverflowButtonLabel="More"
///   ReferenceWidth="{Binding ActualWidth, ElementName=Container}" /&gt;
/// </code>
/// </remarks>
[TemplatePart(Name = OverflowButtonPart, Type = typeof(ButtonBase))]
public sealed class OverflowActionBar : Control
{
    static OverflowActionBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(OverflowActionBar),
            new FrameworkPropertyMetadata(typeof(OverflowActionBar))
        );
    }

    private const string OverflowButtonPart = "PART_OverflowButton";

    private ButtonBase? _overflowButton;
    private SizeClass? _appliedSizeClass;

    /// <summary>
    /// Identifies the <see cref="Items"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ItemsProperty =
        DependencyProperty.Register(
            nameof(Items),
            typeof(IEnumerable<OverflowActionBarItemBase>),
            typeof(OverflowActionBar),
            new PropertyMetadata(null, OnItemsChanged)
        );

    /// <summary>
    /// Identifies the <see cref="CommandParameter"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CommandParameterProperty =
        DependencyProperty.Register(
            nameof(CommandParameter),
            typeof(object),
            typeof(OverflowActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="ReferenceWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ReferenceWidthProperty =
        DependencyProperty.Register(
            nameof(ReferenceWidth),
            typeof(double),
            typeof(OverflowActionBar),
            new PropertyMetadata(double.NaN, OnLayoutInputChanged)
        );

    /// <summary>
    /// Identifies the <see cref="Breakpoints"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BreakpointsProperty =
        DependencyProperty.Register(
            nameof(Breakpoints),
            typeof(BreakpointSet),
            typeof(OverflowActionBar),
            new PropertyMetadata(BreakpointSet.Default, OnLayoutInputChanged)
        );

    /// <summary>
    /// Identifies the <see cref="OverflowButtonLabel"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty OverflowButtonLabelProperty =
        DependencyProperty.Register(
            nameof(OverflowButtonLabel),
            typeof(string),
            typeof(OverflowActionBar),
            new PropertyMetadata(string.Empty)
        );

    private static readonly DependencyPropertyKey InlineItemsPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(InlineItems),
            typeof(IReadOnlyList<OverflowActionBarItemBase>),
            typeof(OverflowActionBar),
            new PropertyMetadata(Array.Empty<OverflowActionBarItemBase>())
        );

    /// <summary>
    /// Identifies the <see cref="InlineItems"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty InlineItemsProperty =
        InlineItemsPropertyKey.DependencyProperty;

    private static readonly DependencyPropertyKey OverflowItemsPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(OverflowItems),
            typeof(IReadOnlyList<OverflowActionBarItemBase>),
            typeof(OverflowActionBar),
            new PropertyMetadata(Array.Empty<OverflowActionBarItemBase>())
        );

    /// <summary>
    /// Identifies the <see cref="OverflowItems"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty OverflowItemsProperty =
        OverflowItemsPropertyKey.DependencyProperty;

    private static readonly DependencyPropertyKey HasOverflowItemsPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(HasOverflowItems),
            typeof(bool),
            typeof(OverflowActionBar),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="HasOverflowItems"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HasOverflowItemsProperty =
        HasOverflowItemsPropertyKey.DependencyProperty;

    /// <summary>
    /// Gets or sets the entries to display, in order. The default is
    /// <see langword="null"/>, which displays nothing.
    /// </summary>
    public IEnumerable<OverflowActionBarItemBase>? Items
    {
        get => (IEnumerable<OverflowActionBarItemBase>?)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    /// <summary>
    /// Gets or sets the parameter passed to the command of every item. The
    /// default is <see langword="null"/>.
    /// </summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>
    /// Gets or sets the width compared against <see cref="Breakpoints"/>. The
    /// default is <see cref="double.NaN"/>, which selects the
    /// <see cref="SizeClass.Compact"/> size class.
    /// </summary>
    public double ReferenceWidth
    {
        get => (double)GetValue(ReferenceWidthProperty);
        set => SetValue(ReferenceWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the width thresholds that separate the size classes. The
    /// default is <see cref="BreakpointSet.Default"/>; <see langword="null"/>
    /// also resolves to it.
    /// </summary>
    public BreakpointSet? Breakpoints
    {
        get => (BreakpointSet?)GetValue(BreakpointsProperty);
        set => SetValue(BreakpointsProperty, value);
    }

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the overflow button.
    /// The default is <see cref="string.Empty"/>.
    /// </summary>
    public string OverflowButtonLabel
    {
        get => (string)GetValue(OverflowButtonLabelProperty);
        set => SetValue(OverflowButtonLabelProperty, value);
    }

    /// <summary>
    /// Gets the entries currently shown as buttons. The default is an empty
    /// list.
    /// </summary>
    public IReadOnlyList<OverflowActionBarItemBase> InlineItems
    {
        get =>
            (IReadOnlyList<OverflowActionBarItemBase>)
                GetValue(InlineItemsProperty);
        private set => SetValue(InlineItemsPropertyKey, value);
    }

    /// <summary>
    /// Gets the entries currently listed in the menu. The default is an empty
    /// list.
    /// </summary>
    public IReadOnlyList<OverflowActionBarItemBase> OverflowItems
    {
        get =>
            (IReadOnlyList<OverflowActionBarItemBase>)
                GetValue(OverflowItemsProperty);
        private set => SetValue(OverflowItemsPropertyKey, value);
    }

    /// <summary>
    /// Gets whether the menu has at least one entry. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool HasOverflowItems
    {
        get => (bool)GetValue(HasOverflowItemsProperty);
        private set => SetValue(HasOverflowItemsPropertyKey, value);
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        if (_overflowButton is not null)
        {
            _overflowButton.Click -= OnOverflowButtonClick;
        }

        base.OnApplyTemplate();

        _overflowButton = GetTemplateChild(OverflowButtonPart) as ButtonBase;

        if (_overflowButton is not null)
        {
            _overflowButton.Click += OnOverflowButtonClick;
        }
    }

    private static void OnItemsChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((OverflowActionBar)d).Refresh(force: true);
    }

    private static void OnLayoutInputChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((OverflowActionBar)d).Refresh(force: false);
    }

    private void Refresh(bool force)
    {
        SizeClass sizeClass = ResolveSizeClass();

        // Placement depends only on the size class: same class, same lists.
        if (!force && _appliedSizeClass == sizeClass)
        {
            return;
        }

        _appliedSizeClass = sizeClass;

        List<OverflowActionBarItemBase> inline = [];
        List<OverflowActionBarItemBase> overflow = [];
        Partition(sizeClass, inline, overflow);

        InlineItems = inline;
        OverflowItems = overflow;
        HasOverflowItems = overflow.Count > 0;
    }

    private SizeClass ResolveSizeClass()
    {
        double width = ReferenceWidth;

        // Width unknown: fall back to the smallest layout.
        if (double.IsNaN(width) || width <= 0)
        {
            return SizeClass.Compact;
        }

        return (Breakpoints ?? BreakpointSet.Default).Resolve(width);
    }

    private void Partition(
        SizeClass sizeClass,
        List<OverflowActionBarItemBase> inline,
        List<OverflowActionBarItemBase> overflow
    )
    {
        if (Items is null)
        {
            return;
        }

        List<OverflowActionBarItemBase> source = [.. Items];
        int rank = Rank(sizeClass);

        // true = button, false = menu, null = separator (decided below).
        bool?[] placedInline = new bool?[source.Count];

        for (int i = 0; i < source.Count; i++)
        {
            if (source[i] is OverflowActionBarItem action)
            {
                placedInline[i] = Rank(action.MinSizeClass) <= rank;
            }
        }

        for (int i = 0; i < source.Count; i++)
        {
            switch (source[i])
            {
                case OverflowActionBarItem action:
                    (placedInline[i] == true ? inline : overflow).Add(action);
                    break;

                case OverflowActionBarSeparator separator:
                    bool? before = NeighbourPlacement(placedInline, i, -1);
                    bool? after = NeighbourPlacement(placedInline, i, 1);

                    // Leading, trailing, or between two different places.
                    if (before is null || before != after)
                    {
                        break;
                    }

                    List<OverflowActionBarItemBase> target =
                        before == true ? inline : overflow;

                    if (
                        target.Count > 0
                        && target[^1] is not OverflowActionBarSeparator
                    )
                    {
                        target.Add(separator);
                    }

                    break;
            }
        }
    }

    private static bool? NeighbourPlacement(bool?[] placed, int index, int step)
    {
        for (int i = index + step; i >= 0 && i < placed.Length; i += step)
        {
            if (placed[i] is not null)
            {
                return placed[i];
            }
        }

        return null;
    }

    private static int Rank(SizeClass sizeClass) =>
        sizeClass switch
        {
            SizeClass.Expanded => 2,
            SizeClass.Medium => 1,
            _ => 0,
        };

    private void OnOverflowButtonClick(object sender, RoutedEventArgs e)
    {
        if (_overflowButton is null || OverflowItems.Count == 0)
        {
            return;
        }

        ContextMenu menu = CreateMenu();
        menu.PlacementTarget = _overflowButton;
        menu.Placement = PlacementMode.Bottom;
        menu.IsOpen = true;
    }

    // Built per click and dropped on close: rows that are never clicked cost
    // nothing, and values are set directly, so no binding has to resolve from
    // outside the visual tree.
    private ContextMenu CreateMenu()
    {
        ContextMenu menu = new();

        foreach (OverflowActionBarItemBase entry in OverflowItems)
        {
            if (entry is OverflowActionBarSeparator)
            {
                menu.Items.Add(new Separator());
                continue;
            }

            if (entry is not OverflowActionBarItem action)
            {
                continue;
            }

            MenuItem menuItem = new()
            {
                Header = action.Label,
                Icon = IconCloner.Clone(action.Icon),
                Command = action.Command,
                CommandParameter = CommandParameter,
                IsEnabled = action.Command is not null,
            };

            if (action.IsDestructive)
            {
                menuItem.SetResourceReference(
                    ForegroundProperty,
                    "SystemFillColorCriticalBrush"
                );
            }

            menu.Items.Add(menuItem);
        }

        return menu;
    }
}

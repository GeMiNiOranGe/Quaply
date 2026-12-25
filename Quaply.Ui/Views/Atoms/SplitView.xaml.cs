using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A presentational atom that displays a main content area beside a pane
/// that is shown inline or as an overlay.
/// </summary>
///
/// <remarks>
/// <para>
/// The control owns presentation only: display mode, pane width, resizing,
/// pinning and the closing rules. It never decides when the pane should open
/// or what it shows. Consumers set <see cref="IsPaneOpen"/> and
/// <see cref="IsPaneEmpty"/> and fill <see cref="PaneContent"/>.
/// </para>
/// <para>
/// The pane is shown as an overlay when the control is narrower than
/// <see cref="OverlayBreakpoint"/>, or when it cannot fit
/// <see cref="MinContentLength"/> plus <see cref="MinPaneLength"/>. The
/// result is exposed through <see cref="IsPaneOverlay"/>, which is computed
/// by the control: read it with a one-way binding or push it with
/// <c>Mode=OneWayToSource</c>, never set it directly.
/// </para>
/// <para>
/// Inline, the pane is visible while <see cref="IsPaneOpen"/> or
/// <see cref="IsPanePinned"/> is true, even when it is empty. As an overlay,
/// it is visible only while <see cref="IsPaneOpen"/> is true and
/// <see cref="IsPaneEmpty"/> is false, because an empty overlay would only
/// obscure the content. The effective result is
/// <see cref="IsPaneVisible"/>.
/// </para>
/// <para>
/// When <see cref="IsPaneEmpty"/> becomes true, or <see cref="IsPanePinned"/>
/// becomes false, an empty and unpinned pane closes itself by clearing
/// <see cref="IsPaneOpen"/>. Bind <see cref="IsPaneOpen"/> two-way (the
/// default) so the consumer sees that change.
/// </para>
/// <para>
/// The control has no commands. To close the pane, set
/// <see cref="IsPaneOpen"/> to false. Escape closes a visible overlay and,
/// with <see cref="IsLightDismissEnabled"/>, so does a click outside it
/// (the click lands on the scrim, if any). Pinning only matters inline, so the
/// consumer decides whether closing also clears <see cref="IsPanePinned"/>.
/// </para>
/// <para>
/// While an overlay is visible, <see cref="ScrimBrush"/> paints a layer
/// between the content and the pane. The layer blocks interaction with the
/// content. It is optional: without a brush, no layer is shown.
/// </para>
/// <para>
/// Inline, the pane can be resized with the handle between the areas, unless
/// <see cref="MaxPaneLength"/> is not greater than
/// <see cref="MinPaneLength"/>. The pane width is
/// <see cref="PaneLength"/> clamped between <see cref="MinPaneLength"/> and
/// <see cref="MaxPaneLength"/>, and never takes more room than leaves
/// <see cref="MinContentLength"/> to the content. The width is not modified
/// by clamping, so it is restored when the control grows again.
/// </para>
/// <para>
/// The visual structure lives in the default
/// <see cref="ControlTemplate"/> (Themes/Generic.xaml) and can be replaced
/// by the consumer. A replacement template must keep the parts named by
/// <see cref="TemplatePartAttribute"/>, and a three-column
/// <see cref="Grid"/> for <c>PART_LayoutRoot</c>.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;atoms:SplitView
///   IsPaneEmpty="{Binding IsSummaryEmpty}"
///   IsPaneOpen="{Binding IsSummaryOpen}"
///   MinPaneLength="400"
///   OverlayBreakpoint="1120"
///   PanePlacement="Right"&gt;
///   &lt;ListView ItemsSource="{Binding Items}" /&gt;
///   &lt;atoms:SplitView.PaneContent&gt;
///     &lt;TextBlock Text="{Binding SummaryText}" /&gt;
///   &lt;/atoms:SplitView.PaneContent&gt;
/// &lt;/atoms:SplitView&gt;
/// </code>
/// </remarks>
[TemplatePart(Name = LayoutRootPartName, Type = typeof(Grid))]
[TemplatePart(Name = ContentHostPartName, Type = typeof(FrameworkElement))]
[TemplatePart(Name = ScrimPartName, Type = typeof(FrameworkElement))]
[TemplatePart(Name = PaneHostPartName, Type = typeof(FrameworkElement))]
[TemplatePart(Name = ResizeThumbPartName, Type = typeof(Thumb))]
public class SplitView : ContentControl
{
    private const string LayoutRootPartName = "PART_LayoutRoot";
    private const string ContentHostPartName = "PART_ContentHost";
    private const string ScrimPartName = "PART_Scrim";
    private const string PaneHostPartName = "PART_PaneHost";
    private const string ResizeThumbPartName = "PART_ResizeThumb";

    private Grid? _layoutRoot;
    private FrameworkElement? _contentHost;
    private FrameworkElement? _scrim;
    private FrameworkElement? _paneHost;
    private Thumb? _resizeThumb;

    static SplitView()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SplitView),
            new FrameworkPropertyMetadata(typeof(SplitView))
        );
    }

    /// <summary>
    /// Identifies the <see cref="PaneContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PaneContentProperty =
        DependencyProperty.Register(
            nameof(PaneContent),
            typeof(object),
            typeof(SplitView),
            new PropertyMetadata(null, OnPaneContentChanged)
        );

    /// <summary>
    /// Identifies the <see cref="IsPaneOpen"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsPaneOpenProperty =
        DependencyProperty.Register(
            nameof(IsPaneOpen),
            typeof(bool),
            typeof(SplitView),
            new FrameworkPropertyMetadata(
                false,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnLayoutPropertyChanged
            )
        );

    /// <summary>
    /// Identifies the <see cref="IsPanePinned"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsPanePinnedProperty =
        DependencyProperty.Register(
            nameof(IsPanePinned),
            typeof(bool),
            typeof(SplitView),
            new FrameworkPropertyMetadata(
                false,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnIsPanePinnedChanged
            )
        );

    /// <summary>
    /// Identifies the <see cref="IsPaneEmpty"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsPaneEmptyProperty =
        DependencyProperty.Register(
            nameof(IsPaneEmpty),
            typeof(bool),
            typeof(SplitView),
            new PropertyMetadata(false, OnIsPaneEmptyChanged)
        );

    /// <summary>
    /// Identifies the <see cref="IsPaneOverlay"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsPaneOverlayProperty =
        DependencyProperty.Register(
            nameof(IsPaneOverlay),
            typeof(bool),
            typeof(SplitView),
            new PropertyMetadata(false, OnLayoutPropertyChanged)
        );

    // Key of the read-only IsPaneVisible property; only this class sets it.
    private static readonly DependencyPropertyKey IsPaneVisiblePropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(IsPaneVisible),
            typeof(bool),
            typeof(SplitView),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="IsPaneVisible"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsPaneVisibleProperty =
        IsPaneVisiblePropertyKey.DependencyProperty;

    /// <summary>
    /// Identifies the <see cref="IsLightDismissEnabled"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsLightDismissEnabledProperty =
        DependencyProperty.Register(
            nameof(IsLightDismissEnabled),
            typeof(bool),
            typeof(SplitView),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="PanePlacement"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PanePlacementProperty =
        DependencyProperty.Register(
            nameof(PanePlacement),
            typeof(SplitViewPanePlacement),
            typeof(SplitView),
            new PropertyMetadata(
                SplitViewPanePlacement.Left,
                OnLayoutPropertyChanged
            )
        );

    /// <summary>
    /// Identifies the <see cref="PaneLength"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PaneLengthProperty =
        DependencyProperty.Register(
            nameof(PaneLength),
            typeof(double),
            typeof(SplitView),
            new FrameworkPropertyMetadata(
                double.NaN,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnLayoutPropertyChanged
            )
        );

    /// <summary>
    /// Identifies the <see cref="MinPaneLength"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MinPaneLengthProperty =
        DependencyProperty.Register(
            nameof(MinPaneLength),
            typeof(double),
            typeof(SplitView),
            new PropertyMetadata(0.0, OnLayoutPropertyChanged)
        );

    /// <summary>
    /// Identifies the <see cref="MaxPaneLength"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MaxPaneLengthProperty =
        DependencyProperty.Register(
            nameof(MaxPaneLength),
            typeof(double),
            typeof(SplitView),
            new PropertyMetadata(
                double.PositiveInfinity,
                OnLayoutPropertyChanged
            )
        );

    /// <summary>
    /// Identifies the <see cref="MinContentLength"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MinContentLengthProperty =
        DependencyProperty.Register(
            nameof(MinContentLength),
            typeof(double),
            typeof(SplitView),
            new PropertyMetadata(0.0, OnLayoutPropertyChanged)
        );

    /// <summary>
    /// Identifies the <see cref="OverlayBreakpoint"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty OverlayBreakpointProperty =
        DependencyProperty.Register(
            nameof(OverlayBreakpoint),
            typeof(double),
            typeof(SplitView),
            new PropertyMetadata(double.NaN, OnLayoutPropertyChanged)
        );

    /// <summary>
    /// Identifies the <see cref="OverlayPaneLength"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty OverlayPaneLengthProperty =
        DependencyProperty.Register(
            nameof(OverlayPaneLength),
            typeof(double),
            typeof(SplitView),
            new PropertyMetadata(double.NaN, OnLayoutPropertyChanged)
        );

    /// <summary>
    /// Gets or sets the content displayed in the pane. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? PaneContent
    {
        get => GetValue(PaneContentProperty);
        set => SetValue(PaneContentProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the pane is requested to be open. The control
    /// clears it when it closes the pane itself. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool IsPaneOpen
    {
        get => (bool)GetValue(IsPaneOpenProperty);
        set => SetValue(IsPaneOpenProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the pane stays visible inline even when
    /// <see cref="IsPaneOpen"/> is false. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool IsPanePinned
    {
        get => (bool)GetValue(IsPanePinnedProperty);
        set => SetValue(IsPanePinnedProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the pane has nothing to present. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool IsPaneEmpty
    {
        get => (bool)GetValue(IsPaneEmptyProperty);
        set => SetValue(IsPaneEmptyProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the pane is displayed as an overlay instead of
    /// inline. The control computes it; do not set it directly. The default
    /// is <see langword="false"/>.
    /// </summary>
    public bool IsPaneOverlay
    {
        get => (bool)GetValue(IsPaneOverlayProperty);
        set => SetValue(IsPaneOverlayProperty, value);
    }

    /// <summary>
    /// Gets whether the pane is currently shown, after display mode,
    /// pinning and emptiness are taken into account. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool IsPaneVisible => (bool)GetValue(IsPaneVisibleProperty);

    /// <summary>
    /// Gets or sets whether a click outside a visible overlay closes it. The
    /// default is <see langword="false"/>.
    /// </summary>
    public bool IsLightDismissEnabled
    {
        get => (bool)GetValue(IsLightDismissEnabledProperty);
        set => SetValue(IsLightDismissEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the edge on which the pane is placed. The default is
    /// <see cref="SplitViewPanePlacement.Left"/>.
    /// </summary>
    public SplitViewPanePlacement PanePlacement
    {
        get => (SplitViewPanePlacement)GetValue(PanePlacementProperty);
        set => SetValue(PanePlacementProperty, value);
    }

    /// <summary>
    /// Gets or sets the requested inline pane width. The control updates it
    /// when the pane is resized. <see cref="double.NaN"/> or a value that is
    /// not positive means <see cref="MinPaneLength"/>. The default is
    /// <see cref="double.NaN"/>.
    /// </summary>
    public double PaneLength
    {
        get => (double)GetValue(PaneLengthProperty);
        set => SetValue(PaneLengthProperty, value);
    }

    /// <summary>
    /// Gets or sets the smallest inline pane width. The default is
    /// <c>0</c>.
    /// </summary>
    public double MinPaneLength
    {
        get => (double)GetValue(MinPaneLengthProperty);
        set => SetValue(MinPaneLengthProperty, value);
    }

    /// <summary>
    /// Gets or sets the largest inline pane width. The default is
    /// <see cref="double.PositiveInfinity"/>.
    /// </summary>
    public double MaxPaneLength
    {
        get => (double)GetValue(MaxPaneLengthProperty);
        set => SetValue(MaxPaneLengthProperty, value);
    }

    /// <summary>
    /// Gets or sets the width that is always kept for the content while the
    /// pane is inline. The default is <c>0</c>.
    /// </summary>
    public double MinContentLength
    {
        get => (double)GetValue(MinContentLengthProperty);
        set => SetValue(MinContentLengthProperty, value);
    }

    /// <summary>
    /// Gets or sets the control width below which the pane becomes an
    /// overlay. <see cref="double.NaN"/> disables the breakpoint. The default
    /// is <see cref="double.NaN"/>.
    /// </summary>
    public double OverlayBreakpoint
    {
        get => (double)GetValue(OverlayBreakpointProperty);
        set => SetValue(OverlayBreakpointProperty, value);
    }

    /// <summary>
    /// Gets or sets the overlay pane width. <see cref="double.NaN"/> or a
    /// value that is not positive means the inline pane width. The default is
    /// <see cref="double.NaN"/>.
    /// </summary>
    public double OverlayPaneLength
    {
        get => (double)GetValue(OverlayPaneLengthProperty);
        set => SetValue(OverlayPaneLengthProperty, value);
    }

    // --- Lifecycle -----------------------------------------------------------

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _resizeThumb?.DragDelta -= OnResizeThumbDragDelta;

        _layoutRoot = GetTemplateChild(LayoutRootPartName) as Grid;
        _contentHost =
            GetTemplateChild(ContentHostPartName) as FrameworkElement;
        _scrim = GetTemplateChild(ScrimPartName) as FrameworkElement;
        _paneHost = GetTemplateChild(PaneHostPartName) as FrameworkElement;
        _resizeThumb = GetTemplateChild(ResizeThumbPartName) as Thumb;

        _resizeThumb?.DragDelta += OnResizeThumbDragDelta;

        Refresh();
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);

        if (sizeInfo.WidthChanged)
        {
            Refresh();
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Key == Key.Escape && !e.Handled && IsPaneOverlay && IsPaneVisible)
        {
            ClosePane();
            e.Handled = true;
        }
    }

    protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
    {
        base.OnPreviewMouseDown(e);

        if (
            IsLightDismissEnabled
            && IsPaneOverlay
            && IsPaneVisible
            && e.OriginalSource is DependencyObject source
            && !IsWithinPane(source)
        )
        {
            // Not handled on purpose: the click still reaches whatever was
            // clicked (e.g. another row's "view" button).
            ClosePane();
        }
    }

    // PaneContent is a second content slot, so it must join the logical tree
    // (DataContext, resources, ElementName lookups) like Content does.
    protected override IEnumerator LogicalChildren
    {
        get
        {
            IEnumerator baseChildren = base.LogicalChildren;

            return PaneContent is DependencyObject pane
                ? EnumerateWithPane(baseChildren, pane)
                : baseChildren;
        }
    }

    private static IEnumerator EnumerateWithPane(
        IEnumerator baseChildren,
        DependencyObject pane
    )
    {
        while (baseChildren.MoveNext())
        {
            yield return baseChildren.Current;
        }

        yield return pane;
    }

    // --- Property-changed callbacks ------------------------------------------

    private static void OnPaneContentChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        SplitView splitView = (SplitView)d;

        if (e.OldValue is DependencyObject oldPane)
        {
            splitView.RemoveLogicalChild(oldPane);
        }

        if (e.NewValue is DependencyObject newPane)
        {
            splitView.AddLogicalChild(newPane);
        }
    }

    private static void OnLayoutPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((SplitView)d).Refresh();
    }

    private static void OnIsPaneEmptyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        SplitView splitView = (SplitView)d;

        splitView.CloseWhenEmptyAndUnpinned();
        splitView.Refresh();
    }

    private static void OnIsPanePinnedChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        SplitView splitView = (SplitView)d;

        splitView.CloseWhenEmptyAndUnpinned();
        splitView.Refresh();
    }

    // --- Behavior ------------------------------------------------------------

    private void ClosePane()
    {
        // SetCurrentValue (not SetValue): keeps a two-way binding alive.
        SetCurrentValue(IsPaneOpenProperty, false);
    }

    // "Unpinned + nothing to show = closed." Evaluated only when emptiness or
    // pinning changes, so opening an empty pane on purpose is still possible.
    private void CloseWhenEmptyAndUnpinned()
    {
        if (IsPaneEmpty && !IsPanePinned)
        {
            SetCurrentValue(IsPaneOpenProperty, false);
        }
    }

    private void Refresh()
    {
        UpdateDisplayMode();
        UpdatePaneLayout();
    }

    private void UpdateDisplayMode()
    {
        double width = ActualWidth;

        // The first layout pass hasn't been completed yet,
        // so there are no reliable measurements.
        if (width <= 0)
        {
            return;
        }

        bool isBelowBreakpoint =
            !double.IsNaN(OverlayBreakpoint) && width < OverlayBreakpoint;

        bool isTooNarrowForInline =
            width < Math.Max(0, MinContentLength) + Math.Max(0, MinPaneLength);

        // SetCurrentValue (not SetValue): preserves a OneWayToSource binding.
        SetCurrentValue(
            IsPaneOverlayProperty,
            isBelowBreakpoint || isTooNarrowForInline
        );
    }

    private void UpdatePaneLayout()
    {
        bool isVisible = IsPaneOverlay
            ? IsPaneOpen && !IsPaneEmpty
            : IsPaneOpen || IsPanePinned;

        if (IsPaneVisible != isVisible)
        {
            SetValue(IsPaneVisiblePropertyKey, isVisible);
        }

        if (
            _layoutRoot is null
            || _contentHost is null
            || _paneHost is null
            || _resizeThumb is null
            || _layoutRoot.ColumnDefinitions.Count != 3
        )
        {
            return;
        }

        bool isInline = isVisible && !IsPaneOverlay;
        bool isPaneLeading = PanePlacement == SplitViewPanePlacement.Left;

        // Columns: [0] [1 = resize handle] [2]. The pane takes the outer
        // column on its side; the content takes the opposite one.
        int paneColumn = isPaneLeading ? 0 : 2;
        int contentColumn = isPaneLeading ? 2 : 0;

        ColumnDefinitionCollection columns = _layoutRoot.ColumnDefinitions;

        columns[contentColumn].Width = new GridLength(1, GridUnitType.Star);
        columns[contentColumn].MinWidth = isInline
            ? Math.Max(0, MinContentLength)
            : 0;

        columns[1].Width = GridLength.Auto;

        columns[paneColumn].MinWidth = 0;
        columns[paneColumn].Width = isInline
            ? new GridLength(GetInlinePaneLength())
            : new GridLength(0);

        Grid.SetColumn(_contentHost, contentColumn);
        Grid.SetColumn(_resizeThumb, 1);

        _resizeThumb.Visibility =
            isInline && CanResizePane
                ? Visibility.Visible
                : Visibility.Collapsed;

        if (_scrim is not null)
        {
            Grid.SetColumn(_scrim, 0);
            Grid.SetColumnSpan(_scrim, 3);

            _scrim.Visibility =
                isVisible && IsPaneOverlay
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        if (IsPaneOverlay)
        {
            // Floats above the content, hugging its edge.
            Grid.SetColumn(_paneHost, 0);
            Grid.SetColumnSpan(_paneHost, 3);
            Panel.SetZIndex(_paneHost, 1);

            _paneHost.HorizontalAlignment = isPaneLeading
                ? HorizontalAlignment.Left
                : HorizontalAlignment.Right;
            _paneHost.Width = GetOverlayPaneLength();
        }
        else
        {
            Grid.SetColumn(_paneHost, paneColumn);
            Grid.SetColumnSpan(_paneHost, 1);
            Panel.SetZIndex(_paneHost, 0);

            _paneHost.HorizontalAlignment = HorizontalAlignment.Stretch;
            _paneHost.ClearValue(WidthProperty);
        }

        _paneHost.Visibility = isVisible
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private bool CanResizePane =>
        double.IsNaN(MaxPaneLength) || MaxPaneLength > MinPaneLength;

    private double GetHandleLength()
    {
        if (_resizeThumb is null)
        {
            return 0;
        }

        return double.IsNaN(_resizeThumb.Width)
            ? _resizeThumb.ActualWidth
            : _resizeThumb.Width;
    }

    private double ClampInlinePaneLength(double length)
    {
        double min = Math.Max(0, MinPaneLength);

        double max = double.IsNaN(MaxPaneLength)
            ? double.PositiveInfinity
            : Math.Max(min, MaxPaneLength);

        // Never take the room that must stay with the content.
        double room =
            ActualWidth - Math.Max(0, MinContentLength) - GetHandleLength();

        max = Math.Min(max, Math.Max(min, room));

        return Math.Clamp(length, min, max);
    }

    private double GetInlinePaneLength()
    {
        double requested =
            double.IsNaN(PaneLength) || PaneLength <= 0
                ? MinPaneLength
                : PaneLength;

        return ClampInlinePaneLength(requested);
    }

    private double GetOverlayPaneLength()
    {
        double length =
            double.IsNaN(OverlayPaneLength) || OverlayPaneLength <= 0
                ? GetInlinePaneLength()
                : OverlayPaneLength;

        return ActualWidth > 0 ? Math.Min(length, ActualWidth) : length;
    }

    private void OnResizeThumbDragDelta(object sender, DragDeltaEventArgs e)
    {
        // Dragging toward the content grows the pane.
        double delta =
            PanePlacement == SplitViewPanePlacement.Right
                ? -e.HorizontalChange
                : e.HorizontalChange;

        SetCurrentValue(
            PaneLengthProperty,
            ClampInlinePaneLength(GetInlinePaneLength() + delta)
        );
    }

    private bool IsWithinPane(DependencyObject source)
    {
        DependencyObject? current = source;

        while (current is not null)
        {
            if (ReferenceEquals(current, _paneHost))
            {
                return true;
            }

            current = current is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(current)
                : LogicalTreeHelper.GetParent(current);
        }

        return false;
    }
}

using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Quaply.Ui.Views.Shells;

/// <summary>
/// A page shell that arranges a header, a main content area with a collapsible
/// side pane, and a footer strip.
/// </summary>
///
/// <remarks>
/// <para>
/// The shell only places its slots. It has no knowledge of what fills them
/// and sets no content of its own, so the consumer supplies every slot and
/// decides when the pane opens, pins or closes.
/// </para>
/// <para>
/// <see cref="HeaderContent"/> and <see cref="FooterContent"/> take no space
/// while they are <see langword="null"/>. <see cref="IsPaneOpen"/> and
/// <see cref="IsPanePinned"/> bind two-way by default.
/// <see cref="IsPaneOverlay"/> is reported by the template (the pane switches
/// to an overlay when the width is small), so bind it one-way-to-source. The
/// inherited <see cref="Control.Padding"/> is the outer spacing of the whole
/// template; the default style sets it.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;shells:SplitScaffoldShell IsPaneOpen="{Binding IsDetailOpen}"&gt;
///   &lt;shells:SplitScaffoldShell.HeaderContent&gt;
///     &lt;TextBlock Text="{Binding HeaderText}" /&gt;
///   &lt;/shells:SplitScaffoldShell.HeaderContent&gt;
///
///   &lt;shells:SplitScaffoldShell.Content&gt;
///     &lt;ListView ItemsSource="{Binding Items}" /&gt;
///   &lt;/shells:SplitScaffoldShell.Content&gt;
///
///   &lt;shells:SplitScaffoldShell.PaneContent&gt;
///     &lt;ContentPresenter Content="{Binding SelectedItem}" /&gt;
///   &lt;/shells:SplitScaffoldShell.PaneContent&gt;
/// &lt;/shells:SplitScaffoldShell&gt;
/// </code>
/// </remarks>
[ContentProperty(nameof(Content))]
public class SplitScaffoldShell : Control
{
    static SplitScaffoldShell()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SplitScaffoldShell),
            new FrameworkPropertyMetadata(typeof(SplitScaffoldShell))
        );
    }

    /// <summary>
    /// Identifies the <see cref="HeaderContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HeaderContentProperty =
        DependencyProperty.Register(
            nameof(HeaderContent),
            typeof(object),
            typeof(SplitScaffoldShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="Content"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ContentProperty =
        DependencyProperty.Register(
            nameof(Content),
            typeof(object),
            typeof(SplitScaffoldShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="PaneContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PaneContentProperty =
        DependencyProperty.Register(
            nameof(PaneContent),
            typeof(object),
            typeof(SplitScaffoldShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="FooterContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty FooterContentProperty =
        DependencyProperty.Register(
            nameof(FooterContent),
            typeof(object),
            typeof(SplitScaffoldShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="IsPaneOpen"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsPaneOpenProperty =
        DependencyProperty.Register(
            nameof(IsPaneOpen),
            typeof(bool),
            typeof(SplitScaffoldShell),
            new FrameworkPropertyMetadata(
                false,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
            )
        );

    /// <summary>
    /// Identifies the <see cref="IsPanePinned"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsPanePinnedProperty =
        DependencyProperty.Register(
            nameof(IsPanePinned),
            typeof(bool),
            typeof(SplitScaffoldShell),
            new FrameworkPropertyMetadata(
                false,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
            )
        );

    /// <summary>
    /// Identifies the <see cref="IsPaneEmpty"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsPaneEmptyProperty =
        DependencyProperty.Register(
            nameof(IsPaneEmpty),
            typeof(bool),
            typeof(SplitScaffoldShell),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="IsPaneOverlay"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsPaneOverlayProperty =
        DependencyProperty.Register(
            nameof(IsPaneOverlay),
            typeof(bool),
            typeof(SplitScaffoldShell),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="OverlayBreakpoint"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty OverlayBreakpointProperty =
        DependencyProperty.Register(
            nameof(OverlayBreakpoint),
            typeof(double),
            typeof(SplitScaffoldShell),
            new PropertyMetadata(double.NaN)
        );

    /// <summary>
    /// Identifies the <see cref="OverlayPaneLength"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty OverlayPaneLengthProperty =
        DependencyProperty.Register(
            nameof(OverlayPaneLength),
            typeof(double),
            typeof(SplitScaffoldShell),
            new PropertyMetadata(double.NaN)
        );

    /// <summary>
    /// Gets or sets the content shown above the main area. The default is
    /// <see langword="null"/>, which takes no space.
    /// </summary>
    public object? HeaderContent
    {
        get => GetValue(HeaderContentProperty);
        set => SetValue(HeaderContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the main content, shown next to the side pane. The default
    /// is <see langword="null"/>.
    /// </summary>
    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the content of the side pane. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? PaneContent
    {
        get => GetValue(PaneContentProperty);
        set => SetValue(PaneContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown below the main area. The default is
    /// <see langword="null"/>, which takes no space.
    /// </summary>
    public object? FooterContent
    {
        get => GetValue(FooterContentProperty);
        set => SetValue(FooterContentProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the side pane is open. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool IsPaneOpen
    {
        get => (bool)GetValue(IsPaneOpenProperty);
        set => SetValue(IsPaneOpenProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the side pane stays open when it loses focus. The
    /// default is <see langword="false"/>.
    /// </summary>
    public bool IsPanePinned
    {
        get => (bool)GetValue(IsPanePinnedProperty);
        set => SetValue(IsPanePinnedProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the side pane has nothing to show. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool IsPaneEmpty
    {
        get => (bool)GetValue(IsPaneEmptyProperty);
        set => SetValue(IsPaneEmptyProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the side pane is drawn over the content instead of
    /// beside it. The template reports this value. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool IsPaneOverlay
    {
        get => (bool)GetValue(IsPaneOverlayProperty);
        set => SetValue(IsPaneOverlayProperty, value);
    }

    /// <summary>
    /// Gets or sets the shell width below which the side pane becomes an
    /// overlay. The default style uses the preview overlay breakpoint.
    /// </summary>
    public double OverlayBreakpoint
    {
        get => (double)GetValue(OverlayBreakpointProperty);
        set => SetValue(OverlayBreakpointProperty, value);
    }

    /// <summary>
    /// Gets or sets the overlay side pane width. The default style uses the
    /// preview overlay width.
    /// </summary>
    public double OverlayPaneLength
    {
        get => (double)GetValue(OverlayPaneLengthProperty);
        set => SetValue(OverlayPaneLengthProperty, value);
    }
}

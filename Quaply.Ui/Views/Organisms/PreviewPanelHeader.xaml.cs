using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Quaply.Ui.Views.Organisms;

/// <summary>
/// A presentational organism that displays a title with a toggleable pin
/// button and a close button.
/// </summary>
///
/// <remarks>
/// <para>
/// The control holds no pin or close logic. What happens on click is decided
/// by the bound <see cref="PinCommand"/> and <see cref="CloseCommand"/>, and
/// each button is enabled according to that command's <c>CanExecute</c>.
/// </para>
/// <para>
/// <see cref="IsPinned"/> only changes which icon and tooltip the pin
/// button shows; the control never toggles it by itself.
/// <see cref="PinVisibility"/> is independent of <see cref="IsPinned"/>.
/// The title is empty and all tooltips are <see langword="null"/> by
/// default, so nothing is displayed until the consumer sets them.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;organisms:PreviewPanelHeader
///   Title="Summary"
///   CloseCommand="{Binding CloseCommand}"
///   CloseToolTip="Close"
///   IsPinned="{Binding IsPinned}"
///   PinCommand="{Binding TogglePinCommand}"
///   PinnedToolTip="Unpin"
///   UnpinnedToolTip="Pin"
/// /&gt;
/// </code>
/// </remarks>
public class PreviewPanelHeader : Control
{
    static PreviewPanelHeader()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(PreviewPanelHeader),
            new FrameworkPropertyMetadata(typeof(PreviewPanelHeader))
        );
    }

    /// <summary>
    /// Identifies the <see cref="Title"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(
            nameof(Title),
            typeof(string),
            typeof(PreviewPanelHeader),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="IsPinned"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsPinnedProperty =
        DependencyProperty.Register(
            nameof(IsPinned),
            typeof(bool),
            typeof(PreviewPanelHeader),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="PinCommand"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PinCommandProperty =
        DependencyProperty.Register(
            nameof(PinCommand),
            typeof(ICommand),
            typeof(PreviewPanelHeader),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="PinnedToolTip"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PinnedToolTipProperty =
        DependencyProperty.Register(
            nameof(PinnedToolTip),
            typeof(object),
            typeof(PreviewPanelHeader),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="UnpinnedToolTip"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty UnpinnedToolTipProperty =
        DependencyProperty.Register(
            nameof(UnpinnedToolTip),
            typeof(object),
            typeof(PreviewPanelHeader),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="PinVisibility"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PinVisibilityProperty =
        DependencyProperty.Register(
            nameof(PinVisibility),
            typeof(Visibility),
            typeof(PreviewPanelHeader),
            new PropertyMetadata(Visibility.Visible)
        );

    /// <summary>
    /// Identifies the <see cref="CloseCommand"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CloseCommandProperty =
        DependencyProperty.Register(
            nameof(CloseCommand),
            typeof(ICommand),
            typeof(PreviewPanelHeader),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="CloseToolTip"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CloseToolTipProperty =
        DependencyProperty.Register(
            nameof(CloseToolTip),
            typeof(object),
            typeof(PreviewPanelHeader),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Gets or sets the text displayed as the title. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the pin button shows its pinned state. The
    /// default is <see langword="false"/>.
    /// </summary>
    public bool IsPinned
    {
        get => (bool)GetValue(IsPinnedProperty);
        set => SetValue(IsPinnedProperty, value);
    }

    /// <summary>
    /// Gets or sets the command invoked when the pin button is clicked. The
    /// default is <see langword="null"/>.
    /// </summary>
    public ICommand? PinCommand
    {
        get => (ICommand?)GetValue(PinCommandProperty);
        set => SetValue(PinCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the tooltip content of the pin button while
    /// <see cref="IsPinned"/> is <see langword="true"/>. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? PinnedToolTip
    {
        get => GetValue(PinnedToolTipProperty);
        set => SetValue(PinnedToolTipProperty, value);
    }

    /// <summary>
    /// Gets or sets the tooltip content of the pin button while
    /// <see cref="IsPinned"/> is <see langword="false"/>. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? UnpinnedToolTip
    {
        get => GetValue(UnpinnedToolTipProperty);
        set => SetValue(UnpinnedToolTipProperty, value);
    }

    /// <summary>
    /// Gets or sets the visibility of the pin button. The default is
    /// <see cref="Visibility.Visible"/>.
    /// </summary>
    public Visibility PinVisibility
    {
        get => (Visibility)GetValue(PinVisibilityProperty);
        set => SetValue(PinVisibilityProperty, value);
    }

    /// <summary>
    /// Gets or sets the command invoked when the close button is clicked.
    /// The default is <see langword="null"/>.
    /// </summary>
    public ICommand? CloseCommand
    {
        get => (ICommand?)GetValue(CloseCommandProperty);
        set => SetValue(CloseCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the tooltip content of the close button. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? CloseToolTip
    {
        get => GetValue(CloseToolTipProperty);
        set => SetValue(CloseToolTipProperty, value);
    }
}

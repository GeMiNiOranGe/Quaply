using System.Windows;
using System.Windows.Controls;

namespace Quaply.Ui.Views.Shells;

/// <summary>
/// A presentational template that displays a header, a body and a footer
/// stacked vertically inside a card.
/// </summary>
///
/// <remarks>
/// <para>
/// The control does not scroll its body, does not decide when the body is
/// empty and does not supply any content. The consumer wraps the body in a
/// scrolling container when needed and chooses what to show in each slot.
/// </para>
/// <para>
/// <see cref="HeaderContent"/> and <see cref="FooterContent"/> are collapsed
/// when they are <see langword="null"/>, while the body is always displayed.
/// <see cref="FooterVisibility"/> is independent of the footer content and
/// applies to the whole footer, including its separator line and padding;
/// the footer is displayed only when it has content and
/// <see cref="FooterVisibility"/> is <see cref="Visibility.Visible"/>.
/// <see cref="IsElevated"/> only changes the shadow and the background. All
/// content properties are empty by default.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;shells:PanelShell IsElevated="{Binding IsFloating}"&gt;
///   &lt;shells:PanelShell.HeaderContent&gt;
///     &lt;local:HeaderControl /&gt;
///   &lt;/shells:PanelShell.HeaderContent&gt;
///
///   &lt;shells:PanelShell.BodyContent&gt;
///     &lt;ScrollViewer&gt;
///       &lt;local:BodyControl /&gt;
///     &lt;/ScrollViewer&gt;
///   &lt;/shells:PanelShell.BodyContent&gt;
///
///   &lt;shells:PanelShell.FooterContent&gt;
///     &lt;local:FooterControl /&gt;
///   &lt;/shells:PanelShell.FooterContent&gt;
/// &lt;/shells:PanelShell&gt;
/// </code>
/// </remarks>
public class PanelShell : Control
{
    static PanelShell()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(PanelShell),
            new FrameworkPropertyMetadata(typeof(PanelShell))
        );
    }

    /// <summary>
    /// Identifies the <see cref="HeaderContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HeaderContentProperty =
        DependencyProperty.Register(
            nameof(HeaderContent),
            typeof(object),
            typeof(PanelShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="HeaderPadding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HeaderPaddingProperty =
        DependencyProperty.Register(
            nameof(HeaderPadding),
            typeof(Thickness),
            typeof(PanelShell),
            new PropertyMetadata(new Thickness(0))
        );

    /// <summary>
    /// Identifies the <see cref="BodyContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BodyContentProperty =
        DependencyProperty.Register(
            nameof(BodyContent),
            typeof(object),
            typeof(PanelShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="FooterContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty FooterContentProperty =
        DependencyProperty.Register(
            nameof(FooterContent),
            typeof(object),
            typeof(PanelShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="FooterPadding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty FooterPaddingProperty =
        DependencyProperty.Register(
            nameof(FooterPadding),
            typeof(Thickness),
            typeof(PanelShell),
            new PropertyMetadata(new Thickness(0))
        );

    /// <summary>
    /// <summary>
    /// Identifies the <see cref="FooterVisibility"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty FooterVisibilityProperty =
        DependencyProperty.Register(
            nameof(FooterVisibility),
            typeof(Visibility),
            typeof(PanelShell),
            new PropertyMetadata(Visibility.Visible)
        );

    /// <summary>
    /// Identifies the <see cref="IsElevated"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsElevatedProperty =
        DependencyProperty.Register(
            nameof(IsElevated),
            typeof(bool),
            typeof(PanelShell),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Gets or sets the content displayed above the body. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? HeaderContent
    {
        get => GetValue(HeaderContentProperty);
        set => SetValue(HeaderContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the padding around the header content. The default is
    /// <c>new Thickness(0)</c>.
    /// </summary>
    public Thickness HeaderPadding
    {
        get => (Thickness)GetValue(HeaderPaddingProperty);
        set => SetValue(HeaderPaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the content displayed between the header and the footer.
    /// The default is <see langword="null"/>.
    /// </summary>
    public object? BodyContent
    {
        get => GetValue(BodyContentProperty);
        set => SetValue(BodyContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the content displayed below the body. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? FooterContent
    {
        get => GetValue(FooterContentProperty);
        set => SetValue(FooterContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the padding around the footer content. The default is
    /// <c>new Thickness(0)</c>.
    /// </summary>
    public Thickness FooterPadding
    {
        get => (Thickness)GetValue(FooterPaddingProperty);
        set => SetValue(FooterPaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the visibility of the whole footer, including its
    /// separator line and padding. The default is
    /// <see cref="Visibility.Visible"/>.
    /// </summary>
    public Visibility FooterVisibility
    {
        get => (Visibility)GetValue(FooterVisibilityProperty);
        set => SetValue(FooterVisibilityProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the shell is displayed raised above its
    /// surroundings, with a shadow and a distinct background. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool IsElevated
    {
        get => (bool)GetValue(IsElevatedProperty);
        set => SetValue(IsElevatedProperty, value);
    }
}

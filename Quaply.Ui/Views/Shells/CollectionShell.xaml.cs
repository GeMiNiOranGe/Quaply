using System.Windows;
using System.Windows.Controls;

namespace Quaply.Ui.Views.Shells;

/// <summary>
/// A presentational template that displays a header, a switchable body and
/// a footer stacked vertically.
/// </summary>
///
/// <remarks>
/// <para>
/// The control does not decide when it is empty and does not supply any
/// items. The consumer sets <see cref="HasItems"/> and provides the content
/// for each view mode.
/// </para>
/// <para>
/// <see cref="HeaderContent"/> and <see cref="FooterContent"/> are collapsed
/// when they are <see langword="null"/>. When <see cref="HasItems"/> is
/// <see langword="false"/>, <see cref="EmptyContent"/> replaces the body
/// in every view mode. Changing <see cref="ViewMode"/> swaps the template, so
/// only the content of the active mode is part of the visual tree. All
/// content properties are empty by default.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;shells:CollectionShell
///   ViewMode="{Binding CurrentViewMode}"
///   HasItems="{Binding HasVisibleItems}"
/// &gt;
///   &lt;shells:CollectionShell.HeaderContent&gt;
///     &lt;ContentControl Content="{Binding SortOptions}" /&gt;
///   &lt;/shells:CollectionShell.HeaderContent&gt;
///
///   &lt;shells:CollectionShell.TableContent&gt;
///     &lt;DataGrid ItemsSource="{Binding Items}" /&gt;
///   &lt;/shells:CollectionShell.TableContent&gt;
///
///   &lt;shells:CollectionShell.CardContent&gt;
///     &lt;ItemsControl ItemsSource="{Binding Items}" /&gt;
///   &lt;/shells:CollectionShell.CardContent&gt;
/// &lt;/shells:CollectionShell&gt;
/// </code>
/// </remarks>
public class CollectionShell : Control
{
    static CollectionShell()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(CollectionShell),
            new FrameworkPropertyMetadata(typeof(CollectionShell))
        );
    }

    /// <summary>
    /// Identifies the <see cref="HeaderContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HeaderContentProperty =
        DependencyProperty.Register(
            nameof(HeaderContent),
            typeof(object),
            typeof(CollectionShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="FooterContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty FooterContentProperty =
        DependencyProperty.Register(
            nameof(FooterContent),
            typeof(object),
            typeof(CollectionShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="TableContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TableContentProperty =
        DependencyProperty.Register(
            nameof(TableContent),
            typeof(object),
            typeof(CollectionShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="CardContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CardContentProperty =
        DependencyProperty.Register(
            nameof(CardContent),
            typeof(object),
            typeof(CollectionShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="EmptyContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty EmptyContentProperty =
        DependencyProperty.Register(
            nameof(EmptyContent),
            typeof(object),
            typeof(CollectionShell),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="FooterPadding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty FooterPaddingProperty =
        DependencyProperty.Register(
            nameof(FooterPadding),
            typeof(Thickness),
            typeof(CollectionShell),
            new PropertyMetadata(new Thickness(0))
        );

    /// <summary>
    /// Identifies the <see cref="HasItems"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HasItemsProperty =
        DependencyProperty.Register(
            nameof(HasItems),
            typeof(bool),
            typeof(CollectionShell),
            new PropertyMetadata(true)
        );

    /// <summary>
    /// Identifies the <see cref="ViewMode"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ViewModeProperty =
        DependencyProperty.Register(
            nameof(ViewMode),
            typeof(CollectionShellViewMode),
            typeof(CollectionShell),
            new PropertyMetadata(CollectionShellViewMode.Table)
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
    /// Gets or sets the content displayed below the body. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? FooterContent
    {
        get => GetValue(FooterContentProperty);
        set => SetValue(FooterContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the body content displayed when
    /// <see cref="ViewMode"/> is <see cref="CollectionShellViewMode.Table"/>.
    /// The default is <see langword="null"/>.
    /// </summary>
    public object? TableContent
    {
        get => GetValue(TableContentProperty);
        set => SetValue(TableContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the body content displayed when
    /// <see cref="ViewMode"/> is <see cref="CollectionShellViewMode.Card"/>.
    /// The default is <see langword="null"/>.
    /// </summary>
    public object? CardContent
    {
        get => GetValue(CardContentProperty);
        set => SetValue(CardContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the content displayed in place of the body when
    /// <see cref="HasItems"/> is <see langword="false"/>.
    /// </summary>
    public object? EmptyContent
    {
        get => GetValue(EmptyContentProperty);
        set => SetValue(EmptyContentProperty, value);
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
    /// Gets or sets whether the body is displayed. When
    /// <see langword="false"/>, <see cref="EmptyContent"/> is displayed
    /// instead. The default is <see langword="true"/>.
    /// </summary>
    public bool HasItems
    {
        get => (bool)GetValue(HasItemsProperty);
        set => SetValue(HasItemsProperty, value);
    }

    /// <summary>
    /// Gets or sets how the body content is laid out. The default is
    /// <see cref="CollectionShellViewMode.Table"/>.
    /// </summary>
    public CollectionShellViewMode ViewMode
    {
        get => (CollectionShellViewMode)GetValue(ViewModeProperty);
        set => SetValue(ViewModeProperty, value);
    }
}

using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays back and forward buttons next to a
/// breadcrumb.
/// </summary>
///
/// <remarks>
/// <para>
/// The control contains no navigation logic. What each button does, and
/// whether it can run, is decided by the supplied commands'
/// <c>CanExecute</c>.
/// </para>
/// <para>
/// Each button is disabled while its command is <see langword="null"/>.
/// </para>
/// <para>
/// The last breadcrumb item represents the current location and cannot be
/// clicked. <see cref="BreadcrumbItemCommand"/> may also be invoked once
/// with a <see langword="null"/> parameter, so it must ignore null.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:PageNavigationBar
///   BreadcrumbItemCommand="{Binding GoToItemCommand}"
///   BreadcrumbItemTemplate="{StaticResource PathItemTemplate}"
///   BreadcrumbItemsSource="{Binding PathItems}"
///   GoBackCommand="{Binding GoToPreviousCommand}"
///   GoBackToolTip="{Binding PreviousText}"
///   GoForwardCommand="{Binding GoToNextCommand}"
///   GoForwardToolTip="{Binding NextText}"
/// /&gt;
/// </code>
/// </remarks>
public class PageNavigationBar : Control
{
    static PageNavigationBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(PageNavigationBar),
            new FrameworkPropertyMetadata(typeof(PageNavigationBar))
        );
    }

    /// <summary>
    /// Identifies the <see cref="GoBackCommand"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty GoBackCommandProperty =
        DependencyProperty.Register(
            nameof(GoBackCommand),
            typeof(ICommand),
            typeof(PageNavigationBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="GoBackToolTip"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty GoBackToolTipProperty =
        DependencyProperty.Register(
            nameof(GoBackToolTip),
            typeof(object),
            typeof(PageNavigationBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="GoForwardCommand"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty GoForwardCommandProperty =
        DependencyProperty.Register(
            nameof(GoForwardCommand),
            typeof(ICommand),
            typeof(PageNavigationBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="GoForwardToolTip"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty GoForwardToolTipProperty =
        DependencyProperty.Register(
            nameof(GoForwardToolTip),
            typeof(object),
            typeof(PageNavigationBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="BreadcrumbItemsSource"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BreadcrumbItemsSourceProperty =
        DependencyProperty.Register(
            nameof(BreadcrumbItemsSource),
            typeof(IEnumerable),
            typeof(PageNavigationBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="BreadcrumbItemTemplate"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BreadcrumbItemTemplateProperty =
        DependencyProperty.Register(
            nameof(BreadcrumbItemTemplate),
            typeof(DataTemplate),
            typeof(PageNavigationBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="BreadcrumbItemCommand"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BreadcrumbItemCommandProperty =
        DependencyProperty.Register(
            nameof(BreadcrumbItemCommand),
            typeof(ICommand),
            typeof(PageNavigationBar),
            new PropertyMetadata(null)
        );

    // --- GoBackCommand ---

    /// <summary>
    /// Gets or sets the command executed by the back button. The default is
    /// <see langword="null"/>, which disables the button.
    /// </summary>
    public ICommand? GoBackCommand
    {
        get => (ICommand?)GetValue(GoBackCommandProperty);
        set => SetValue(GoBackCommandProperty, value);
    }

    // --- GoBackToolTip ---

    /// <summary>
    /// Gets or sets the tooltip of the back button. The default is
    /// <see langword="null"/>, which shows no tooltip.
    /// </summary>
    public object? GoBackToolTip
    {
        get => GetValue(GoBackToolTipProperty);
        set => SetValue(GoBackToolTipProperty, value);
    }

    // --- GoForwardCommand ---

    /// <summary>
    /// Gets or sets the command executed by the forward button. The default is
    /// <see langword="null"/>, which disables the button.
    /// </summary>
    public ICommand? GoForwardCommand
    {
        get => (ICommand?)GetValue(GoForwardCommandProperty);
        set => SetValue(GoForwardCommandProperty, value);
    }

    // --- GoForwardToolTip ---

    /// <summary>
    /// Gets or sets the tooltip of the forward button. The default is
    /// <see langword="null"/>, which shows no tooltip.
    /// </summary>
    public object? GoForwardToolTip
    {
        get => GetValue(GoForwardToolTipProperty);
        set => SetValue(GoForwardToolTipProperty, value);
    }

    // --- BreadcrumbItemsSource ---

    /// <summary>
    /// Gets or sets the items displayed in the breadcrumb, ordered from the
    /// first to the current location. The default is <see langword="null"/>,
    /// which shows an empty breadcrumb.
    /// </summary>
    public IEnumerable? BreadcrumbItemsSource
    {
        get => (IEnumerable?)GetValue(BreadcrumbItemsSourceProperty);
        set => SetValue(BreadcrumbItemsSourceProperty, value);
    }

    // --- BreadcrumbItemTemplate ---

    /// <summary>
    /// Gets or sets the template used to display each breadcrumb item. The
    /// default is <see langword="null"/>, which displays each item's text
    /// representation.
    /// </summary>
    public DataTemplate? BreadcrumbItemTemplate
    {
        get => (DataTemplate?)GetValue(BreadcrumbItemTemplateProperty);
        set => SetValue(BreadcrumbItemTemplateProperty, value);
    }

    // --- BreadcrumbItemCommand ---

    /// <summary>
    /// Gets or sets the command executed when a breadcrumb item is clicked,
    /// with the clicked item as its parameter. The default is
    /// <see langword="null"/>.
    /// </summary>
    public ICommand? BreadcrumbItemCommand
    {
        get => (ICommand?)GetValue(BreadcrumbItemCommandProperty);
        set => SetValue(BreadcrumbItemCommandProperty, value);
    }
}

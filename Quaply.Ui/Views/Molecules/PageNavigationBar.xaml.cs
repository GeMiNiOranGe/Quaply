using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DependencyPropertyGenerator;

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
[DependencyProperty<ICommand>(
    "GoBackCommand",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="GoBackCommand"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the command executed by the back button. The default is
        <see langword="null"/>, which disables the button.
        </summary>
        """
)]
[DependencyProperty<object>(
    "GoBackToolTip",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="GoBackToolTip"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the tooltip of the back button. The default is
        <see langword="null"/>, which shows no tooltip.
        </summary>
        """
)]
[DependencyProperty<ICommand>(
    "GoForwardCommand",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="GoForwardCommand"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the command executed by the forward button. The default is
        <see langword="null"/>, which disables the button.
        </summary>
        """
)]
[DependencyProperty<object>(
    "GoForwardToolTip",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="GoForwardToolTip"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the tooltip of the forward button. The default is
        <see langword="null"/>, which shows no tooltip.
        </summary>
        """
)]
[DependencyProperty<IEnumerable>(
    "BreadcrumbItemsSource",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="BreadcrumbItemsSource"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the items displayed in the breadcrumb, ordered from the
        first to the current location. The default is <see langword="null"/>,
        which shows an empty breadcrumb.
        </summary>
        """
)]
[DependencyProperty<DataTemplate>(
    "BreadcrumbItemTemplate",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="BreadcrumbItemTemplate"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the template used to display each breadcrumb item. The
        default is <see langword="null"/>, which displays each item's text
        representation.
        </summary>
        """
)]
[DependencyProperty<ICommand>(
    "BreadcrumbItemCommand",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="BreadcrumbItemCommand"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the command executed when a breadcrumb item is clicked,
        with the clicked item as its parameter. The default is
        <see langword="null"/>.
        </summary>
        """
)]
public partial class PageNavigationBar : Control
{
    static PageNavigationBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(PageNavigationBar),
            new FrameworkPropertyMetadata(typeof(PageNavigationBar))
        );
    }
}

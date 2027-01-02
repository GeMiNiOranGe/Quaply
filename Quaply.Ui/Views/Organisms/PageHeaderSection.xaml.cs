using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DependencyPropertyGenerator;
using Quaply.Ui.Views.Molecules;

namespace Quaply.Ui.Views.Organisms;

/// <summary>
/// Page header block composed of <see cref="TitleBlock"/>, <see cref="PageNavigationBar"/>
/// and a slot for page-specific actions.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only composes <see cref="TitleBlock"/> and
/// <see cref="PageNavigationBar"/>; it contains no logic of its own, and its
/// properties are forwarded to those controls.
/// </para>
/// <para>
/// The control does not set its own <c>DataContext</c>, so bindings declared
/// inside <see cref="Actions"/> resolve against the page view model.
/// Consumers should not set one either, or those bindings will break.
/// </para>
/// <para>
/// The control defines no outer margin. Spacing below the header is the
/// responsibility of the page.
/// </para>
///
/// <para><b>Example</b></para>
/// <code language="xml">
/// &lt;organisms:PageHeaderSection
///   Title="The title"
///   Subtitle="The subtitle."
///   GoBackCommand="{Binding GoBackCommand}"
///   GoBackToolTip="{Binding PreviousText}"
///   GoForwardCommand="{Binding GoForwardCommand}"
///   GoForwardToolTip="{Binding NextText}"
/// &gt;
///   &lt;organisms:PageHeaderSection.Actions&gt;
///     &lt;StackPanel Orientation="Horizontal"&gt;
///       &lt;ui:Button Command="{Binding AddCommand}" Content="Add item" /&gt;
///       &lt;ui:Button Command="{Binding ShowMoreCommand}" Content="More" /&gt;
///     &lt;/StackPanel&gt;
///   &lt;/organisms:PageHeaderSection.Actions&gt;
/// &lt;/organisms:PageHeaderSection&gt;
/// </code>
/// </remarks>
[DependencyProperty<string>(
    "Title",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Title"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the page title. The default is <see cref="string.Empty"/>.
        Forwarded to <see cref="TitleBlock.Title"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "Subtitle",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Subtitle"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the description shown below the title. The default is
        <see cref="string.Empty"/>, which hides it, as does
        <see langword="null"/>. Forwarded to <see cref="TitleBlock.Subtitle"/>.
        </summary>
        """
)]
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
        <see langword="null"/>, which disables the button. Forwarded to
        <see cref="PageNavigationBar.GoBackCommand"/>.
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
        <see langword="null"/>, which disables the button. Forwarded to
        <see cref="PageNavigationBar.GoForwardCommand"/>.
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
        which shows an empty breadcrumb. Forwarded to
        <see cref="PageNavigationBar.BreadcrumbItemsSource"/>.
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
        <see langword="null"/>. The last item represents the current location
        and cannot be clicked. The command may also be invoked once with a
        <see langword="null"/> parameter, so it must ignore null.
        </summary>
        """
)]
[DependencyProperty<object>(
    "Actions",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Actions"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets page-specific content displayed on the right side of the
        navigation row. The default is <see langword="null"/>, which leaves the
        slot empty. This is a single element: to supply several buttons, wrap
        them in a container such as a <c>StackPanel</c>.
        </summary>
        """
)]
public partial class PageHeaderSection : UserControl
{
    public PageHeaderSection()
    {
        InitializeComponent();
    }
}

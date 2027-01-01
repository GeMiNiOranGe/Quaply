using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DependencyPropertyGenerator;

namespace Quaply.Ui.Views.Organisms;

/// <summary>
/// Page header block composed of <see cref="TitleBlock"/>, <see cref="PageNavigationBar"/>
/// and a slot for page-specific actions.
/// </summary>
///
/// <remarks>
/// <list type="bullet">
///   <item>
///   <b>Role:</b> composition only. <see cref="Title"/>, <see cref="Subtitle"/>,
///   <see cref="GoBackCommand"/> and <see cref="GoForwardCommand"/> are forwarded
///   unchanged to the inner molecules; the control contains no logic of its own.
///   </item>
///   <item>
///   <b>Actions slot:</b> business buttons (Trash, Add, ...) are not part of this
///   control. A page supplies them through <see cref="Actions"/>, which is rendered
///   on the right side of the navigation row. Pages that need none leave it unset.
///   </item>
///   <item>
///   <b>Single element:</b> <see cref="Actions"/> accepts one element. To supply
///   several buttons, wrap them in a container such as <c>StackPanel</c>.
///   </item>
///   <item>
///   <b>DataContext:</b> this control does not set its own <c>DataContext</c>, so
///   bindings declared inside <see cref="Actions"/> resolve against the page
///   ViewModel. Consumers should not set one either, or those bindings will break.
///   </item>
///   <item>
///   <b>Layout:</b> the control defines no outer margin. Spacing below the header
///   is the responsibility of the page.
///   </item>
/// </list>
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
        Gets or sets the page title. Forwarded to <see cref="TitleBlock.Title"/>.
        The default is <see cref="string.Empty"/>.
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
        Gets or sets the description shown below the title. Hidden when null
        or empty. Forwarded to <see cref="TitleBlock.Subtitle"/>. The default
        is <see cref="string.Empty"/>.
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
        Gets or sets the command for the Back button. Null disables the button.
        Forwarded to <see cref="PageNavigationBar.GoBackCommand"/>. The default
        is <see langword="null"/>.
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
        Gets or sets the command for the Forward button. Null disables the button.
        Forwarded to <see cref="PageNavigationBar.GoForwardCommand"/>. The default
        is <see langword="null"/>.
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
        <see langword="null"/>.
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
        navigation row, typically a <c>StackPanel</c> of buttons. When unset,
        the slot is empty. The default is <see langword="null"/>.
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

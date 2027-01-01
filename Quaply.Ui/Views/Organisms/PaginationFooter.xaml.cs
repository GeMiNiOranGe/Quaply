using System.Collections;
using System.Windows.Controls;
using System.Windows.Input;
using DependencyPropertyGenerator;
using Quaply.Ui.Views.Molecules;

namespace Quaply.Ui.Views.Organisms;

/// <summary>
/// A presentational organism that displays a summary text on the left and the
/// page size selector with page navigation on the right.
/// </summary>
///
/// <remarks>
/// <para>
/// The control composes <c>AnnotatedText</c>, <c>LabeledComboBox</c> and
/// <c>Pager</c>, and is responsible only for presenting the supplied values. The
/// consumer provides the summary text, the page size options, the selected page
/// size, the page indicator text, the commands executed by the navigation
/// buttons and the tooltips shown on them.
/// </para>
///
/// <para>
/// The control does not calculate pages, slice data or track the current page.
/// Whether a navigation button is enabled is decided entirely by the
/// <c>CanExecute</c> logic of <see cref="PreviousPageCommand"/> and
/// <see cref="NextPageCommand"/>.
/// </para>
///
/// <para>
/// The secondary text is hidden by default. Setting <see cref="SecondaryText"/>
/// does not make it visible automatically; visibility is controlled independently
/// through <see cref="IsSecondaryTextVisible"/>.
/// </para>
///
/// <para>
/// The control does not provide any display text of its own. The navigation
/// tooltips are empty unless the consumer sets <see cref="PreviousPageToolTip"/>
/// and <see cref="NextPageToolTip"/>.
/// </para>
///
/// <para>
/// <see cref="PageSize"/> binds two-way by default, so the size chosen by the
/// user flows back to the consumer without specifying <c>Mode=TwoWay</c>.
/// </para>
///
/// <para>
/// The control does not set its own <c>DataContext</c>, so bindings on its
/// properties resolve against the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;organisms:PaginationFooter
///   Text="{Binding SummaryText}"
///   SecondaryText="{Binding SecondarySummaryText}"
///   IsSecondaryTextVisible="{Binding HasSecondarySummary}"
///   PageSizeLabel="Rows per page"
///   PageSizeOptions="{Binding PageSizeOptions}"
///   PageSize="{Binding SelectedPageSize}"
///   PageIndicatorText="{Binding PageIndicatorText}"
///   PreviousPageCommand="{Binding GoToPreviousPageCommand}"
///   PreviousPageToolTip="Previous page"
///   NextPageCommand="{Binding GoToNextPageCommand}"
///   NextPageToolTip="Next page"
/// /&gt;
/// </code>
/// </remarks>
[AddOwner<string, AnnotatedText>(
    "Text",
    XmlDocumentation = "<inheritdoc cref=\"AnnotatedText.TextProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"AnnotatedText.Text\"/>"
)]
[AddOwner<string, AnnotatedText>(
    "SecondaryText",
    XmlDocumentation = "<inheritdoc cref=\"AnnotatedText.SecondaryTextProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"AnnotatedText.SecondaryText\"/>"
)]
[AddOwner<bool, AnnotatedText>(
    "IsSecondaryTextVisible",
    XmlDocumentation = "<inheritdoc cref=\"AnnotatedText.IsSecondaryTextVisibleProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"AnnotatedText.IsSecondaryTextVisible\"/>"
)]
[DependencyProperty<string>(
    "PageSizeLabel",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PageSizeLabel"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the label displayed beside the page size selector.
        The default is <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<IEnumerable>(
    "PageSizeOptions",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PageSizeOptions"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the collection of page sizes the user can choose from.
        The default is <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "PageSize",
    DefaultBindingMode = DefaultBindingMode.TwoWay,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PageSize"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the currently selected page size. The default is
        <see langword="null"/>, which means no page size is selected.
        </summary>
        """
)]
[DependencyProperty<string>(
    "PageIndicatorText",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PageIndicatorText"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the text displayed beside the navigation buttons, for example
        the current page position. The default is <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<ICommand>(
    "PreviousPageCommand",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PreviousPageCommand"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the command executed when the previous page button is clicked.
        The default is <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "PreviousPageToolTip",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PreviousPageToolTip"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the tooltip shown on the previous page button.
        The default is <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<ICommand>(
    "NextPageCommand",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="NextPageCommand"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the command executed when the next page button is clicked.
        The default is <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "NextPageToolTip",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="NextPageToolTip"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the tooltip shown on the next page button.
        The default is <see cref="string.Empty"/>.
        </summary>
        """
)]
public partial class PaginationFooter : UserControl
{
    public PaginationFooter()
    {
        InitializeComponent();
    }
}

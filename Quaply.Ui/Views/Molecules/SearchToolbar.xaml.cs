using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a search box along with
/// leading, center, and trailing regions in a single row.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only arranges its regions. It holds no searching, filtering,
/// or sorting logic and does not know how many pickers or buttons each
/// region contains.
/// </para>
/// <para>
/// Each region collapses, together with its divider, while its content is
/// <see langword="null"/>. <see cref="SearchText"/> binds two-way by
/// default. All display text is empty by default and must be supplied by the
/// consumer.
/// </para>
/// <para>
/// <see cref="AvailableContentWidth"/> is measured by the default template and
/// reports the width shared by the leading, center, and trailing regions. Content
/// placed in those regions can bind to it. Do not set it directly.
/// </para>
/// <para>
/// The visual structure lives in the default
/// <see cref="ControlTemplate"/> (Themes/Generic.xaml) and can be replaced by
/// the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:SearchToolbar
///   SearchText="{Binding QueryText}"
///   ReferenceWidth="{Binding ActualWidth, ElementName=host}"
/// &gt;
///   &lt;molecules:SearchToolbar.CenterContent&gt;
///     &lt;StackPanel Orientation="Horizontal"&gt;
///       &lt;!--  sort pickers  --&gt;
///     &lt;/StackPanel&gt;
///   &lt;/molecules:SearchToolbar.CenterContent&gt;
/// &lt;/molecules:SearchToolbar&gt;
/// </code>
/// </remarks>
[DependencyProperty<string>(
    "SearchText",
    DefaultValue = "",
    DefaultBindingMode = DefaultBindingMode.TwoWay,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="SearchText"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the text typed into the search box. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "SearchPlaceholderText",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="SearchPlaceholderText"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the hint shown while the search box is empty. The default
        is <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<bool>(
    "IsSearching",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="IsSearching"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets whether the search box shows its busy indicator. The
        default is <see langword="false"/>.
        </summary>
        """
)]
[DependencyProperty<double>(
    "AvailableContentWidth",
    DefaultValue = double.NaN,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="AvailableContentWidth"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the width, in device-independent pixels, available to the
        leading, center and trailing regions. The value is written by the template;
        consumers should only read it. The default is <see cref="double.NaN"/>.
        </summary>
        """
)]
[DependencyProperty<double>(
    "ReferenceWidth",
    DefaultValue = double.NaN,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="ReferenceWidth"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the width, in device-independent pixels, that drives the
        width of the search box. The default is <see cref="double.NaN"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "LeadingContent",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="LeadingContent"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the content shown in the leading region. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "CenterContent",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="CenterContent"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the content shown in the center region. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "TrailingContent",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="TrailingContent"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the content shown in the trailing region. The default is
        <see langword="null"/>.
        </summary>
        """
)]
public partial class SearchToolbar : Control
{
    static SearchToolbar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SearchToolbar),
            new FrameworkPropertyMetadata(typeof(SearchToolbar))
        );
    }
}

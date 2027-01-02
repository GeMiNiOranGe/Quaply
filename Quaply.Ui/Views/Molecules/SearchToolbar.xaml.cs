using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A control that displays a search box along with leading, center, and
/// trailing regions in a single row.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only arranges its regions. It holds no searching, filtering,
/// or sorting logic and does not know how many pickers or buttons each
/// region contains.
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
        <see cref="string.Empty"/>. The property binds two-way by default.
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
        leading, center and trailing regions. The default is
        <see cref="double.NaN"/>. The template writes it, so do not set it
        directly; content placed in the regions can bind to it.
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
        <see langword="null"/>, which collapses the region together with its
        divider.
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
        <see langword="null"/>, which collapses the region together with its
        divider.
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
        <see langword="null"/>, which collapses the region together with its
        divider.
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

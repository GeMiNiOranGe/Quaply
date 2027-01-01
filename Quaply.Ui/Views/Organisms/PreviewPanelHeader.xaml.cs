using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DependencyPropertyGenerator;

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
        Gets or sets the text displayed as the title. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<bool>(
    "IsPinned",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="IsPinned"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets whether the pin button shows its pinned state. The default
        is <see langword="false"/>.
        </summary>
        """
)]
[DependencyProperty<ICommand>(
    "PinCommand",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PinCommand"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the command invoked when the pin button is clicked. The
        default is <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "PinnedToolTip",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PinnedToolTip"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the tooltip content of the pin button while
        <see cref="IsPinned"/> is <see langword="true"/>. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "UnpinnedToolTip",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="UnpinnedToolTip"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the tooltip content of the pin button while
        <see cref="IsPinned"/> is <see langword="false"/>. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<Visibility>(
    "PinVisibility",
    DefaultValue = Visibility.Visible,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PinVisibility"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the visibility of the pin button. The default is
        <see cref="Visibility.Visible"/>.
        </summary>
        """
)]
[DependencyProperty<ICommand>(
    "CloseCommand",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="CloseCommand"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the command invoked when the close button is clicked.
        The default is <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "CloseToolTip",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="CloseToolTip"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the tooltip content of the close button. The default is
        <see langword="null"/>.
        </summary>
        """
)]
public partial class PreviewPanelHeader : Control
{
    static PreviewPanelHeader()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(PreviewPanelHeader),
            new FrameworkPropertyMetadata(typeof(PreviewPanelHeader))
        );
    }
}

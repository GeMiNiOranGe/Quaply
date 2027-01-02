using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using DependencyPropertyGenerator;
using Quaply.Ui.Views.Atoms;

namespace Quaply.Ui.Views.Shells;

/// <summary>
/// A control that arranges a header, a main content area with a collapsible
/// side pane, and a footer strip.
/// </summary>
///
/// <remarks>
/// <para>
/// The shell only places its slots. It has no knowledge of what fills them
/// and sets no content of its own, so the consumer supplies every slot and
/// decides when the pane opens, pins or closes.
/// </para>
/// <para>
/// The inherited <see cref="Control.Padding"/> is the outer spacing of the
/// whole template; the default style sets it.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;shells:SplitScaffoldShell IsPaneOpen="{Binding IsDetailOpen, Mode=TwoWay}"&gt;
///   &lt;shells:SplitScaffoldShell.HeaderContent&gt;
///     &lt;TextBlock Text="{Binding HeaderText}" /&gt;
///   &lt;/shells:SplitScaffoldShell.HeaderContent&gt;
///
///   &lt;shells:SplitScaffoldShell.Content&gt;
///     &lt;ListView ItemsSource="{Binding Items}" /&gt;
///   &lt;/shells:SplitScaffoldShell.Content&gt;
///
///   &lt;shells:SplitScaffoldShell.PaneContent&gt;
///     &lt;ContentPresenter Content="{Binding SelectedItem}" /&gt;
///   &lt;/shells:SplitScaffoldShell.PaneContent&gt;
/// &lt;/shells:SplitScaffoldShell&gt;
/// </code>
/// </remarks>
[ContentProperty(nameof(Content))]
// The content slot declarations.
[DependencyProperty<object>(
    "HeaderContent",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="HeaderContent"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the content shown above the main area. The default is
        <see langword="null"/>, which takes no space.
        </summary>
        """
)]
[AddOwner<object, SplitView>(
    "Content",
    XmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.ContentProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.Content\"/>"
)]
[AddOwner<object, SplitView>(
    "PaneContent",
    XmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.PaneContentProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.PaneContent\"/>"
)]
[DependencyProperty<object>(
    "FooterContent",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="FooterContent"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the content shown below the main area. The default is
        <see langword="null"/>, which takes no space.
        </summary>
        """
)]
// Other properties.
[AddOwner<bool, SplitView>(
    "IsPaneEmpty",
    XmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.IsPaneEmptyProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.IsPaneEmpty\"/>"
)]
[AddOwner<bool, SplitView>(
    "IsPaneOpen",
    XmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.IsPaneOpenProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.IsPaneOpen\"/>"
)]
[AddOwner<bool, SplitView>(
    "IsPaneOverlay",
    XmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.IsPaneOverlayProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.IsPaneOverlay\"/>"
)]
[AddOwner<bool, SplitView>(
    "IsPanePinned",
    XmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.IsPanePinnedProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.IsPanePinned\"/>"
)]
[AddOwner<double, SplitView>(
    "OverlayBreakpoint",
    XmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.OverlayBreakpointProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.OverlayBreakpoint\"/>"
)]
[AddOwner<double, SplitView>(
    "OverlayPaneLength",
    XmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.OverlayPaneLengthProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Quaply.Ui.Views.Atoms.SplitView.OverlayPaneLength\"/>"
)]
public partial class SplitScaffoldShell : Control
{
    static SplitScaffoldShell()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SplitScaffoldShell),
            new FrameworkPropertyMetadata(typeof(SplitScaffoldShell))
        );
    }
}

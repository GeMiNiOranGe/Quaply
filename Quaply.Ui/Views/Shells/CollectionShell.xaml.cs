using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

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
[DependencyProperty<object>(
    "HeaderContent",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="HeaderContent"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the content displayed above the body. The default is
        <see langword="null"/>.
        </summary>
        """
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
        Gets or sets the content displayed below the body. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "TableContent",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="TableContent"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the body content displayed when <see cref="ViewMode"/> is
        <see cref="CollectionShellViewMode.Table"/>. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "CardContent",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="CardContent"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the body content displayed when <see cref="ViewMode"/> is
        <see cref="CollectionShellViewMode.Card"/>. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<object>(
    "EmptyContent",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="EmptyContent"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the content displayed in place of the body when
        <see cref="HasItems"/> is <see langword="false"/>. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<Thickness>(
    "FooterPadding",
    DefaultValueExpression = "new global::System.Windows.Thickness(0)",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="FooterPadding"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the padding around the footer content. The default is
        <c>new Thickness(0)</c>.
        </summary>
        """
)]
[DependencyProperty<bool>(
    "HasItems",
    DefaultValue = true,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="HasItems"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets whether the body is displayed. When
        <see langword="false"/>, <see cref="EmptyContent"/> is displayed
        instead. The default is <see langword="true"/>.
        </summary>
        """
)]
[DependencyProperty<CollectionShellViewMode>(
    "ViewMode",
    DefaultValue = CollectionShellViewMode.Table,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="ViewMode"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets how the body content is laid out. The default is
        <see cref="CollectionShellViewMode.Table"/>.
        </summary>
        """
)]
public partial class CollectionShell : Control
{
    static CollectionShell()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(CollectionShell),
            new FrameworkPropertyMetadata(typeof(CollectionShell))
        );
    }
}

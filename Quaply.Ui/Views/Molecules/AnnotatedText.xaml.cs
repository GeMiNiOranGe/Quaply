using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a primary text and an optional secondary text.
/// </summary>
///
/// <remarks>
/// <para>
/// The secondary text is hidden by default. Setting <see cref="SecondaryText"/>
/// does not make it visible automatically; visibility is controlled independently
/// through <see cref="IsSecondaryTextVisible"/>.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code language="xml">
/// &lt;molecules:AnnotatedText
///   Text="{Binding Summary}"
///   SecondaryText="{Binding Description}"
///   IsSecondaryTextVisible="{Binding HasDescription}"
/// /&gt;
/// </code>
/// </remarks>
[AddOwner<string, TextBlock>(
    "Text",
    XmlDocumentation = "<inheritdoc cref=\"TextBlock.TextProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"TextBlock.Text\"/>"
)]
[DependencyProperty<string>(
    "SecondaryText",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="SecondaryText"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the secondary text displayed by the control when
        <see cref="IsSecondaryTextVisible"/> is <see langword="true"/>.
        The default is <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<bool>(
    "IsSecondaryTextVisible",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="IsSecondaryTextVisible"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets whether the secondary text is visible.
        The default is <see langword="false"/>.
        </summary>
        """
)]
public partial class AnnotatedText : Control
{
    static AnnotatedText()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(AnnotatedText),
            new FrameworkPropertyMetadata(typeof(AnnotatedText))
        );
    }
}

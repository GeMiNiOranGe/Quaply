using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.Views.Molecules.Primitives;

/// <summary>
/// A presentational molecule that arranges a label, content and validation text.
/// </summary>
///
/// <remarks>
/// <para>
/// The control presents the supplied label and error text; validation logic
/// remains with the consumer.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;primitives:ValidatedField Label="Name" ErrorText="Enter a value"&gt;
///   &lt;TextBox Text="{Binding Value}" /&gt;
/// &lt;/primitives:ValidatedField&gt;
/// </code>
/// </remarks>
[DependencyProperty<string>(
    "Label",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Label"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the label value. The default is <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "ErrorText",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="ErrorText"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the validation text. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
public partial class ValidatedField : ContentControl
{
    static ValidatedField()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(ValidatedField),
            new FrameworkPropertyMetadata(typeof(ValidatedField))
        );
    }
}

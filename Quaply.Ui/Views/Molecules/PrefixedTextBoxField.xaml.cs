using System.Windows.Controls;
using DependencyPropertyGenerator;
using UiTextBox = Wpf.Ui.Controls.TextBox;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// Interaction logic for PrefixedTextBoxField.xaml
/// </summary>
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
    "Prefix",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Prefix"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the prefix value. The default is <see cref="string.Empty"/>.
        </summary>
        """
)]
[AddOwner<string, UiTextBox>(
    "PlaceholderText",
    XmlDocumentation = "<inheritdoc cref=\"Wpf.Ui.Controls.TextBox.PlaceholderTextProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Wpf.Ui.Controls.TextBox.PlaceholderText\"/>"
)]
[DependencyProperty<string>(
    "Text",
    DefaultValue = "",
    DefaultBindingMode = DefaultBindingMode.TwoWay,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Text"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the text value. The default is <see cref="string.Empty"/>.
        </summary>
        """
)]
public partial class PrefixedTextBoxField : UserControl
{
    public PrefixedTextBoxField()
    {
        InitializeComponent();
    }
}

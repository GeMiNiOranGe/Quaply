using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;
using Quaply.Ui.Views.Molecules.Primitives;
using Wpf.Ui.Controls;
using TextBox = System.Windows.Controls.TextBox;
using UiTextBox = Wpf.Ui.Controls.TextBox;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A field that displays a text input and validation text.
/// </summary>
[AddOwner<string, ValidatedField>(
    "Label",
    XmlDocumentation = "<inheritdoc cref=\"ValidatedField.LabelProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"ValidatedField.Label\"/>"
)]
[AddOwner<string, UiTextBox>(
    "PlaceholderText",
    XmlDocumentation = "<inheritdoc cref=\"Wpf.Ui.Controls.TextBox.PlaceholderTextProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Wpf.Ui.Controls.TextBox.PlaceholderText\"/>"
)]
[AddOwner<IconElement, UiTextBox>(
    "Icon",
    XmlDocumentation = "<inheritdoc cref=\"Wpf.Ui.Controls.TextBox.IconProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"Wpf.Ui.Controls.TextBox.Icon\"/>"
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
        The property binds two-way by default.
        </summary>
        """
)]
[AddOwner<string, ValidatedField>(
    "ErrorText",
    XmlDocumentation = "<inheritdoc cref=\"ValidatedField.ErrorTextProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"ValidatedField.ErrorText\"/>"
)]
[AddOwner<bool, TextBox>(
    "AcceptsReturn",
    XmlDocumentation = "<inheritdoc cref=\"System.Windows.Controls.TextBox.AcceptsReturnProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"System.Windows.Controls.TextBox.AcceptsReturn\"/>"
)]
[AddOwner<TextWrapping, TextBox>(
    "TextWrapping",
    XmlDocumentation = "<inheritdoc cref=\"System.Windows.Controls.TextBox.TextWrappingProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"System.Windows.Controls.TextBox.TextWrapping\"/>"
)]
[AddOwner<int, TextBox>(
    "MinLines",
    XmlDocumentation = "<inheritdoc cref=\"System.Windows.Controls.TextBox.MinLinesProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"System.Windows.Controls.TextBox.MinLines\"/>"
)]
[AddOwner<int, TextBox>(
    "MaxLines",
    XmlDocumentation = "<inheritdoc cref=\"System.Windows.Controls.TextBox.MaxLinesProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"System.Windows.Controls.TextBox.MaxLines\"/>"
)]
public partial class ValidatedTextBoxField : UserControl
{
    public ValidatedTextBoxField()
    {
        InitializeComponent();
    }

    private void ValidatedTextBoxField_OnValidationError(
        object sender,
        ValidationErrorEventArgs e
    )
    {
        if (e.OriginalSource is not DependencyObject source)
        {
            return;
        }

        ReadOnlyObservableCollection<ValidationError> errors =
            Validation.GetErrors(source);

        ErrorText =
            errors.Count > 0
                ? errors[0].ErrorContent?.ToString() ?? string.Empty
                : string.Empty;
    }
}

using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;
using Quaply.Ui.Views.Molecules.Primitives;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A field that displays a date picker and validation text.
/// </summary>
[AddOwner<string, ValidatedField>(
    "Label",
    XmlDocumentation = "<inheritdoc cref=\"ValidatedField.LabelProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"ValidatedField.Label\"/>"
)]
[AddOwner<DateTime?, DatePicker>(
    "SelectedDate",
    XmlDocumentation = "<inheritdoc cref=\"DatePicker.SelectedDateProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"DatePicker.SelectedDate\"/>"
)]
[AddOwner<string, ValidatedField>(
    "ErrorText",
    XmlDocumentation = "<inheritdoc cref=\"ValidatedField.ErrorTextProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"ValidatedField.ErrorText\"/>"
)]
[DependencyProperty<bool>(
    "IsValueEditable",
    DefaultValue = true,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="IsValueEditable"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets whether the date picker accepts input. The default is
        <see langword="true"/>. Unlike <see cref="UIElement.IsEnabled"/>, setting
        it to <see langword="false"/> disables only the date picker and leaves
        the label and the error text unaffected.
        </summary>
        """
)]
public partial class ValidatedDatePickerField : UserControl
{
    public ValidatedDatePickerField()
    {
        InitializeComponent();
    }

    private void ValidatedDatePickerField_OnValidationError(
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

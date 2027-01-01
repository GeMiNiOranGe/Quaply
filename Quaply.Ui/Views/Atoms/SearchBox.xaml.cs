using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using DependencyPropertyGenerator;
using UiTextBox = Wpf.Ui.Controls.TextBox;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A presentational atom that displays a text input with a leading icon, a
/// busy indicator and a clear button.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only exposes the entered text; it performs no searching or
/// filtering. The consumer reacts to changes of <see cref="Text"/>.
/// </para>
/// <para>
/// <see cref="Text"/> binds two-way and updates its source on every change by
/// default. The clear button is visible whenever <see cref="Text"/> is not
/// empty, regardless of focus. The busy indicator is visible only while
/// <see cref="IsBusy"/> is <see langword="true"/>.
/// </para>
/// <para>
/// The <see cref="CornerRadius"/> property shares its identifier
/// with <see cref="Border"/>, so its default follows that control.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;atoms:SearchBox
///   Text="{Binding QueryText}"
///   PlaceholderText="Type to filter"
///   IsBusy="{Binding IsLoading}"
///   Background="Transparent"
///   CornerRadius="4"
///   IconMargin="8,0"
/// /&gt;
/// </code>
/// </remarks>
[DependencyProperty<bool>(
    "ShowIdleAccentBorder",
    DefaultValue = true,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="ShowIdleAccentBorder"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets whether the accent border is shown while the input does
        not have focus. The default is <see langword="true"/>.
        </summary>
        """
)]
[DependencyProperty<bool>(
    "IsBusy",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="IsBusy"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets whether the busy indicator is visible. The default is
        <see langword="false"/>.
        </summary>
        """
)]
[DependencyProperty<double>(
    "ProgressRingSize",
    DefaultValue = 16d,
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="ProgressRingSize"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the width and height of the busy indicator. The default
        is <c>16</c>.
        </summary>
        """
)]
[DependencyProperty<Thickness>(
    "IconMargin",
    DefaultValueExpression = "new global::System.Windows.Thickness(10, 0, 0, 0)",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="IconMargin"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the margin around the leading icon. The default is
        <c>10,0,0,0</c>.
        </summary>
        """
)]
[AddOwner<CornerRadius, Border>(
    "CornerRadius",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="CornerRadius"/> dependency property.
        </summary>
        """,
    GetterXmlDocumentation = """
        <summary>
        Gets or sets the corner radius of the control border. The default is
        <c>0</c>; the default style sets the theme corner radius.
        </summary>
        """,
    SetterXmlDocumentation = """
        <summary>
        Sets the corner radius of the control border.
        </summary>
        """
)]
public partial class SearchBox : UiTextBox
{
    static SearchBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SearchBox),
            new FrameworkPropertyMetadata(typeof(SearchBox))
        );

        TextProperty.OverrideMetadata(
            typeof(SearchBox),
            new FrameworkPropertyMetadata(
                string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                null,
                null,
                false,
                UpdateSourceTrigger.PropertyChanged
            )
        );
    }

    // Return focus to the input after clearing, so typing can continue.
    protected override void OnClearButtonClick()
    {
        base.OnClearButtonClick();
        Focus();
    }
}

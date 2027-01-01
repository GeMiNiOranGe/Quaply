using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using DependencyPropertyGenerator;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a row of three buttons: two
/// flexible labeled buttons and one compact icon-only button.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only presents the buttons. It does not decide when an action
/// is available; each command's <c>CanExecute</c> does.
/// </para>
/// <para>
/// All text and icons are empty by default, so the consumer must set them.
/// <see cref="CommandParameter"/> is shared by all three buttons.
/// </para>
/// <para>
/// The tertiary button is collapsed while <see cref="TertiaryIcon"/> is
/// <see langword="null"/>, and the remaining two buttons then share the
/// full width of the row. A <see langword="null"/> foreground on the
/// secondary or tertiary button keeps the foreground of the button style.
/// </para>
/// <para>
/// The visual structure lives in the default
/// <see cref="ControlTemplate"/> (Themes/Generic.xaml) and can be replaced
/// by the consumer. A replacement template should name its secondary and
/// tertiary buttons <c>PART_SecondaryButton</c> and
/// <c>PART_TertiaryButton</c> so the foreground properties keep working.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:ActionBar
///   CommandParameter="{Binding SelectedItem}"
///   PrimaryText="Next"
///   PrimaryIcon="{ui:SymbolIcon ArrowRight24}"
///   PrimaryCommand="{Binding GoToNextCommand}"
///   SecondaryText="Back"
///   SecondaryIcon="{ui:SymbolIcon ArrowLeft24}"
///   SecondaryCommand="{Binding GoToPreviousCommand}"
/// /&gt;
/// </code>
/// </remarks>
[TemplatePart(Name = SecondaryButtonPart, Type = typeof(Control))]
[TemplatePart(Name = TertiaryButtonPart, Type = typeof(Control))]
[AddOwner<object, ButtonBase>(
    "CommandParameter",
    XmlDocumentation = "<inheritdoc cref=\"ButtonBase.CommandParameterProperty\"/>",
    GetterXmlDocumentation = "<inheritdoc cref=\"ButtonBase.CommandParameter\"/>"
)]
[DependencyProperty<string>(
    "PrimaryText",
    DefaultValue = "",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PrimaryText"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the text of the primary button. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<IconElement>(
    "PrimaryIcon",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PrimaryIcon"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the icon of the primary button. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<ICommand>(
    "PrimaryCommand",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="PrimaryCommand"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the command invoked by the primary button. The default
        is <see langword="null"/>.
        </summary>
        """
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
        Gets or sets the text of the secondary button. The default is
        <see cref="string.Empty"/>.
        </summary>
        """
)]
[DependencyProperty<IconElement>(
    "SecondaryIcon",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="SecondaryIcon"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the icon of the secondary button. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<ICommand>(
    "SecondaryCommand",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="SecondaryCommand"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the command invoked by the secondary button. The default
        is <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "SecondaryToolTip",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="SecondaryToolTip"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the tooltip of the secondary button. The default is
        <see langword="null"/>, which shows no tooltip.
        </summary>
        """
)]
[DependencyProperty<Brush>(
    "SecondaryForeground",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="SecondaryForeground"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the foreground brush of the secondary button. The default
        is <see langword="null"/>, which keeps the foreground of the button
        style.
        </summary>
        """
)]
[DependencyProperty<IconElement>(
    "TertiaryIcon",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="TertiaryIcon"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the icon of the tertiary, icon-only button. The button is
        collapsed while this is <see langword="null"/>. The default is
        <see langword="null"/>.
        </summary>
        """
)]
[DependencyProperty<string>(
    "TertiaryToolTip",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="TertiaryToolTip"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the tooltip of the tertiary button. The default is
        <see langword="null"/>, which shows no tooltip.
        </summary>
        """
)]
[DependencyProperty<Brush>(
    "TertiaryForeground",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="TertiaryForeground"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the foreground brush of the tertiary button, which its
        icon inherits. The default is <see langword="null"/>, which keeps the
        foreground of the button style.
        </summary>
        """
)]
[DependencyProperty<ICommand>(
    "TertiaryCommand",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="TertiaryCommand"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the command invoked by the tertiary button. The default
        is <see langword="null"/>.
        </summary>
        """
)]
public partial class ActionBar : Control
{
    static ActionBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(ActionBar),
            new FrameworkPropertyMetadata(typeof(ActionBar))
        );
    }

    private const string SecondaryButtonPart = "PART_SecondaryButton";
    private const string TertiaryButtonPart = "PART_TertiaryButton";

    private Control? _secondaryButton;
    private Control? _tertiaryButton;

    partial void OnSecondaryForegroundChanged(Brush? newValue)
    {
        ActionBar bar = this;
        ApplyForeground(bar._secondaryButton, newValue);
    }

    partial void OnTertiaryForegroundChanged(Brush? newValue)
    {
        ActionBar bar = this;
        ApplyForeground(bar._tertiaryButton, newValue);
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _secondaryButton = GetTemplateChild(SecondaryButtonPart) as Control;
        _tertiaryButton = GetTemplateChild(TertiaryButtonPart) as Control;

        ApplyForeground(_secondaryButton, SecondaryForeground);
        ApplyForeground(_tertiaryButton, TertiaryForeground);
    }

    private static void ApplyForeground(Control? button, Brush? brush)
    {
        if (button is null)
        {
            return;
        }

        if (brush is null)
        {
            button.ClearValue(ForegroundProperty);
        }
        else
        {
            button.Foreground = brush;
        }
    }
}

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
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
public class ActionBar : Control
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

    /// <summary>
    /// Identifies the <see cref="CommandParameter"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CommandParameterProperty =
        DependencyProperty.Register(
            nameof(CommandParameter),
            typeof(object),
            typeof(ActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="PrimaryText"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PrimaryTextProperty =
        DependencyProperty.Register(
            nameof(PrimaryText),
            typeof(string),
            typeof(ActionBar),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="PrimaryIcon"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PrimaryIconProperty =
        DependencyProperty.Register(
            nameof(PrimaryIcon),
            typeof(IconElement),
            typeof(ActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="PrimaryCommand"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PrimaryCommandProperty =
        DependencyProperty.Register(
            nameof(PrimaryCommand),
            typeof(ICommand),
            typeof(ActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="SecondaryText"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SecondaryTextProperty =
        DependencyProperty.Register(
            nameof(SecondaryText),
            typeof(string),
            typeof(ActionBar),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="SecondaryIcon"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SecondaryIconProperty =
        DependencyProperty.Register(
            nameof(SecondaryIcon),
            typeof(IconElement),
            typeof(ActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="SecondaryCommand"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SecondaryCommandProperty =
        DependencyProperty.Register(
            nameof(SecondaryCommand),
            typeof(ICommand),
            typeof(ActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="SecondaryToolTip"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SecondaryToolTipProperty =
        DependencyProperty.Register(
            nameof(SecondaryToolTip),
            typeof(string),
            typeof(ActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="SecondaryForeground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SecondaryForegroundProperty =
        DependencyProperty.Register(
            nameof(SecondaryForeground),
            typeof(Brush),
            typeof(ActionBar),
            new PropertyMetadata(null, OnSecondaryForegroundChanged)
        );

    /// <summary>
    /// Identifies the <see cref="TertiaryIcon"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TertiaryIconProperty =
        DependencyProperty.Register(
            nameof(TertiaryIcon),
            typeof(IconElement),
            typeof(ActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="TertiaryToolTip"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TertiaryToolTipProperty =
        DependencyProperty.Register(
            nameof(TertiaryToolTip),
            typeof(string),
            typeof(ActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="TertiaryForeground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TertiaryForegroundProperty =
        DependencyProperty.Register(
            nameof(TertiaryForeground),
            typeof(Brush),
            typeof(ActionBar),
            new PropertyMetadata(null, OnTertiaryForegroundChanged)
        );

    /// <summary>
    /// Identifies the <see cref="TertiaryCommand"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TertiaryCommandProperty =
        DependencyProperty.Register(
            nameof(TertiaryCommand),
            typeof(ICommand),
            typeof(ActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Gets or sets the parameter passed to the command of every button.
    /// The default is <see langword="null"/>.
    /// </summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>
    /// Gets or sets the text of the primary button. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string PrimaryText
    {
        get => (string)GetValue(PrimaryTextProperty);
        set => SetValue(PrimaryTextProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon of the primary button. The default is
    /// <see langword="null"/>.
    /// </summary>
    public IconElement? PrimaryIcon
    {
        get => (IconElement?)GetValue(PrimaryIconProperty);
        set => SetValue(PrimaryIconProperty, value);
    }

    /// <summary>
    /// Gets or sets the command invoked by the primary button. The default
    /// is <see langword="null"/>.
    /// </summary>
    public ICommand? PrimaryCommand
    {
        get => (ICommand?)GetValue(PrimaryCommandProperty);
        set => SetValue(PrimaryCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the text of the secondary button. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string SecondaryText
    {
        get => (string)GetValue(SecondaryTextProperty);
        set => SetValue(SecondaryTextProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon of the secondary button. The default is
    /// <see langword="null"/>.
    /// </summary>
    public IconElement? SecondaryIcon
    {
        get => (IconElement?)GetValue(SecondaryIconProperty);
        set => SetValue(SecondaryIconProperty, value);
    }

    /// <summary>
    /// Gets or sets the command invoked by the secondary button. The default
    /// is <see langword="null"/>.
    /// </summary>
    public ICommand? SecondaryCommand
    {
        get => (ICommand?)GetValue(SecondaryCommandProperty);
        set => SetValue(SecondaryCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the tooltip of the secondary button. The default is
    /// <see langword="null"/>, which shows no tooltip.
    /// </summary>
    public string? SecondaryToolTip
    {
        get => (string?)GetValue(SecondaryToolTipProperty);
        set => SetValue(SecondaryToolTipProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground brush of the secondary button. The default
    /// is <see langword="null"/>, which keeps the foreground of the button
    /// style.
    /// </summary>
    public Brush? SecondaryForeground
    {
        get => (Brush?)GetValue(SecondaryForegroundProperty);
        set => SetValue(SecondaryForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon of the tertiary, icon-only button. The button is
    /// collapsed while this is <see langword="null"/>. The default is
    /// <see langword="null"/>.
    /// </summary>
    public IconElement? TertiaryIcon
    {
        get => (IconElement?)GetValue(TertiaryIconProperty);
        set => SetValue(TertiaryIconProperty, value);
    }

    /// <summary>
    /// Gets or sets the tooltip of the tertiary button. The default is
    /// <see langword="null"/>, which shows no tooltip.
    /// </summary>
    public string? TertiaryToolTip
    {
        get => (string?)GetValue(TertiaryToolTipProperty);
        set => SetValue(TertiaryToolTipProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground brush of the tertiary button, which its
    /// icon inherits. The default is <see langword="null"/>, which keeps the
    /// foreground of the button style.
    /// </summary>
    public Brush? TertiaryForeground
    {
        get => (Brush?)GetValue(TertiaryForegroundProperty);
        set => SetValue(TertiaryForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the command invoked by the tertiary button. The default
    /// is <see langword="null"/>.
    /// </summary>
    public ICommand? TertiaryCommand
    {
        get => (ICommand?)GetValue(TertiaryCommandProperty);
        set => SetValue(TertiaryCommandProperty, value);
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

    private static void OnSecondaryForegroundChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ActionBar bar = (ActionBar)d;
        ApplyForeground(bar._secondaryButton, (Brush?)e.NewValue);
    }

    private static void OnTertiaryForegroundChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ActionBar bar = (ActionBar)d;
        ApplyForeground(bar._tertiaryButton, (Brush?)e.NewValue);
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

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a summary text, a slot for actions
/// and a clear button in a bar that can be shown or hidden.
/// </summary>
///
/// <remarks>
/// <para>
/// The control does not know what is selected or which actions apply. The
/// consumer supplies the count, the actions and the clear command. Placement
/// (<see cref="FrameworkElement.Margin"/>, alignment,
/// <see cref="FrameworkElement.MaxWidth"/>) is also the consumer's
/// responsibility.
/// </para>
/// <para>
/// Changing <see cref="IsOpen"/> plays a show or hide animation, and the bar is
/// collapsed once the hide animation ends. The actions slot, together with its
/// divider, is collapsed while <see cref="Actions"/> is
/// <see langword="null"/>.
/// </para>
/// <para>
/// <see cref="SummaryText"/> is read-only and derived from
/// <see cref="SelectedCount"/> and <see cref="SummaryFormat"/>. An empty or
/// invalid format falls back to showing only the count.
/// </para>
/// <para>
/// Elements placed inside the control become its <see cref="Actions"/>.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:SelectionActionBar
///   IsOpen="{Binding HasSelection}"
///   SelectedCount="{Binding SelectedCount}"
///   SummaryFormat="{Binding SummaryFormat}"
///   ClearCommand="{Binding ClearCommand}"
///   ClearToolTip="{Binding ClearText}"
/// &gt;
///   &lt;ui:Button Command="{Binding RunCommand}" Content="{Binding RunText}" /&gt;
/// &lt;/molecules:SelectionActionBar&gt;
/// </code>
/// </remarks>
[ContentProperty(nameof(Actions))]
public class SelectionActionBar : Control
{
    static SelectionActionBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SelectionActionBar),
            new FrameworkPropertyMetadata(typeof(SelectionActionBar))
        );
    }

    /// <summary>
    /// Identifies the <see cref="SelectedCount"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SelectedCountProperty =
        DependencyProperty.Register(
            nameof(SelectedCount),
            typeof(int),
            typeof(SelectionActionBar),
            new PropertyMetadata(0, OnSummaryInputChanged)
        );

    /// <summary>
    /// Identifies the <see cref="SummaryFormat"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SummaryFormatProperty =
        DependencyProperty.Register(
            nameof(SummaryFormat),
            typeof(string),
            typeof(SelectionActionBar),
            new PropertyMetadata(string.Empty, OnSummaryInputChanged)
        );

    /// <summary>
    /// Identifies the <see cref="ClearCommand"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ClearCommandProperty =
        DependencyProperty.Register(
            nameof(ClearCommand),
            typeof(ICommand),
            typeof(SelectionActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="ClearToolTip"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ClearToolTipProperty =
        DependencyProperty.Register(
            nameof(ClearToolTip),
            typeof(object),
            typeof(SelectionActionBar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="IsOpen"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsOpenProperty =
        DependencyProperty.Register(
            nameof(IsOpen),
            typeof(bool),
            typeof(SelectionActionBar),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="Actions"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ActionsProperty =
        DependencyProperty.Register(
            nameof(Actions),
            typeof(object),
            typeof(SelectionActionBar),
            new PropertyMetadata(null)
        );

    // Read-only: derived from SelectedCount + SummaryFormat. Its default is "0"
    // because the defaults of those two inputs produce exactly that text.
    private static readonly DependencyPropertyKey SummaryTextPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(SummaryText),
            typeof(string),
            typeof(SelectionActionBar),
            new PropertyMetadata("0")
        );

    /// <summary>
    /// Identifies the <see cref="SummaryText"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SummaryTextProperty =
        SummaryTextPropertyKey.DependencyProperty;

    /// <summary>
    /// Gets or sets the number of selected items. The default is <c>0</c>.
    /// </summary>
    public int SelectedCount
    {
        get => (int)GetValue(SelectedCountProperty);
        set => SetValue(SelectedCountProperty, value);
    }

    /// <summary>
    /// Gets or sets the composite format used for the summary, where
    /// <c>{0}</c> is <see cref="SelectedCount"/>. The default is
    /// <see cref="string.Empty"/>, which displays only the count.
    /// </summary>
    public string SummaryFormat
    {
        get => (string)GetValue(SummaryFormatProperty);
        set => SetValue(SummaryFormatProperty, value);
    }

    /// <summary>
    /// Gets or sets the command executed by the clear button. The default is
    /// <see langword="null"/>.
    /// </summary>
    public ICommand? ClearCommand
    {
        get => (ICommand?)GetValue(ClearCommandProperty);
        set => SetValue(ClearCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the tooltip of the clear button. The default is
    /// <see langword="null"/>, which shows no tooltip.
    /// </summary>
    public object? ClearToolTip
    {
        get => GetValue(ClearToolTipProperty);
        set => SetValue(ClearToolTipProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the bar is shown. Changing it plays the show or
    /// hide animation. The default is <see langword="false"/>.
    /// </summary>
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown before the clear button, usually buttons.
    /// This is a single object, so wrap several elements in a horizontal panel.
    /// The default is <see langword="null"/>, which hides the actions slot.
    /// </summary>
    public object? Actions
    {
        get => GetValue(ActionsProperty);
        set => SetValue(ActionsProperty, value);
    }

    /// <summary>
    /// Gets the summary text built from <see cref="SelectedCount"/> and
    /// <see cref="SummaryFormat"/>. The default is <c>"0"</c>.
    /// </summary>
    public string SummaryText => (string)GetValue(SummaryTextProperty);

    private static void OnSummaryInputChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((SelectionActionBar)d).UpdateSummaryText();
    }

    private void UpdateSummaryText()
    {
        string format = string.IsNullOrEmpty(SummaryFormat)
            ? "{0}"
            : SummaryFormat;
        string text;

        try
        {
            text = string.Format(
                CultureInfo.CurrentCulture,
                format,
                SelectedCount
            );
        }
        catch (FormatException)
        {
            text = SelectedCount.ToString(CultureInfo.CurrentCulture);
        }

        SetValue(SummaryTextPropertyKey, text);
    }
}

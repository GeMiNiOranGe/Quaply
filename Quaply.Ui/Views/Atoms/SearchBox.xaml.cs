using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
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
public class SearchBox : UiTextBox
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

    /// <summary>
    /// Identifies the <see cref="CornerRadius"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CornerRadiusProperty =
        Border.CornerRadiusProperty.AddOwner(typeof(SearchBox));

    /// <summary>
    /// Identifies the <see cref="ShowIdleAccentBorder"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ShowIdleAccentBorderProperty =
        DependencyProperty.Register(
            nameof(ShowIdleAccentBorder),
            typeof(bool),
            typeof(SearchBox),
            new PropertyMetadata(true)
        );

    /// <summary>
    /// Identifies the <see cref="IsBusy"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsBusyProperty =
        DependencyProperty.Register(
            nameof(IsBusy),
            typeof(bool),
            typeof(SearchBox),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="ProgressRingSize"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ProgressRingSizeProperty =
        DependencyProperty.Register(
            nameof(ProgressRingSize),
            typeof(double),
            typeof(SearchBox),
            new PropertyMetadata(16d)
        );

    /// <summary>
    /// Identifies the <see cref="IconMargin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IconMarginProperty =
        DependencyProperty.Register(
            nameof(IconMargin),
            typeof(Thickness),
            typeof(SearchBox),
            new PropertyMetadata(new Thickness(10, 0, 0, 0))
        );

    /// <summary>
    /// Gets or sets the corner radius of the control border. The default is
    /// the theme corner radius.
    /// </summary>
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the accent border is shown while the input does
    /// not have focus. The default is <see langword="true"/>.
    /// </summary>
    public bool ShowIdleAccentBorder
    {
        get => (bool)GetValue(ShowIdleAccentBorderProperty);
        set => SetValue(ShowIdleAccentBorderProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the busy indicator is visible. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool IsBusy
    {
        get => (bool)GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    /// <summary>
    /// Gets or sets the width and height of the busy indicator. The default
    /// is <c>16</c>.
    /// </summary>
    public double ProgressRingSize
    {
        get => (double)GetValue(ProgressRingSizeProperty);
        set => SetValue(ProgressRingSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin around the leading icon. The default is
    /// <c>10,0,0,0</c>.
    /// </summary>
    public Thickness IconMargin
    {
        get => (Thickness)GetValue(IconMarginProperty);
        set => SetValue(IconMarginProperty, value);
    }

    // Return focus to the input after clearing, so typing can continue.
    protected override void OnClearButtonClick()
    {
        base.OnClearButtonClick();
        Focus();
    }
}

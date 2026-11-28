using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UiTextBox = Wpf.Ui.Controls.TextBox;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a search text box with a leading
/// icon and an optional busy indicator.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only exposes the entered text; it performs no searching or
/// filtering. The consumer reacts to changes of <see cref="Text"/>.
/// </para>
/// <para>
/// <see cref="Text"/> binds two-way by default. <see cref="PlaceholderText"/>
/// is empty by default, and the busy indicator is shown only while
/// <see cref="IsBusy"/> is <see langword="true"/>.
/// </para>
/// <para>
/// The control does not set its own <c>DataContext</c>, so bindings on its
/// properties resolve against the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:SearchBox
///   Text="{Binding QueryText, Mode=TwoWay}"
///   PlaceholderText="Type to filter"
///   IsBusy="{Binding IsLoading}"
///   TextBoxBackground="Transparent"
///   TextBoxCornerRadius="4"
///   TextBoxBorderThickness="1"
///   IconMargin="8,0"
/// /&gt;
/// </code>
/// </remarks>
public partial class SearchBox : UserControl
{
    /// <summary>
    /// Identifies the <see cref="ShowIdleAccentBorder"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ShowIdleAccentBorderProperty =
        DependencyProperty.Register(
            nameof(ShowIdleAccentBorder),
            typeof(bool),
            typeof(SearchBox),
            new PropertyMetadata(true, OnShowIdleAccentBorderChanged)
        );

    /// <summary>
    /// Identifies the <see cref="TextBoxPadding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TextBoxPaddingProperty =
        DependencyProperty.Register(
            nameof(TextBoxPadding),
            typeof(Thickness?),
            typeof(SearchBox),
            new PropertyMetadata(null, OnTextBoxStyleChanged)
        );

    /// <summary>
    /// Identifies the <see cref="TextBoxBackground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TextBoxBackgroundProperty =
        DependencyProperty.Register(
            nameof(TextBoxBackground),
            typeof(Brush),
            typeof(SearchBox),
            new PropertyMetadata(null, OnTextBoxStyleChanged)
        );

    /// <summary>
    /// Identifies the <see cref="TextBoxCornerRadius"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TextBoxCornerRadiusProperty =
        DependencyProperty.Register(
            nameof(TextBoxCornerRadius),
            typeof(CornerRadius?),
            typeof(SearchBox),
            new PropertyMetadata(null, OnTextBoxStyleChanged)
        );

    /// <summary>
    /// Identifies the <see cref="TextBoxBorderThickness"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TextBoxBorderThicknessProperty =
        DependencyProperty.Register(
            nameof(TextBoxBorderThickness),
            typeof(Thickness?),
            typeof(SearchBox),
            new PropertyMetadata(null, OnTextBoxStyleChanged)
        );

    /// <summary>
    /// Identifies the <see cref="IconMargin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IconMarginProperty =
        DependencyProperty.Register(
            nameof(IconMargin),
            typeof(Thickness?),
            typeof(SearchBox),
            new PropertyMetadata(null, OnIconMarginChanged)
        );

    /// <summary>
    /// Identifies the <see cref="Text"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(
            nameof(Text),
            typeof(string),
            typeof(SearchBox),
            new FrameworkPropertyMetadata(
                string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
            )
        );

    /// <summary>
    /// Identifies the <see cref="PlaceholderText"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PlaceholderTextProperty =
        DependencyProperty.Register(
            nameof(PlaceholderText),
            typeof(string),
            typeof(SearchBox),
            new PropertyMetadata(string.Empty)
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

    private Border? _accentBorder;

    public SearchBox()
    {
        InitializeComponent();
    }

    // --- ShowIdleAccentBorder ---
    /// <summary>
    /// Gets or sets whether the accent border of the inner text box is shown
    /// while the input does not have focus. The default is
    /// <see langword="true"/>.
    /// </summary>
    public bool ShowIdleAccentBorder
    {
        get => (bool)GetValue(ShowIdleAccentBorderProperty);
        set => SetValue(ShowIdleAccentBorderProperty, value);
    }

    // --- TextBoxPadding ---

    /// <summary>
    /// Gets or sets the padding of the inner text box. The default is
    /// <see langword="null"/>, which keeps the theme padding.
    /// </summary>
    public Thickness? TextBoxPadding
    {
        get => (Thickness?)GetValue(TextBoxPaddingProperty);
        set => SetValue(TextBoxPaddingProperty, value);
    }

    // --- TextBoxBackground ---

    /// <summary>
    /// Gets or sets the background brush of the inner text box. The default is
    /// <see langword="null"/>, which keeps the theme background.
    /// </summary>
    public Brush? TextBoxBackground
    {
        get => (Brush?)GetValue(TextBoxBackgroundProperty);
        set => SetValue(TextBoxBackgroundProperty, value);
    }

    // --- TextBoxCornerRadius ---

    /// <summary>
    /// Gets or sets the corner radius of the inner text box border. The default
    /// is <see langword="null"/>, which keeps the theme corner radius.
    /// </summary>
    public CornerRadius? TextBoxCornerRadius
    {
        get => (CornerRadius?)GetValue(TextBoxCornerRadiusProperty);
        set => SetValue(TextBoxCornerRadiusProperty, value);
    }

    // --- TextBoxBorderThickness ---

    /// <summary>
    /// Gets or sets the border thickness of the inner text box. The default is
    /// <see langword="null"/>, which keeps the theme border thickness.
    /// </summary>
    public Thickness? TextBoxBorderThickness
    {
        get => (Thickness?)GetValue(TextBoxBorderThicknessProperty);
        set => SetValue(TextBoxBorderThicknessProperty, value);
    }

    // --- IconMargin ---

    /// <summary>
    /// Gets or sets the margin around the leading icon. The default is
    /// <see langword="null"/>, which applies no margin.
    /// </summary>
    public Thickness? IconMargin
    {
        get => (Thickness?)GetValue(IconMarginProperty);
        set => SetValue(IconMarginProperty, value);
    }

    // --- Text ---

    /// <summary>
    /// Gets or sets the text entered in the box. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    // --- PlaceholderText ---

    /// <summary>
    /// Gets or sets the hint text shown while the box is empty. The default
    /// is <see cref="string.Empty"/>.
    /// </summary>
    public string PlaceholderText
    {
        get => (string)GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    // --- IsBusy ---

    /// <summary>
    /// Gets or sets whether the busy indicator is visible. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool IsBusy
    {
        get => (bool)GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    // --- ProgressRingSize ---

    /// <summary>
    /// Gets or sets the width and height of the busy indicator. The default
    /// is <c>16</c>.
    /// </summary>
    public double ProgressRingSize
    {
        get => (double)GetValue(ProgressRingSizeProperty);
        set => SetValue(ProgressRingSizeProperty, value);
    }

    // Private methods

    private void InnerTextBox_Loaded(object sender, RoutedEventArgs e)
    {
        // The template can be re-applied, so look the border up on every Loaded.
        innerTextBox.ApplyTemplate();
        _accentBorder =
            innerTextBox.Template.FindName("AccentBorder", innerTextBox)
            as Border;

        Debug.Assert(
            _accentBorder is not null,
            "AccentBorder not found. WPF UI template may have changed."
        );

        ApplyAccentBorderVisibility();
    }

    private void InnerTextBox_FocusChanged(object sender, RoutedEventArgs e)
    {
        ApplyAccentBorderVisibility();
    }

    private static void OnShowIdleAccentBorderChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((SearchBox)d).ApplyAccentBorderVisibility();
    }

    private static void OnIconMarginChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        SearchBox searchBox = (SearchBox)d;

        if (e.NewValue is Thickness margin)
        {
            searchBox.searchIcon.Margin = margin;
        }
        else
        {
            searchBox.searchIcon.ClearValue(MarginProperty);
        }
    }

    private static void OnTextBoxStyleChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((SearchBox)d).UpdateTextBoxStyle();
    }

    private void ApplyAccentBorderVisibility()
    {
        if (_accentBorder is null)
        {
            return;
        }

        bool hide = !ShowIdleAccentBorder && !innerTextBox.IsFocused;

        if (hide)
        {
            _accentBorder.Visibility = Visibility.Collapsed;
        }
        else
        {
            // Back to the template's own value; the library's IsFocused
            // trigger then draws the 2px focus line as usual.
            _accentBorder.ClearValue(UIElement.VisibilityProperty);
        }
    }

    private void UpdateTextBoxStyle()
    {
        if (innerTextBox is null)
        {
            return;
        }

        Style? themeStyle = TryFindResource(typeof(UiTextBox)) as Style;
        Style style = new(typeof(UiTextBox), themeStyle);

        if (TextBoxPadding is { } padding)
        {
            style.Setters.Add(new Setter(PaddingProperty, padding));
        }

        if (TextBoxBackground is { } background)
        {
            style.Setters.Add(new Setter(BackgroundProperty, background));
        }

        if (TextBoxCornerRadius is { } cornerRadius)
        {
            style.Setters.Add(
                new Setter(Border.CornerRadiusProperty, cornerRadius)
            );
        }

        if (TextBoxBorderThickness is { } borderThickness)
        {
            style.Setters.Add(
                new Setter(BorderThicknessProperty, borderThickness)
            );
        }

        innerTextBox.Style = style;
    }
}

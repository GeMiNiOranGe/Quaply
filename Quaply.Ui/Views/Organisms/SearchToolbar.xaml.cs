using System.Windows;
using System.Windows.Controls;

namespace Quaply.Ui.Views.Organisms;

/// <summary>
/// A presentational organism that displays a search box along with
/// leading, center, and trailing regions in a single row.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only arranges its regions. It holds no searching, filtering,
/// or sorting logic and does not know how many pickers or buttons each
/// region contains.
/// </para>
/// <para>
/// Each region collapses, together with its divider, while its content is
/// <see langword="null"/>. <see cref="SearchText"/> binds two-way by
/// default. All display text is empty by default and must be supplied by the
/// consumer.
/// </para>
/// <para>
/// <see cref="AvailableContentWidth"/> is measured by the default template and
/// reports the width shared by the leading, center, and trailing regions. Content
/// placed in those regions can bind to it. Do not set it directly.
/// </para>
/// <para>
/// The visual structure lives in the default
/// <see cref="ControlTemplate"/> (Themes/Generic.xaml) and can be replaced by
/// the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;organisms:SearchToolbar
///   SearchText="{Binding QueryText}"
///   ReferenceWidth="{Binding ActualWidth, ElementName=host}"
/// &gt;
///   &lt;organisms:SearchToolbar.CenterContent&gt;
///     &lt;StackPanel Orientation="Horizontal"&gt;
///       &lt;!--  sort pickers  --&gt;
///     &lt;/StackPanel&gt;
///   &lt;/organisms:SearchToolbar.CenterContent&gt;
/// &lt;/organisms:SearchToolbar&gt;
/// </code>
/// </remarks>
public class SearchToolbar : Control
{
    static SearchToolbar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SearchToolbar),
            new FrameworkPropertyMetadata(typeof(SearchToolbar))
        );
    }

    /// <summary>
    /// Identifies the <see cref="SearchText"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SearchTextProperty =
        DependencyProperty.Register(
            nameof(SearchText),
            typeof(string),
            typeof(SearchToolbar),
            new FrameworkPropertyMetadata(
                string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
            )
        );

    /// <summary>
    /// Identifies the <see cref="SearchPlaceholderText"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SearchPlaceholderTextProperty =
        DependencyProperty.Register(
            nameof(SearchPlaceholderText),
            typeof(string),
            typeof(SearchToolbar),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="IsSearching"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsSearchingProperty =
        DependencyProperty.Register(
            nameof(IsSearching),
            typeof(bool),
            typeof(SearchToolbar),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="AvailableContentWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty AvailableContentWidthProperty =
        DependencyProperty.Register(
            nameof(AvailableContentWidth),
            typeof(double),
            typeof(SearchToolbar),
            new PropertyMetadata(double.NaN)
        );

    /// <summary>
    /// Identifies the <see cref="ReferenceWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ReferenceWidthProperty =
        DependencyProperty.Register(
            nameof(ReferenceWidth),
            typeof(double),
            typeof(SearchToolbar),
            new PropertyMetadata(double.NaN)
        );

    /// <summary>
    /// Identifies the <see cref="LeadingContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LeadingContentProperty =
        DependencyProperty.Register(
            nameof(LeadingContent),
            typeof(object),
            typeof(SearchToolbar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="CenterContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CenterContentProperty =
        DependencyProperty.Register(
            nameof(CenterContent),
            typeof(object),
            typeof(SearchToolbar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="TrailingContent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TrailingContentProperty =
        DependencyProperty.Register(
            nameof(TrailingContent),
            typeof(object),
            typeof(SearchToolbar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Gets or sets the text typed into the search box. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string SearchText
    {
        get => (string)GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>
    /// Gets or sets the hint shown while the search box is empty. The default
    /// is <see cref="string.Empty"/>.
    /// </summary>
    public string SearchPlaceholderText
    {
        get => (string)GetValue(SearchPlaceholderTextProperty);
        set => SetValue(SearchPlaceholderTextProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the search box shows its busy indicator. The
    /// default is <see langword="false"/>.
    /// </summary>
    public bool IsSearching
    {
        get => (bool)GetValue(IsSearchingProperty);
        set => SetValue(IsSearchingProperty, value);
    }

    /// <summary>
    /// Gets or sets the width, in device-independent pixels, available to the
    /// leading, center and trailing regions. The value is written by the template;
    /// consumers should only read it. The default is <see cref="double.NaN"/>.
    /// </summary>
    public double AvailableContentWidth
    {
        get => (double)GetValue(AvailableContentWidthProperty);
        set => SetValue(AvailableContentWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the width, in device-independent pixels, that drives the
    /// width of the search box. The default is <see cref="double.NaN"/>.
    /// </summary>
    public double ReferenceWidth
    {
        get => (double)GetValue(ReferenceWidthProperty);
        set => SetValue(ReferenceWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown in the leading region. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? LeadingContent
    {
        get => GetValue(LeadingContentProperty);
        set => SetValue(LeadingContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown in the center region. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? CenterContent
    {
        get => GetValue(CenterContentProperty);
        set => SetValue(CenterContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown in the trailing region. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? TrailingContent
    {
        get => GetValue(TrailingContentProperty);
        set => SetValue(TrailingContentProperty, value);
    }
}

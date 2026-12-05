using System.Windows;
using System.Windows.Controls;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a title with an optional subtitle.
/// </summary>
///
/// <remarks>
/// <para>
/// The subtitle line is collapsed when <see cref="Subtitle"/> is
/// <see langword="null"/> or empty and <see cref="SubtitlePlaceholder"/>
/// is empty. When only the placeholder has text, it is shown in a muted,
/// italic style instead.
/// </para>
/// <para>
/// <see cref="TitleFontSize"/> and <see cref="TitleFontWeight"/> apply to the
/// title only. When they are <see langword="null"/>, the title inherits its
/// font size and weight like any other text, and the subtitle keeps a fixed
/// secondary style.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer. A replacement
/// template should name its title element <c>PART_Title</c> to keep
/// <see cref="TitleFontSize"/> and <see cref="TitleFontWeight"/> working.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:TitleBlock
///   Title="{Binding HeaderText}"
///   Subtitle="{Binding SummaryText}"
/// /&gt;
///
/// &lt;molecules:TitleBlock
///   Title="{Binding HeaderText}"
///   Subtitle="{Binding SummaryText}"
///   SubtitlePlaceholder="Nothing to show"
/// /&gt;
///
/// &lt;molecules:TitleBlock
///   Title="{Binding HeaderText}"
///   Subtitle="{Binding SummaryText}"
///   TitleFontSize="18"
///   TitleFontWeight="Bold"
/// /&gt;
/// </code>
/// </remarks>
[TemplatePart(Name = TitlePartName, Type = typeof(TextBlock))]
public class TitleBlock : Control
{
    private const string TitlePartName = "PART_Title";

    private TextBlock? _titleText;

    static TitleBlock()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(TitleBlock),
            new FrameworkPropertyMetadata(typeof(TitleBlock))
        );
    }

    /// <summary>
    /// Identifies the <see cref="Title"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(
            nameof(Title),
            typeof(string),
            typeof(TitleBlock),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="TitleFontSize"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TitleFontSizeProperty =
        DependencyProperty.Register(
            nameof(TitleFontSize),
            typeof(double?),
            typeof(TitleBlock),
            new PropertyMetadata(null, OnTitleFontChanged)
        );

    /// <summary>
    /// Identifies the <see cref="TitleFontWeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TitleFontWeightProperty =
        DependencyProperty.Register(
            nameof(TitleFontWeight),
            typeof(FontWeight?),
            typeof(TitleBlock),
            new PropertyMetadata(null, OnTitleFontChanged)
        );

    /// <summary>
    /// Identifies the <see cref="Subtitle"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SubtitleProperty =
        DependencyProperty.Register(
            nameof(Subtitle),
            typeof(string),
            typeof(TitleBlock),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="SubtitlePlaceholder"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SubtitlePlaceholderProperty =
        DependencyProperty.Register(
            nameof(SubtitlePlaceholder),
            typeof(string),
            typeof(TitleBlock),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Gets or sets the main title. The default is <see cref="string.Empty"/>.
    /// </summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of the title. The default is
    /// <see langword="null"/>, which leaves the title's inherited font size
    /// unchanged.
    /// </summary>
    public double? TitleFontSize
    {
        get => (double?)GetValue(TitleFontSizeProperty);
        set => SetValue(TitleFontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the font weight of the title. The default is
    /// <see langword="null"/>, which leaves the title's inherited font weight
    /// unchanged.
    /// </summary>
    public FontWeight? TitleFontWeight
    {
        get => (FontWeight?)GetValue(TitleFontWeightProperty);
        set => SetValue(TitleFontWeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the secondary text shown below the title. The default is
    /// <see cref="string.Empty"/>, which hides the subtitle line.
    /// </summary>
    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    /// <summary>
    /// Gets or sets the text shown in a muted, italic style in place of the
    /// subtitle when <see cref="Subtitle"/> is <see langword="null"/> or empty.
    /// The default is <see cref="string.Empty"/>, which hides the subtitle line
    /// in that case.
    /// </summary>
    public string SubtitlePlaceholder
    {
        get => (string)GetValue(SubtitlePlaceholderProperty);
        set => SetValue(SubtitlePlaceholderProperty, value);
    }

    /// <inheritdoc/>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _titleText = GetTemplateChild(TitlePartName) as TextBlock;
        ApplyTitleFont();
    }

    private static void OnTitleFontChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((TitleBlock)d).ApplyTitleFont();
    }

    private void ApplyTitleFont()
    {
        if (_titleText is null)
        {
            return;
        }

        if (TitleFontSize is { } size)
        {
            _titleText.FontSize = size;
        }
        else
        {
            _titleText.ClearValue(TextBlock.FontSizeProperty);
        }

        if (TitleFontWeight is { } weight)
        {
            _titleText.FontWeight = weight;
        }
        else
        {
            _titleText.ClearValue(TextBlock.FontWeightProperty);
        }
    }
}

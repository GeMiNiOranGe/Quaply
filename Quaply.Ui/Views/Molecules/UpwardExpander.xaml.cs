using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a header bar with collapsible
/// content that opens above it.
/// </summary>
/// <remarks>
/// <para>
/// The header bar stays anchored at the bottom edge of the control. Expanding
/// adds the content above the header instead of pushing the header down.
/// </para>
/// <para>
/// <see cref="Expander.IsExpanded"/> binds two-way by default.
/// <see cref="Expander.ExpandDirection"/> is always
/// <see cref="ExpandDirection.Up"/>; any other value is coerced back.
/// The content area takes its full height immediately and its content
/// slides and fades in; the animation is skipped on first load and when
/// the system animation setting is off. <see cref="Icon"/> is
/// <see langword="null"/> by default and its slot is collapsed when unset.
/// <see cref="ContentPadding"/> applies only to the content area and does
/// not affect the header bar, which uses <see cref="Control.Padding"/>.
/// </para>
/// <para>
/// The visual structure lives in the default
/// <see cref="ControlTemplate"/> (Themes/Generic.xaml) and can be replaced by
/// the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:UpwardExpander
///   VerticalAlignment="Bottom"
///   Icon="{ui:SymbolIcon DataBarVertical24}"
///   IsExpanded="False"
/// &gt;
///   &lt;molecules:UpwardExpander.Header&gt;
///     &lt;TextBlock Text="SummaryText" /&gt;
///   &lt;/molecules:UpwardExpander.Header&gt;
///
///   &lt;ItemsControl ItemsSource="{Binding Items}" /&gt;
/// &lt;/molecules:UpwardExpander&gt;
/// </code>
/// </remarks>
[TemplatePart(Name = ContentHostPartName, Type = typeof(Border))]
[TemplatePart(Name = ContentPartName, Type = typeof(ContentPresenter))]
public class UpwardExpander : Expander
{
    private const string ContentHostPartName = "PART_ContentHost";
    private const string ContentPartName = "PART_Content";

    private static readonly Duration ExpandDuration = new(
        TimeSpan.FromMilliseconds(250)
    );
    private static readonly Duration CollapseDuration = new(
        TimeSpan.FromMilliseconds(167)
    );

    private Border? _contentHost;
    private ContentPresenter? _content;
    private TranslateTransform? _translate;

    static UpwardExpander()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(UpwardExpander),
            new FrameworkPropertyMetadata(typeof(UpwardExpander))
        );

        ExpandDirectionProperty.OverrideMetadata(
            typeof(UpwardExpander),
            new FrameworkPropertyMetadata(
                ExpandDirection.Up,
                null,
                CoerceExpandDirection
            )
        );
    }

    /// <summary>
    /// Identifies the <see cref="Icon"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(
            nameof(Icon),
            typeof(IconElement),
            typeof(UpwardExpander),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="CornerRadius"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(
            nameof(CornerRadius),
            typeof(CornerRadius),
            typeof(UpwardExpander),
            new PropertyMetadata(new CornerRadius(0))
        );

    /// <summary>
    /// Identifies the <see cref="ContentPadding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ContentPaddingProperty =
        DependencyProperty.Register(
            nameof(ContentPadding),
            typeof(Thickness),
            typeof(UpwardExpander),
            new PropertyMetadata(new Thickness(0))
        );

    /// <summary>
    /// Gets or sets the icon displayed at the start of the header bar.
    /// The default is <see langword="null"/>.
    /// </summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius of the outer border and the header bar.
    /// The default is <c>0</c>.
    /// </summary>
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the padding around the content shown above the header.
    /// The default is <c>0</c>.
    /// </summary>
    public Thickness ContentPadding
    {
        get => (Thickness)GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    private static object CoerceExpandDirection(
        DependencyObject d,
        object baseValue
    )
    {
        return ExpandDirection.Up;
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _contentHost = GetTemplateChild(ContentHostPartName) as Border;
        _content = GetTemplateChild(ContentPartName) as ContentPresenter;

        // Created here, not in the template: freezables declared in a
        // ControlTemplate are frozen and cannot be animated from code.
        _translate = null;
        if (_content is not null)
        {
            _translate = new TranslateTransform();
            _content.RenderTransform = _translate;
        }

        ApplyState(IsExpanded, animate: false);
    }

    /// <inheritdoc />
    protected override void OnExpanded()
    {
        base.OnExpanded();
        ApplyState(expanded: true, animate: true);
    }

    /// <inheritdoc />
    protected override void OnCollapsed()
    {
        base.OnCollapsed();
        ApplyState(expanded: false, animate: true);
    }

    private void ApplyState(bool expanded, bool animate)
    {
        if (_contentHost is null || _content is null || _translate is null)
        {
            return;
        }

        animate &= IsLoaded && SystemParameters.ClientAreaAnimation;

        if (expanded)
        {
            bool wasHidden = _contentHost.Visibility != Visibility.Visible;
            _contentHost.Visibility = Visibility.Visible;

            if (!animate)
            {
                ClearAnimations();
                _translate.Y = 0;
                _content.Opacity = 1;
                return;
            }

            // Layout is final right away; only the content moves.
            _contentHost.UpdateLayout();
            if (wasHidden)
            {
                ClearAnimations();
                _translate.Y = _contentHost.ActualHeight;
                _content.Opacity = 0;
            }

            Animate(0, 1, ExpandDuration, new KeySpline(0, 0, 0, 1));
        }
        else
        {
            if (!animate)
            {
                ClearAnimations();
                _contentHost.Visibility = Visibility.Collapsed;
                return;
            }

            Animate(
                _contentHost.ActualHeight,
                0,
                CollapseDuration,
                new KeySpline(1, 1, 0, 1),
                onCompleted: () =>
                {
                    if (!IsExpanded)
                    {
                        _contentHost.Visibility = Visibility.Collapsed;
                    }
                }
            );
        }
    }

    // Key frames without a start value begin from the current value,
    // so interrupting a running animation does not jump.
    private void Animate(
        double toY,
        double toOpacity,
        Duration duration,
        KeySpline spline,
        Action? onCompleted = null
    )
    {
        DoubleAnimationUsingKeyFrames slide = new();
        slide.KeyFrames.Add(
            new SplineDoubleKeyFrame(toY, duration.TimeSpan, spline)
        );
        if (onCompleted is not null)
        {
            slide.Completed += (_, _) => onCompleted();
        }

        DoubleAnimationUsingKeyFrames fade = new();
        fade.KeyFrames.Add(
            new SplineDoubleKeyFrame(toOpacity, duration.TimeSpan, spline)
        );

        _translate!.BeginAnimation(TranslateTransform.YProperty, slide);
        _content!.BeginAnimation(OpacityProperty, fade);
    }

    private void ClearAnimations()
    {
        _translate!.BeginAnimation(TranslateTransform.YProperty, null);
        _content!.BeginAnimation(OpacityProperty, null);
    }
}

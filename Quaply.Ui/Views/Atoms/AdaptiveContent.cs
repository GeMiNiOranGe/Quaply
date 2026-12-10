using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Quaply.Ui.Foundations;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A presentational atom that displays its <see cref="ContentPresenter.Content"/>
/// with one of three templates, chosen by the available width.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only chooses a template. It never sets, binds or clears
/// <see cref="ContentPresenter.Content"/>; the consumer decides what is shown.
/// The data context of the chosen template is the content, as with any
/// <see cref="ContentPresenter"/>.
/// </para>
/// <para>
/// Only the active template is instantiated. A slot that is not declared falls
/// back downwards: <see cref="Expanded"/> to <see cref="Medium"/> to
/// <see cref="Compact"/>. If no slot applies, nothing is displayed. The control
/// owns <see cref="ContentPresenter.ContentTemplate"/>, so a value set there by
/// the consumer is overwritten.
/// </para>
/// <para>
/// The width is taken from <see cref="ReferenceWidth"/>. When it is
/// <see cref="double.NaN"/>, the control measures itself, which requires it to
/// be stretched and not placed in an auto-sized container, because its own
/// content would then change its width. Nothing is displayed until a width
/// greater than zero is known.
/// </para>
/// <para>
/// The control derives from <see cref="ContentPresenter"/>, so it has no
/// <see cref="ControlTemplate"/> and adds no visual element of its own.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;atoms:AdaptiveContent
///   Breakpoints="0;500;700"
///   Content="{Binding}"
///   ReferenceWidth="{Binding ActualWidth, ElementName=Container}"&gt;
///   &lt;atoms:AdaptiveContent.Compact&gt;
///     &lt;DataTemplate&gt;
///       &lt;Button Content="{Binding SummaryText}" /&gt;
///     &lt;/DataTemplate&gt;
///   &lt;/atoms:AdaptiveContent.Compact&gt;
///   &lt;atoms:AdaptiveContent.Expanded&gt;
///     &lt;DataTemplate&gt;
///       &lt;TextBlock Text="{Binding DetailText}" /&gt;
///     &lt;/DataTemplate&gt;
///   &lt;/atoms:AdaptiveContent.Expanded&gt;
/// &lt;/atoms:AdaptiveContent&gt;
/// </code>
/// </remarks>
public sealed class AdaptiveContent : ContentPresenter
{
    private static readonly DataTemplate EmptyTemplate = CreateEmptyTemplate();

    /// <summary>
    /// Identifies the <see cref="Compact"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CompactProperty = RegisterSlot(
        nameof(Compact)
    );

    /// <summary>
    /// Identifies the <see cref="Medium"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MediumProperty = RegisterSlot(
        nameof(Medium)
    );

    /// <summary>
    /// Identifies the <see cref="Expanded"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ExpandedProperty = RegisterSlot(
        nameof(Expanded)
    );

    /// <summary>
    /// Identifies the <see cref="ReferenceWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ReferenceWidthProperty =
        DependencyProperty.Register(
            nameof(ReferenceWidth),
            typeof(double),
            typeof(AdaptiveContent),
            new PropertyMetadata(double.NaN, OnInputChanged)
        );

    /// <summary>
    /// Identifies the <see cref="Breakpoints"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BreakpointsProperty =
        DependencyProperty.Register(
            nameof(Breakpoints),
            typeof(BreakpointSet),
            typeof(AdaptiveContent),
            new PropertyMetadata(BreakpointSet.Default, OnInputChanged)
        );

    private static readonly DependencyPropertyKey SizeClassPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(SizeClass),
            typeof(SizeClass),
            typeof(AdaptiveContent),
            new PropertyMetadata(SizeClass.Compact)
        );

    /// <summary>
    /// Identifies the <see cref="SizeClass"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SizeClassProperty =
        SizeClassPropertyKey.DependencyProperty;

    public AdaptiveContent()
    {
        // Never leave ContentTemplate null: a UIElement Content would otherwise
        // be hosted directly, which loops when Content is an ancestor.
        ContentTemplate = EmptyTemplate;
        SizeChanged += OnSizeChanged;
    }

    /// <summary>
    /// Gets or sets the template used for the <see cref="SizeClass.Compact"/>
    /// size class. The default is <see langword="null"/>.
    /// </summary>
    public DataTemplate? Compact
    {
        get => (DataTemplate?)GetValue(CompactProperty);
        set => SetValue(CompactProperty, value);
    }

    /// <summary>
    /// Gets or sets the template used for the <see cref="SizeClass.Medium"/>
    /// size class. The default is <see langword="null"/>, which reuses
    /// <see cref="Compact"/>.
    /// </summary>
    public DataTemplate? Medium
    {
        get => (DataTemplate?)GetValue(MediumProperty);
        set => SetValue(MediumProperty, value);
    }

    /// <summary>
    /// Gets or sets the template used for the <see cref="SizeClass.Expanded"/>
    /// size class. The default is <see langword="null"/>, which reuses
    /// <see cref="Medium"/>.
    /// </summary>
    public DataTemplate? Expanded
    {
        get => (DataTemplate?)GetValue(ExpandedProperty);
        set => SetValue(ExpandedProperty, value);
    }

    /// <summary>
    /// Gets or sets the width compared against <see cref="Breakpoints"/>. The
    /// default is <see cref="double.NaN"/>, which measures the control itself.
    /// </summary>
    public double ReferenceWidth
    {
        get => (double)GetValue(ReferenceWidthProperty);
        set => SetValue(ReferenceWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the width thresholds that separate the size classes. The
    /// default is <see cref="BreakpointSet.Default"/>; <see langword="null"/>
    /// also resolves to it.
    /// </summary>
    public BreakpointSet? Breakpoints
    {
        get => (BreakpointSet?)GetValue(BreakpointsProperty);
        set => SetValue(BreakpointsProperty, value);
    }

    /// <summary>
    /// Gets the size class currently in effect. The default is
    /// <see cref="SizeClass.Compact"/>, until a width is known.
    /// </summary>
    public SizeClass SizeClass => (SizeClass)GetValue(SizeClassProperty);

    private static DataTemplate CreateEmptyTemplate()
    {
        return (DataTemplate)
            XamlReader.Parse(
                "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" />"
            );
    }

    private static DependencyProperty RegisterSlot(string name) =>
        DependencyProperty.Register(
            name,
            typeof(DataTemplate),
            typeof(AdaptiveContent),
            new PropertyMetadata(null, OnInputChanged)
        );

    private static void OnInputChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((AdaptiveContent)d).Refresh();
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (double.IsNaN(ReferenceWidth))
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        double width = double.IsNaN(ReferenceWidth)
            ? ActualWidth
            : ReferenceWidth;

        // Not measured yet: don't pick a layout for a width we don't know.
        if (width <= 0)
        {
            return;
        }

        SizeClass sizeClass = (Breakpoints ?? BreakpointSet.Default).Resolve(
            width
        );
        SetValue(SizeClassPropertyKey, sizeClass);

        // Assigning the same template is a no-op, so no equality check needed.
        ContentTemplate =
            (
                sizeClass switch
                {
                    SizeClass.Expanded => Expanded ?? Medium ?? Compact,
                    SizeClass.Medium => Medium ?? Compact,
                    _ => Compact,
                }
            ) ?? EmptyTemplate;
    }
}

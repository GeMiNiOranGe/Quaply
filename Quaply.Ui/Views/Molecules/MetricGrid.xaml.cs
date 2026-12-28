using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Quaply.Ui.Converters;
using Quaply.Ui.Foundations;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that arranges its items in a uniform grid whose
/// last item fills its row, with the column count following its own width and
/// the items' density following a reference height.
/// </summary>
///
/// <remarks>
/// <para>
/// The control has no item model and no default item template: items are
/// either declared directly (UIElement items are shown as-is) or produced by
/// the consumer's <see cref="ItemsControl.ItemTemplate"/>.
/// </para>
/// <para>
/// When the last row is not full, the last item spans the remaining columns of
/// that row (see <see cref="Atoms.StretchLastItemGrid"/>). Only the last item
/// stretches; the others keep one column.
/// </para>
/// <para>
/// The column count is derived from the control's own width: it is
/// <see cref="MinColumns"/> up to <see cref="ColumnsMinWidth"/> and reaches
/// <see cref="MaxColumns"/> at <see cref="ColumnsMaxWidth"/>. Between the two
/// it follows a rounded linear interpolation, so each increase happens halfway
/// between two whole values, not at the bounds. Both widths are
/// <see cref="double.NaN"/> by default, which turns the adaptation off and
/// keeps the count at <see cref="MinColumns"/>. The control must be stretched
/// and not placed in an auto-sized container, because its content would then
/// change its width and in turn the column count.
/// </para>
/// <para>
/// The items' density is derived from <see cref="ReferenceHeight"/> and
/// <see cref="HeightBreakpoints"/>: below the Medium breakpoint adaptive items
/// switch to their compact layout. It is published to them through the
/// inherited <see cref="MetricCard.ReferenceLengthProperty"/> and
/// <see cref="MetricCard.BreakpointsProperty"/>. <see cref="ReferenceHeight"/>
/// must come from outside the control, from a height that does not depend on
/// this control's own size; otherwise a layout change would alter the height
/// that triggered it. While it is <see cref="double.NaN"/>, unlimited height
/// is assumed and items keep their non-compact layout.
/// </para>
/// <para>
/// A single column is always compact, regardless of
/// <see cref="ReferenceHeight"/>. This is the only coupling between the
/// column count and the density.
/// </para>
/// <para>
/// The visual structure lives in the default
/// <see cref="ControlTemplate"/> (Themes/Generic.xaml) and can be replaced by
/// the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:MetricGrid
///   ColumnsMaxWidth="1000"
///   ColumnsMinWidth="600"
///   HeightBreakpoints="0;800"
///   MaxColumns="2"
///   ReferenceHeight="{Binding ActualHeight, ElementName=Container}"
/// &gt;
///   &lt;molecules:MetricCard Label="First" Value="{Binding FirstNumber}" /&gt;
///   &lt;molecules:MetricCard Label="Second" Value="{Binding SecondNumber}" /&gt;
/// &lt;/molecules:MetricGrid&gt;
/// </code>
/// </remarks>
public sealed class MetricGrid : ItemsControl
{
    // The smallest positive length: below any realistic Medium breakpoint, so
    // it resolves to Compact, yet still greater than zero, so the adaptive
    // item treats the length as known.
    private const double AlwaysCompactLength = double.Epsilon;

    // The largest finite length: at or above any realistic Expanded
    // breakpoint, so items keep their non-compact layout.
    private const double UnboundedLength = double.MaxValue;

    private static readonly LinearInterpolationConverter Interpolation = new();

    // The grid publishes to its items by owning the cards' inherited
    // properties: values set here flow down the visual tree, including through
    // an ItemTemplate. They are private because they are not part of the
    // grid's own API.
    private static readonly DependencyProperty PublishedLengthProperty =
        MetricCard.ReferenceLengthProperty.AddOwner(typeof(MetricGrid));

    private static readonly DependencyProperty PublishedBreakpointsProperty =
        MetricCard.BreakpointsProperty.AddOwner(typeof(MetricGrid));

    static MetricGrid()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(MetricGrid),
            new FrameworkPropertyMetadata(typeof(MetricGrid))
        );
    }

    /// <summary>
    /// Identifies the <see cref="ColumnsMinWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ColumnsMinWidthProperty =
        DependencyProperty.Register(
            nameof(ColumnsMinWidth),
            typeof(double),
            typeof(MetricGrid),
            new PropertyMetadata(double.NaN, OnColumnInputChanged),
            IsValidOptionalLength
        );

    /// <summary>
    /// Identifies the <see cref="ColumnsMaxWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ColumnsMaxWidthProperty =
        DependencyProperty.Register(
            nameof(ColumnsMaxWidth),
            typeof(double),
            typeof(MetricGrid),
            new PropertyMetadata(double.NaN, OnColumnInputChanged),
            IsValidOptionalLength
        );

    /// <summary>
    /// Identifies the <see cref="MinColumns"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MinColumnsProperty =
        DependencyProperty.Register(
            nameof(MinColumns),
            typeof(int),
            typeof(MetricGrid),
            new PropertyMetadata(1, OnColumnInputChanged),
            IsValidColumnCount
        );

    /// <summary>
    /// Identifies the <see cref="MaxColumns"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MaxColumnsProperty =
        DependencyProperty.Register(
            nameof(MaxColumns),
            typeof(int),
            typeof(MetricGrid),
            new PropertyMetadata(3, OnColumnInputChanged),
            IsValidColumnCount
        );

    /// <summary>
    /// Identifies the <see cref="ReferenceHeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ReferenceHeightProperty =
        DependencyProperty.Register(
            nameof(ReferenceHeight),
            typeof(double),
            typeof(MetricGrid),
            new PropertyMetadata(double.NaN, OnReferenceHeightChanged),
            IsValidReferenceHeight
        );

    /// <summary>
    /// Identifies the <see cref="HeightBreakpoints"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HeightBreakpointsProperty =
        DependencyProperty.Register(
            nameof(HeightBreakpoints),
            typeof(BreakpointSet),
            typeof(MetricGrid),
            new PropertyMetadata(
                BreakpointSet.Default,
                OnHeightBreakpointsChanged
            )
        );

    private static readonly DependencyPropertyKey ColumnCountPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(ColumnCount),
            typeof(int),
            typeof(MetricGrid),
            new PropertyMetadata(1)
        );

    /// <summary>
    /// Identifies the <see cref="ColumnCount"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ColumnCountProperty =
        ColumnCountPropertyKey.DependencyProperty;

    /// <summary>
    /// Gets or sets the grid width up to which the column count stays at
    /// <see cref="MinColumns"/>. While this or <see cref="ColumnsMaxWidth"/>
    /// is <see cref="double.NaN"/>, the column count does not follow the
    /// width. The default is <see cref="double.NaN"/>.
    /// </summary>
    public double ColumnsMinWidth
    {
        get => (double)GetValue(ColumnsMinWidthProperty);
        set => SetValue(ColumnsMinWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the grid width at which the interpolation reaches
    /// <see cref="MaxColumns"/>. Because the result is rounded, the count
    /// reaches <see cref="MaxColumns"/> before this width, halfway between the
    /// last two whole values. While this or <see cref="ColumnsMinWidth"/> is
    /// <see cref="double.NaN"/>, the column count does not follow the width.
    /// The default is <see cref="double.NaN"/>.
    /// </summary>
    public double ColumnsMaxWidth
    {
        get => (double)GetValue(ColumnsMaxWidthProperty);
        set => SetValue(ColumnsMaxWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the column count at <see cref="ColumnsMinWidth"/> and
    /// below, and while either column width is <see cref="double.NaN"/>. The
    /// default is <c>1</c>.
    /// </summary>
    public int MinColumns
    {
        get => (int)GetValue(MinColumnsProperty);
        set => SetValue(MinColumnsProperty, value);
    }

    /// <summary>
    /// Gets or sets the column count at <see cref="ColumnsMaxWidth"/> and
    /// above. The default is <c>3</c>.
    /// </summary>
    public int MaxColumns
    {
        get => (int)GetValue(MaxColumnsProperty);
        set => SetValue(MaxColumnsProperty, value);
    }

    /// <summary>
    /// Gets or sets the height compared against
    /// <see cref="HeightBreakpoints"/>. The default is
    /// <see cref="double.NaN"/>, which assumes unlimited height.
    /// </summary>
    public double ReferenceHeight
    {
        get => (double)GetValue(ReferenceHeightProperty);
        set => SetValue(ReferenceHeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the height thresholds that separate the size classes of
    /// adaptive items, compared against <see cref="ReferenceHeight"/>. The
    /// default is <c>"0;800"</c>; <see langword="null"/> also resolves to it.
    /// </summary>
    public BreakpointSet? HeightBreakpoints
    {
        get => (BreakpointSet?)GetValue(HeightBreakpointsProperty);
        set => SetValue(HeightBreakpointsProperty, value);
    }

    /// <summary>
    /// Gets the column count currently in effect. The default is <c>1</c>,
    /// until the column count is first computed.
    /// </summary>
    public int ColumnCount => (int)GetValue(ColumnCountProperty);

    /// <inheritdoc />
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        // The values must be published even when no property changes from its
        // default (e.g. ReferenceHeight stays NaN), or items would fall back
        // to measuring themselves. UpdateColumns also publishes the length.
        UpdateBreakpoints();
        UpdateColumns();
    }

    /// <inheritdoc />
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);

        if (sizeInfo.WidthChanged)
        {
            UpdateColumns();
        }
    }

    private static bool IsValidOptionalLength(object value)
    {
        return value is double length
            && (
                double.IsNaN(length) || (double.IsFinite(length) && length >= 1)
            );
    }

    private static bool IsValidReferenceHeight(object value)
    {
        return value is double height
            && (
                double.IsNaN(height) || (double.IsFinite(height) && height >= 0)
            );
    }

    private static bool IsValidColumnCount(object value)
    {
        return value is int count && count >= 1;
    }

    private static void OnColumnInputChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((MetricGrid)d).UpdateColumns();
    }

    private static void OnReferenceHeightChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((MetricGrid)d).UpdateLength();
    }

    private static void OnHeightBreakpointsChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((MetricGrid)d).UpdateBreakpoints();
    }

    private void UpdateBreakpoints()
    {
        SetValue(
            PublishedBreakpointsProperty,
            HeightBreakpoints ?? BreakpointSet.Default
        );
    }

    private void UpdateLength()
    {
        // A single column stacks the items vertically, which is the tallest
        // footer, so it is always compact.
        double length;

        if (ColumnCount == 1)
        {
            length = AlwaysCompactLength;
        }
        else if (double.IsNaN(ReferenceHeight))
        {
            length = UnboundedLength;
        }
        else
        {
            length = ReferenceHeight;
        }

        SetValue(PublishedLengthProperty, length);
    }

    private void UpdateColumns()
    {
        SetValue(ColumnCountPropertyKey, ComputeColumnCount());

        // ColumnCount is an input of the length.
        UpdateLength();
    }

    private int ComputeColumnCount()
    {
        // Without both bounds there is nothing to interpolate against.
        if (double.IsNaN(ColumnsMinWidth) || double.IsNaN(ColumnsMaxWidth))
        {
            return MinColumns;
        }

        string parameter = FormattableString.Invariant(
            $"SourceMin={ColumnsMinWidth};SourceMax={ColumnsMaxWidth};TargetMin={MinColumns};TargetMax={MaxColumns};Round=true"
        );

        object result = Interpolation.Convert(
            ActualWidth,
            typeof(double),
            parameter,
            CultureInfo.InvariantCulture
        );

        return result is double columns ? (int)columns : MinColumns;
    }
}

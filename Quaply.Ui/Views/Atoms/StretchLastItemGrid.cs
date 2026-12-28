using System.Windows;
using System.Windows.Controls;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A presentational atom that arranges its children in a uniform grid and
/// stretches the last child across the cells left in its row.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only places the children it is given: it has no paging and no
/// filtering. Children whose <see cref="UIElement.Visibility"/> is
/// <see cref="Visibility.Collapsed"/> take no cell.
/// </para>
/// <para>
/// All cells have the same size. Only the last child is stretched: when the
/// last row is not full, it spans every remaining column of that row, so a
/// lone last child fills the whole row. A full last row is left unchanged.
/// When the available width is infinite, the cell width is that of the widest
/// child.
/// </para>
/// <para>
/// The control derives from <see cref="Panel"/>, so it has no
/// <see cref="ControlTemplate"/> and adds no visual element of its own.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;atoms:StretchLastItemGrid Columns="3"&gt;
///   &lt;Button Content="First" /&gt;
///   &lt;Button Content="Second" /&gt;
///   &lt;Button Content="Third" /&gt;
///   &lt;Button Content="Fourth" /&gt;
/// &lt;/atoms:StretchLastItemGrid&gt;
/// </code>
/// </remarks>
public sealed class StretchLastItemGrid : Panel
{
    /// <summary>
    /// Identifies the <see cref="Columns"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ColumnsProperty =
        DependencyProperty.Register(
            nameof(Columns),
            typeof(int),
            typeof(StretchLastItemGrid),
            new FrameworkPropertyMetadata(
                1,
                FrameworkPropertyMetadataOptions.AffectsMeasure
                    | FrameworkPropertyMetadataOptions.AffectsArrange
            ),
            IsValidColumns
        );

    /// <summary>
    /// Gets or sets the number of columns. The default is <c>1</c>.
    /// </summary>
    public int Columns
    {
        get => (int)GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        List<UIElement> items = GetItems();

        if (items.Count == 0)
        {
            return default;
        }

        int columns = Columns;
        int rows = GetRowCount(items.Count, columns);
        bool unboundedWidth = double.IsInfinity(availableSize.Width);

        double cellHeightLimit = double.IsInfinity(availableSize.Height)
            ? double.PositiveInfinity
            : availableSize.Height / rows;

        double cellWidth = unboundedWidth ? 0 : availableSize.Width / columns;
        double maxHeight = 0;

        for (int i = 0; i < items.Count; i++)
        {
            int span = GetSpan(i, items.Count, columns);

            items[i]
                .Measure(
                    new Size(
                        unboundedWidth
                            ? double.PositiveInfinity
                            : cellWidth * span,
                        cellHeightLimit
                    )
                );

            Size desired = items[i].DesiredSize;
            maxHeight = Math.Max(maxHeight, desired.Height);

            if (unboundedWidth)
            {
                // A spanning child needs its width shared by its columns.
                cellWidth = Math.Max(cellWidth, desired.Width / span);
            }
        }

        return new Size(cellWidth * columns, maxHeight * rows);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        List<UIElement> items = GetItems();

        if (items.Count == 0)
        {
            return finalSize;
        }

        int columns = Columns;
        int rows = GetRowCount(items.Count, columns);
        double cellWidth = finalSize.Width / columns;
        double cellHeight = finalSize.Height / rows;

        for (int i = 0; i < items.Count; i++)
        {
            int row = i / columns;
            int column = i % columns;
            int span = GetSpan(i, items.Count, columns);

            items[i]
                .Arrange(
                    new Rect(
                        column * cellWidth,
                        row * cellHeight,
                        span * cellWidth,
                        cellHeight
                    )
                );
        }

        return finalSize;
    }

    private static bool IsValidColumns(object value)
    {
        return value is int count && count >= 1;
    }

    private static int GetRowCount(int itemCount, int columns)
    {
        return (itemCount + columns - 1) / columns;
    }

    private static int GetSpan(int index, int itemCount, int columns)
    {
        // Only the last item stretches, across the columns left in its row.
        return index == itemCount - 1 ? columns - (index % columns) : 1;
    }

    private List<UIElement> GetItems()
    {
        List<UIElement> items = new(InternalChildren.Count);

        foreach (UIElement child in InternalChildren)
        {
            if (child.Visibility != Visibility.Collapsed)
            {
                items.Add(child);
            }
        }

        return items;
    }
}

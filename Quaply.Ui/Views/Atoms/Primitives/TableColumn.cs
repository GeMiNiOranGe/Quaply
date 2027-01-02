using System.Windows;

namespace Quaply.Ui.Views.Atoms.Primitives;

/// <summary>
/// One physical column of a <see cref="Table"/>: a header plus the way its
/// cell is rendered in every row.
/// </summary>
///
/// <remarks>
/// <para>
/// Concrete kinds are <see cref="TableTemplateColumn"/>.
/// </para>
/// <para>
/// A column that is the same in two size classes should be the <b>same
/// instance</b> (<c>StaticResource</c>).
/// </para>
/// </remarks>
public abstract class TableColumn : TableColumnBase
{
    /// <summary>
    /// Gets or sets the header content. The default is <see langword="null"/>.
    /// When only <see cref="HeaderTemplate"/> is set, the template's
    /// data context is this column.
    /// </summary>
    public object? Header { get; set; }

    /// <summary>
    /// Gets or sets the template used to display the header content. The
    /// default is <see langword="null"/>.
    /// </summary>
    public DataTemplate? HeaderTemplate { get; set; }

    /// <summary>
    /// Gets or sets the width of the column, as a pixel, star or <c>Auto</c>
    /// length. The default is one star. An <c>Auto</c> column is as wide as its
    /// widest cell among the header and the rows currently realized by the
    /// table; because rows are virtualized, that width can change while
    /// scrolling.
    /// </summary>
    public GridLength Width { get; set; } = new(1, GridUnitType.Star);

    /// <summary>
    /// Gets or sets the minimum width of the column. The default is <c>0</c>.
    /// </summary>
    public double MinWidth { get; set; }

    /// <summary>
    /// Gets or sets the space around the cell content and the header content.
    /// The default is <c>8,0,8,0</c>.
    /// </summary>
    public Thickness Padding { get; set; } = new(8, 0, 8, 0);

    /// <summary>
    /// Gets or sets the horizontal alignment of the cell and of the header
    /// content. The default is <see cref="HorizontalAlignment.Stretch"/>.
    /// </summary>
    public HorizontalAlignment HorizontalContentAlignment { get; set; } =
        HorizontalAlignment.Stretch;

    // Internal on purpose: only this assembly defines kinds of column.
    internal abstract UIElement CreateCell();

    internal sealed override IReadOnlyList<TableColumn> Resolve(double width)
    {
        return [this];
    }
}

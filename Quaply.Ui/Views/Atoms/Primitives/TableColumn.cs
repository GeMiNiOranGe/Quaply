using System.Windows;

namespace Quaply.Ui.Views.Atoms.Primitives;

/// <summary>
/// One physical column of a <see cref="Table"/>: a header plus the way its
/// cell is rendered in every row. Concrete kinds are
/// <see cref="TableTemplateColumn"/>.
/// <para>
/// <see cref="Width"/> may be a pixel, star or <c>Auto</c> length. An
/// <c>Auto</c> column is as wide as its widest cell among the header and the
/// rows currently realized by the table; because rows are virtualized, that
/// width can change while scrolling.
/// </para>
/// <para>
/// A column that is the same in two size classes should be the <b>same
/// instance</b> (<c>StaticResource</c>).
/// </para>
/// </summary>
public abstract class TableColumn : TableColumnBase
{
    /// <summary>
    /// Header content. When only <see cref="HeaderTemplate"/> is set, the
    /// template's data context is this column.
    /// </summary>
    public object? Header { get; set; }

    public DataTemplate? HeaderTemplate { get; set; }

    /// <summary>
    /// Pixel, star or <c>Auto</c> width. The default is one star.
    /// </summary>
    public GridLength Width { get; set; } = new(1, GridUnitType.Star);

    public double MinWidth { get; set; }

    /// <summary>
    /// Space around the cell content (and the header content).
    /// </summary>
    public Thickness Padding { get; set; } = new(8, 0, 8, 0);

    /// <summary>
    /// Horizontal alignment of the cell and of the header content.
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

using System.Windows;
using Quaply.Ui.Views.Atoms.Primitives;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// The content of one row: a cell per column, each bound to the row's item.
/// </summary>
///
/// <remarks>
/// <para>
/// One cell element per column is the whole visual cost of a row; there are no
/// per-cell containers.
/// </para>
/// </remarks>
internal sealed class TableBodyRow : TableRowBase
{
    protected override UIElement CreateCell(TableColumn column)
    {
        return column.CreateCell();
    }
}

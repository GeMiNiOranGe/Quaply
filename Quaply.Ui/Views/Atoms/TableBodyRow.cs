using System.Windows;
using Quaply.Ui.Views.Atoms.Primitives;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// The content of one row: a cell per column, each bound to the row's item.
/// One cell element per column is the whole visual cost of a row; there are
/// no per-cell containers.
/// </summary>
internal sealed class TableBodyRow : TableRowBase
{
    protected override UIElement CreateCell(TableColumn column)
    {
        return column.CreateCell();
    }
}

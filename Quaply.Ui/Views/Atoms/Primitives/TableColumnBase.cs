using System.Windows;

namespace Quaply.Ui.Views.Atoms.Primitives;

/// <summary>
/// Common base of the items accepted by <see cref="Table.Columns"/>:
/// a fixed <see cref="TableColumn"/>, or an <see cref="AdaptiveTableColumn"/>
/// that resolves to one or several of them depending on the width.
/// </summary>
public abstract class TableColumnBase : DependencyObject
{
    // Internal on purpose: only this assembly defines kinds of column.
    internal abstract IReadOnlyList<TableColumn> Resolve(double width);
}

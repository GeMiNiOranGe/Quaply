using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.Views.Atoms.Primitives;

/// <summary>
/// A grid that lays out one cell per <see cref="TableColumn"/>.
/// </summary>
///
/// <remarks>
/// <para>
/// The header and every row use the same column list, so their widths always
/// line up. The grid is rebuilt only when <see cref="Columns"/> changes (a
/// size-class change), never when a row is recycled.
/// </para>
/// </remarks>
[DependencyProperty<IReadOnlyList<TableColumn>>(
    "Columns",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="Columns"/> dependency property.
        </summary>
        """,
    PropertyXmlDocumentation = """
        <summary>
        Gets or sets the columns to lay out. The default is <see langword="null"/>.
        </summary>
        """
)]
internal abstract partial class TableRowBase : Grid
{
    protected abstract UIElement CreateCell(TableColumn column);

    partial void OnColumnsChanged()
    {
        Rebuild();
    }

    private void Rebuild()
    {
        Children.Clear();
        ColumnDefinitions.Clear();

        if (Columns is null)
        {
            return;
        }

        for (int i = 0; i < Columns.Count; i++)
        {
            TableColumn column = Columns[i];

            ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width = column.Width,
                    MinWidth = column.MinWidth,
                    // Auto columns share one width across the header and every row.
                    SharedSizeGroup = column.Width.IsAuto
                        ? $"TableColumn{i}"
                        : null,
                }
            );

            UIElement cell = CreateCell(column);
            SetColumn(cell, i);
            Children.Add(cell);
        }
    }
}

using System.Windows;
using System.Windows.Controls;

namespace Quaply.Ui.Views.Atoms.Primitives;

/// <summary>
/// A grid that lays out one cell per <see cref="TableColumn"/>. The header and
/// every row use the same column list, so their widths always line up.
/// Rebuilt only when <see cref="Columns"/> changes (a size-class change), never
/// when a row is recycled.
/// </summary>
internal abstract class TableRowBase : Grid
{
    /// <summary>
    /// Identifies the <see cref="Columns"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ColumnsProperty =
        DependencyProperty.Register(
            nameof(Columns),
            typeof(IReadOnlyList<TableColumn>),
            typeof(TableRowBase),
            new PropertyMetadata(null, OnColumnsChanged)
        );

    /// <summary>
    /// Gets or sets the columns to lay out. The default is
    /// <see langword="null"/>.
    /// </summary>
    public IReadOnlyList<TableColumn>? Columns
    {
        get => (IReadOnlyList<TableColumn>?)GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    protected abstract UIElement CreateCell(TableColumn column);

    private static void OnColumnsChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((TableRowBase)d).Rebuild();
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

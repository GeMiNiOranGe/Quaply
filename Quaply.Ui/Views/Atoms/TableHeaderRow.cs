using System.Windows;
using System.Windows.Controls;
using Quaply.Ui.Views.Atoms.Primitives;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// The header row: a cell per column showing its header content.
/// </summary>
internal sealed class TableHeaderRow : TableRowBase
{
    protected override UIElement CreateCell(TableColumn column)
    {
        if (column.Header is null && column.HeaderTemplate is null)
        {
            return new Border();
        }

        return new ContentPresenter
        {
            // Never null, so a template-only header is still instantiated.
            Content = column.Header ?? column,
            ContentTemplate = column.HeaderTemplate,
            HorizontalAlignment = column.HorizontalContentAlignment,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = column.Padding,
        };
    }
}

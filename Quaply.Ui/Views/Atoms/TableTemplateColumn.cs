using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Quaply.Ui.Views.Atoms.Primitives;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A <see cref="TableColumn"/> whose cell is rendered by
/// <see cref="CellTemplate"/>. The <see cref="Table"/> counterpart of
/// <c>DataGridTemplateColumn</c>.
/// </summary>
public sealed class TableTemplateColumn : TableColumn
{
    // Empty path = the data context (the row's item). A Binding can be shared.
    private static readonly Binding ItemBinding = new();

    /// <summary>
    /// Template of the cell. Its data context is the row's item. Required.
    /// </summary>
    public DataTemplate? CellTemplate { get; set; }

    internal override UIElement CreateCell()
    {
        if (CellTemplate is null)
        {
            throw new InvalidOperationException(
                $"TableTemplateColumn '{Header}' needs a CellTemplate."
            );
        }

        ContentPresenter presenter = new()
        {
            ContentTemplate = CellTemplate,
            HorizontalAlignment = HorizontalContentAlignment,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = Padding,
        };

        presenter.SetBinding(ContentPresenter.ContentProperty, ItemBinding);
        return presenter;
    }
}

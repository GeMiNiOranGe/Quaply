using System.Windows;
using System.Windows.Controls;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A presentational atom that displays one row container of a
/// <see cref="Table"/>.
/// </summary>
///
/// <remarks>
/// <para>
/// The control adds no behavior of its own. It gives the row container a name
/// in the same family as <see cref="Table"/> so it can be restyled apart from
/// a plain <see cref="ListViewItem"/>.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
/// </remarks>
public sealed class TableItem : ListViewItem
{
    static TableItem()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(TableItem),
            new FrameworkPropertyMetadata(typeof(TableItem))
        );
    }
}

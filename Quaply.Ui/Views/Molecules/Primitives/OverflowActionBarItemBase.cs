using System.Windows;

namespace Quaply.Ui.Views.Molecules.Primitives;

/// <summary>
/// Common base of the entries accepted by
/// <see cref="OverflowActionBar.Items"/>: an
/// <see cref="OverflowActionBarItem"/> or an
/// <see cref="OverflowActionBarSeparator"/>.
/// </summary>
///
/// <remarks>
/// <para>
/// Entries are shared by many bars, so they are plain
/// <see cref="DependencyObject"/>s without a visual representation. The bar
/// creates the buttons and menu entries that show them, and gives each of
/// them a copy of the icon prototype.
/// </para>
/// </remarks>
public abstract class OverflowActionBarItemBase : DependencyObject
{
    // Internal on purpose: only this assembly defines kinds of entry.
    internal OverflowActionBarItemBase() { }
}

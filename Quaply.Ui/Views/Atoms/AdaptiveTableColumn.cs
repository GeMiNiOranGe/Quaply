using Quaply.Ui.Foundations;
using Quaply.Ui.Views.Atoms.Primitives;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// One <i>logical</i> column of a <see cref="Table"/>: it resolves to zero, one
/// or several physical <see cref="TableColumn"/>s depending on the width.
/// </summary>
///
/// <remarks>
/// <para>
/// <see cref="Breakpoints"/> select the size class, and the matching
/// <see cref="Compact"/>, <see cref="Medium"/> or <see cref="Expanded"/> list
/// supplies the columns.
/// </para>
/// </remarks>
public sealed class AdaptiveTableColumn : TableColumnBase
{
    /// <summary>
    /// Gets or sets the breakpoints that select a column layout. The default is
    /// <see langword="null"/>, which uses <see cref="BreakpointSet.Default"/>.
    /// </summary>
    public BreakpointSet? Breakpoints { get; set; }

    /// <summary>
    /// Gets the columns displayed in the compact layout. The default is an
    /// empty list.
    /// </summary>
    public List<TableColumn> Compact { get; } = [];

    /// <summary>
    /// Gets the columns displayed in the medium layout. The default is an empty
    /// list, which reuses <see cref="Compact"/>.
    /// </summary>
    public List<TableColumn> Medium { get; } = [];

    /// <summary>
    /// Gets the columns displayed in the expanded layout. The default is an
    /// empty list, which reuses <see cref="Medium"/>.
    /// </summary>
    public List<TableColumn> Expanded { get; } = [];

    internal override IReadOnlyList<TableColumn> Resolve(double width)
    {
        SizeClass sizeClass = (Breakpoints ?? BreakpointSet.Default).Resolve(
            width
        );

        return sizeClass switch
        {
            SizeClass.Expanded => Expanded.Count > 0 ? Expanded
            : Medium.Count > 0 ? Medium
            : Compact,
            SizeClass.Medium => Medium.Count > 0 ? Medium : Compact,
            _ => Compact,
        };
    }
}

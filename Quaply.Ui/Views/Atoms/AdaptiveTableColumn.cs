using Quaply.Ui.Foundations;
using Quaply.Ui.Views.Atoms.Primitives;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// One <i>logical</i> column of an <see cref="Table"/>: it resolves
/// to zero, one or several physical <see cref="TableColumn"/>s depending on the
/// width. The <see cref="Table"/> counterpart of
/// <see cref="AdaptiveColumn"/>: a <see cref="Breakpoints"/> plus
/// Compact / Medium / Expanded slots, same downward fallback
/// (Expanded -> Medium -> Compact).
/// </summary>
public sealed class AdaptiveTableColumn : TableColumnBase
{
    /// <summary>
    /// Same type as <c>AdaptiveContent.Breakpoints</c>: <c>Breakpoints="0;800;1040"</c>.
    /// Defaults to <see cref="BreakpointSet.Default"/>.
    /// </summary>
    public BreakpointSet? Breakpoints { get; set; }

    public List<TableColumn> Compact { get; } = [];

    public List<TableColumn> Medium { get; } = [];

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

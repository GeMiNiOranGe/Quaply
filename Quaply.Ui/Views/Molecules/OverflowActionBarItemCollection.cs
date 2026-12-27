using System.Collections.ObjectModel;
using Quaply.Ui.Views.Molecules.Primitives;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// An ordered collection of entries for
/// <see cref="OverflowActionBar.Items"/>, declarable in XAML.
/// </summary>
public sealed class OverflowActionBarItemCollection
    : Collection<OverflowActionBarItemBase> { }

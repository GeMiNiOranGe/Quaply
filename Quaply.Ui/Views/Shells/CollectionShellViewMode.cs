namespace Quaply.Ui.Views.Shells;

/// <summary>
/// Specifies how a <see cref="CollectionShell"/> lays out its body content.
/// </summary>
public enum CollectionShellViewMode
{
    /// <summary>
    /// The body shows the table content, wrapped in a card surface.
    /// </summary>
    Table,

    /// <summary>
    /// The body shows the card content directly, without a card surface.
    /// </summary>
    Card,
}

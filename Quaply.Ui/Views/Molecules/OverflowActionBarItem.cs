using System.Windows;
using System.Windows.Input;
using Quaply.Ui.Foundations;
using Quaply.Ui.Views.Molecules.Primitives;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// One action of an <see cref="OverflowActionBar"/>: it is shown as an
/// icon-only button or, when the width is small, as an entry of the menu.
/// </summary>
///
/// <remarks>
/// <para>
/// An item is not an element, so it cannot reach the view model of its page
/// by itself; bind <see cref="Command"/> through a binding proxy. The item
/// has no parameter of its own: the bar passes its own
/// <see cref="OverflowActionBar.CommandParameter"/>.
/// </para>
/// <para>
/// <see cref="Label"/> is the tooltip and the accessible name of the button,
/// and the header of the menu entry. <see cref="Icon"/> is only a prototype:
/// the bar gives every button and menu entry its own copy.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:OverflowActionBarItem
///   Command="{Binding Data.RenameCommand, Source={StaticResource Proxy}}"
///   Icon="{ui:SymbolIcon Edit24}"
///   Label="Rename"
///   MinSizeClass="Medium" /&gt;
/// </code>
/// </remarks>
public sealed class OverflowActionBarItem : OverflowActionBarItemBase
{
    /// <summary>
    /// Identifies the <see cref="Label"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(
            nameof(Label),
            typeof(string),
            typeof(OverflowActionBarItem),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="Icon"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(
            nameof(Icon),
            typeof(IconElement),
            typeof(OverflowActionBarItem),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="Command"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.Register(
            nameof(Command),
            typeof(ICommand),
            typeof(OverflowActionBarItem),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="IsDestructive"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsDestructiveProperty =
        DependencyProperty.Register(
            nameof(IsDestructive),
            typeof(bool),
            typeof(OverflowActionBarItem),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="MinSizeClass"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MinSizeClassProperty =
        DependencyProperty.Register(
            nameof(MinSizeClass),
            typeof(SizeClass),
            typeof(OverflowActionBarItem),
            new PropertyMetadata(SizeClass.Compact)
        );

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the button, and the
    /// header of the menu entry. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon prototype copied into the button and the menu
    /// entry. The default is <see langword="null"/>.
    /// </summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Gets or sets the command invoked by the button or the menu entry. The
    /// item is shown disabled while this is <see langword="null"/>. The
    /// default is <see langword="null"/>.
    /// </summary>
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the item is drawn with the critical foreground.
    /// It does not affect where the item is placed. The default is
    /// <see langword="false"/>.
    /// </summary>
    public bool IsDestructive
    {
        get => (bool)GetValue(IsDestructiveProperty);
        set => SetValue(IsDestructiveProperty, value);
    }

    /// <summary>
    /// Gets or sets the smallest size class at which the item is shown as a
    /// button; below it the item is listed in the menu. The default is
    /// <see cref="SizeClass.Compact"/>, which always shows a button.
    /// </summary>
    public SizeClass MinSizeClass
    {
        get => (SizeClass)GetValue(MinSizeClassProperty);
        set => SetValue(MinSizeClassProperty, value);
    }
}

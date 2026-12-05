using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays an optional icon, title,
/// description and action area.
/// </summary>
///
/// <remarks>
/// <para>
/// The control does not decide when it is shown or which actions apply.
/// The consumer binds <see cref="UIElement.Visibility"/> and controls the
/// visibility of the content placed in <see cref="Actions"/>.
/// </para>
/// <para>
/// Every part is optional. An area whose value is empty or <see langword="null"/>
/// is collapsed together with its spacing.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:EmptyState
///   Title="{Binding TitleText}"
///   Description="{Binding DescriptionText}"
///   Icon="{ui:SymbolIcon Icon24}"
///   Visibility="{Binding HasItems, Converter={converters:InverseBooleanToVisibilityConverter}}"
/// &gt;
///   &lt;ui:Button Command="{Binding GoToNextCommand}" Content="Continue" /&gt;
/// &lt;/molecules:EmptyState&gt;
/// </code>
/// </remarks>
[ContentProperty(nameof(Actions))]
public class EmptyState : Control
{
    static EmptyState()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(EmptyState),
            new FrameworkPropertyMetadata(typeof(EmptyState))
        );
    }

    /// <summary>
    /// Identifies the <see cref="Icon"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(
            nameof(Icon),
            typeof(IconElement),
            typeof(EmptyState),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="Title"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(
            nameof(Title),
            typeof(string),
            typeof(EmptyState),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="Description"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty DescriptionProperty =
        DependencyProperty.Register(
            nameof(Description),
            typeof(string),
            typeof(EmptyState),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="Actions"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ActionsProperty =
        DependencyProperty.Register(
            nameof(Actions),
            typeof(object),
            typeof(EmptyState),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Gets or sets the icon displayed above the title. The default is
    /// <see langword="null"/>, in which case the icon area is collapsed.
    /// </summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Gets or sets the headline text. The default is
    /// <see cref="string.Empty"/>, in which case the title area is collapsed.
    /// </summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Gets or sets the secondary text shown below <see cref="Title"/>. The
    /// default is <see cref="string.Empty"/>, in which case the description
    /// area is collapsed.
    /// </summary>
    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown below the description, usually buttons.
    /// The default is <see langword="null"/>, in which case the action area is
    /// collapsed. Wrap several elements in a panel, because this is a single
    /// object.
    /// </summary>
    public object? Actions
    {
        get => GetValue(ActionsProperty);
        set => SetValue(ActionsProperty, value);
    }
}

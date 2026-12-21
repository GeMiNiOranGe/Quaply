using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a title with a trailing slot for
/// arbitrary content.
/// </summary>
///
/// <remarks>
/// <para>
/// The control does not arrange or space the content placed in
/// <see cref="Actions"/>. To show several elements, the consumer supplies a
/// single layout container such as a <see cref="StackPanel"/>.
/// </para>
/// <para>
/// Content written between the opening and closing tags in XAML is assigned
/// to <see cref="Actions"/>. <see cref="Title"/> is empty and
/// <see cref="Actions"/> is <see langword="null"/> by default, so nothing is
/// displayed until the consumer sets them.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:TitleToolbar Title="Summary"&gt;
///   &lt;StackPanel Orientation="Horizontal"&gt;
///     &lt;ui:Button Command="{Binding GoToNextCommand}" /&gt;
///     &lt;ui:Button Margin="8,0,0,0" Command="{Binding CloseCommand}" /&gt;
///   &lt;/StackPanel&gt;
/// &lt;/molecules:TitleToolbar&gt;
/// </code>
/// </remarks>
[ContentProperty(nameof(Actions))]
public class TitleToolbar : Control
{
    static TitleToolbar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(TitleToolbar),
            new FrameworkPropertyMetadata(typeof(TitleToolbar))
        );
    }

    /// <summary>
    /// Identifies the <see cref="Title"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(
            nameof(Title),
            typeof(string),
            typeof(TitleToolbar),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="Actions"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ActionsProperty =
        DependencyProperty.Register(
            nameof(Actions),
            typeof(object),
            typeof(TitleToolbar),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Gets or sets the text displayed as the title. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Gets or sets the content displayed after the title. The default is
    /// <see langword="null"/>.
    /// </summary>
    public object? Actions
    {
        get => GetValue(ActionsProperty);
        set => SetValue(ActionsProperty, value);
    }
}

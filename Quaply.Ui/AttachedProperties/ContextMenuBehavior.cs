using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.AttachedProperties;

/// <summary>
/// Opens the context menu of a button when it is clicked.
/// </summary>
///
/// <remarks>
/// <para>
/// The behavior applies only to <see cref="Button"/> elements, and the button
/// must have a <see cref="ContextMenu"/>. The menu opens with the button as its
/// placement target.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;Button behaviors:ContextMenuBehavior.OpenOnClick="True"&gt;
///   &lt;Button.ContextMenu&gt;
///     &lt;ContextMenu&gt;
///       &lt;MenuItem Header="First" /&gt;
///     &lt;/ContextMenu&gt;
///   &lt;/Button.ContextMenu&gt;
/// &lt;/Button&gt;
/// </code>
/// </remarks>
[AttachedDependencyProperty<bool, DependencyObject>(
    "OpenOnClick",
    XmlDocumentation = """
        <summary>
        Identifies the OpenOnClick attached dependency property.
        </summary>
        """,
    GetterXmlDocumentation = """
        <summary>
        Gets whether clicking the button opens its context menu. The default is
        <see langword="false"/>. It has an effect only on a
        <see cref="Button"/>.
        </summary>
        """
)]
public static partial class ContextMenuBehavior
{
    static partial void OnOpenOnClickChanged(
        DependencyObject dependencyObject,
        bool newValue
    )
    {
        if (dependencyObject is not Button button)
        {
            return;
        }

        if (newValue)
        {
            button.Click += OnButtonClick;
        }
        else
        {
            button.Click -= OnButtonClick;
        }
    }

    private static void OnButtonClick(object sender, RoutedEventArgs e)
    {
        Button button = (Button)sender;
        button.ContextMenu.PlacementTarget = button;
        button.ContextMenu.IsOpen = true;
    }
}

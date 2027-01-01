using System.Windows;
using System.Windows.Controls;
using DependencyPropertyGenerator;

namespace Quaply.Ui.AttachedProperties;

[AttachedDependencyProperty<bool, DependencyObject>(
    "OpenOnClick",
    XmlDocumentation = """
        <summary>
        Identifies the <see cref="OpenOnClick"/> dependency property.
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

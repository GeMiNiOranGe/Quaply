using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DependencyPropertyGenerator;
using Quaply.Ui.Interfaces;

namespace Quaply.Ui.AttachedProperties;

/// <summary>
/// Keeps a list's checkbox column (<see cref="ISelectableItem.IsSelected"/>) in
/// sync with its native row selection (click / Ctrl+Click / Shift+Click), and
/// optionally wires up a "Select All" header checkbox. The
/// <see cref="ListBox"/> (so <c>ListView</c>) counterpart of
/// <c>DataGridMultiSelectBehavior</c>.
/// <para>
/// Unlike a DataGrid row, a list item does not select itself when the click
/// lands on a control that handles the mouse (a CheckBox, a Button). So a click
/// on a row's checkbox only toggles that checkbox (its own command refreshes
/// the derived state), and a click on an action button does not change the
/// selection at all.
/// </para>
/// <code>
/// &lt;atoms:Table
///   behaviors:ListViewMultiSelectBehavior.IsEnabled="True"
///   behaviors:ListViewMultiSelectBehavior.AfterSyncCommand="{Binding ToggleSelectionCommand}"
/// /&gt;
///
/// &lt;CheckBox
///   behaviors:ListViewMultiSelectBehavior.SelectAllFor="{Binding ...}"
///   IsChecked="{Binding IsAllSelected}"
///   IsThreeState="True"
/// /&gt;
/// </code>
/// Items must implement <see cref="ISelectableItem"/>.
/// </summary>
[AttachedDependencyProperty<bool, DependencyObject>(
    "IsEnabled",
    XmlDocumentation = """
        <summary>
        Identifies the IsEnabled attached dependency property.
        </summary>
        """
)]
[AttachedDependencyProperty<ICommand, DependencyObject>(
    "AfterSyncCommand",
    XmlDocumentation = """
        <summary>
        Identifies the AfterSyncCommand attached dependency property.
        </summary>
        """
)]
[AttachedDependencyProperty<ListBox, DependencyObject>(
    "SelectAllFor",
    XmlDocumentation = """
        <summary>
        Identifies the SelectAllFor attached dependency property.
        </summary>
        """
)]
public static partial class ListViewMultiSelectBehavior
{
    private enum SelectionGesture
    {
        None,
        Ctrl,
        Shift,
    }

    // Per-list state in a ConditionalWeakTable, so a Dictionary keyed by the
    // list never keeps it (and its page) alive across navigations.
    private sealed class ListState
    {
        public SelectionGesture Gesture;
        public bool IsSyncingFromHeader;
    }

    private static readonly ConditionalWeakTable<ListBox, ListState> _states =
    [];

    // Invoked after every sync so the owning ViewModel can refresh derived
    // state (SelectedCount, IsAllSelected, ...). A command keeps the behavior
    // ViewModel-agnostic.
    static partial void OnIsEnabledChanged(
        DependencyObject dependencyObject,
        bool newValue
    )
    {
        if (dependencyObject is not ListBox list)
        {
            return;
        }

        if (newValue)
        {
            list.PreviewMouseLeftButtonDown += OnPreviewMouseLeftButtonDown;
            list.SelectionChanged += OnSelectionChanged;
        }
        else
        {
            list.PreviewMouseLeftButtonDown -= OnPreviewMouseLeftButtonDown;
            list.SelectionChanged -= OnSelectionChanged;
            _states.Remove(list);
        }
    }

    static partial void OnSelectAllForChanged(
        DependencyObject dependencyObject,
        ListBox? newValue
    )
    {
        if (dependencyObject is not CheckBox checkBox)
        {
            return;
        }

        checkBox.Click -= OnSelectAllCheckBoxClick;

        if (newValue is not null)
        {
            checkBox.Click += OnSelectAllCheckBoxClick;
        }
    }

    private static void OnSelectAllCheckBoxClick(
        object sender,
        RoutedEventArgs e
    )
    {
        CheckBox checkBox = (CheckBox)sender;
        ListBox? list = GetSelectAllFor(checkBox);

        if (list is null)
        {
            return;
        }

        // Indeterminate is reserved for the ViewModel's partial-selection
        // state. If a user click produces null, reset it to false.
        checkBox.IsChecked ??= false;

        // Mirror the header checkbox onto the list's own selection too.
        ListState state = _states.GetOrCreateValue(list);
        state.IsSyncingFromHeader = true;

        try
        {
            if (checkBox.IsChecked == true)
            {
                list.SelectAll();
            }
            else
            {
                list.UnselectAll();
            }
        }
        finally
        {
            state.IsSyncingFromHeader = false;
        }
    }

    // --- Core selection logic (driven by IsEnabled) ---

    private static void OnPreviewMouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e
    )
    {
        ListBox list = (ListBox)sender;
        ListState state = _states.GetOrCreateValue(list);

        bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) != 0;
        bool shift = (Keyboard.Modifiers & ModifierKeys.Shift) != 0;

        state.Gesture =
            shift ? SelectionGesture.Shift
            : ctrl ? SelectionGesture.Ctrl
            : SelectionGesture.None;
    }

    private static void OnSelectionChanged(
        object sender,
        SelectionChangedEventArgs e
    )
    {
        // SelectionChanged bubbles: ignore the ones raised by a selector nested
        // in a cell (e.g. a ComboBox).
        if (!ReferenceEquals(e.OriginalSource, sender))
        {
            return;
        }

        ListBox list = (ListBox)sender;
        ListState state = _states.GetOrCreateValue(list);

        if (state.IsSyncingFromHeader)
        {
            return;
        }

        switch (state.Gesture)
        {
            case SelectionGesture.None:
            {
                // Plain click: start fresh, clear every checkbox. The clicked
                // row still shows selected via the native selection.
                foreach (
                    ISelectableItem item in list.Items.OfType<ISelectableItem>()
                )
                {
                    item.IsSelected = false;
                }
                break;
            }
            case SelectionGesture.Ctrl:
            {
                // Ctrl+Click only toggles the row(s) that just changed.
                foreach (
                    ISelectableItem item in e.RemovedItems.OfType<ISelectableItem>()
                )
                {
                    item.IsSelected = false;
                }

                foreach (
                    ISelectableItem item in e.AddedItems.OfType<ISelectableItem>()
                )
                {
                    item.IsSelected = true;
                }
                break;
            }
            case SelectionGesture.Shift:
            {
                // Shift+Click redefines the whole range from the anchor: resync
                // every checkbox against the current selection.
                foreach (
                    ISelectableItem item in list.Items.OfType<ISelectableItem>()
                )
                {
                    item.IsSelected = list.SelectedItems.Contains(item);
                }
                break;
            }
        }

        GetAfterSyncCommand(list)?.Execute(null);
    }
}

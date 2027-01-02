using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DependencyPropertyGenerator;
using Quaply.Ui.Interfaces;

namespace Quaply.Ui.AttachedProperties;

/// <summary>
/// Keeps the checkbox column of a list in sync with its native row selection.
/// </summary>
///
/// <remarks>
/// <para>
/// The sync follows click, Ctrl+Click and Shift+Click, and can also wire up a
/// "Select All" header checkbox. This is the <see cref="ListBox"/> (so
/// <c>ListView</c>) counterpart of <c>DataGridMultiSelectBehavior</c>. Items
/// must implement <see cref="ISelectableItem"/>; its
/// <see cref="ISelectableItem.IsSelected"/> property drives the checkbox
/// column.
/// </para>
/// <para>
/// Unlike a DataGrid row, a list item does not select itself when the click
/// lands on a control that handles the mouse (a CheckBox, a Button). So a click
/// on a row's checkbox only toggles that checkbox (its own command refreshes
/// the derived state), and a click on an action button does not change the
/// selection at all.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;atoms:Table
///   behaviors:ListViewMultiSelectBehavior.IsEnabled="True"
///   behaviors:ListViewMultiSelectBehavior.AfterSyncCommand="{Binding ToggleSelectionCommand}"
/// /&gt;
///
/// &lt;CheckBox
///   behaviors:ListViewMultiSelectBehavior.SelectAllFor="{Binding ElementName=ItemsList}"
///   IsChecked="{Binding IsAllSelected}"
///   IsThreeState="True"
/// /&gt;
/// </code>
/// </remarks>
[AttachedDependencyProperty<bool, DependencyObject>(
    "IsEnabled",
    XmlDocumentation = """
        <summary>
        Identifies the IsEnabled attached dependency property.
        </summary>
        """,
    GetterXmlDocumentation = """
        <summary>
        Gets whether the selection sync is enabled on the list. The default is
        <see langword="false"/>. It has an effect only on a
        <see cref="ListBox"/>.
        </summary>
        """
)]
[AttachedDependencyProperty<ICommand, DependencyObject>(
    "AfterSyncCommand",
    XmlDocumentation = """
        <summary>
        Identifies the AfterSyncCommand attached dependency property.
        </summary>
        """,
    GetterXmlDocumentation = """
        <summary>
        Gets the command executed with a <see langword="null"/> parameter after
        each selection change the behavior syncs, so the owner can refresh the
        state derived from the selection. The default is
        <see langword="null"/>. It is not executed for changes made by the
        "Select All" header checkbox.
        </summary>
        """
)]
[AttachedDependencyProperty<ListBox, DependencyObject>(
    "SelectAllFor",
    XmlDocumentation = """
        <summary>
        Identifies the SelectAllFor attached dependency property.
        </summary>
        """,
    GetterXmlDocumentation = """
        <summary>
        Gets the list that a checkbox selects or clears as a whole. The default
        is <see langword="null"/>. Set it on a <see cref="CheckBox"/>: clicking
        it selects every row or clears the selection, and an indeterminate
        result of the click is reset to unchecked.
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

        // A command keeps the behavior independent of any view model.
        GetAfterSyncCommand(list)?.Execute(null);
    }
}

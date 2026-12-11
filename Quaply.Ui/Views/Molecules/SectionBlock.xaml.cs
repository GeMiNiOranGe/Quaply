using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Quaply.Ui.Views.Molecules;

/// <summary>
/// A presentational molecule that displays a small title above a list of
/// items, or an empty text when none of the items is displayed.
/// </summary>
///
/// <remarks>
/// <para>
/// The control does not draw dividers or spacing between its items.
/// </para>
/// <para>
/// The section is considered empty when it has no items, or when every item
/// is a <see cref="UIElement"/> whose <see cref="UIElement.Visibility"/> is
/// <see cref="Visibility.Collapsed"/>. Items that are not a
/// <see cref="UIElement"/> always count as displayed, and
/// <see cref="Visibility.Hidden"/> is not treated as empty. Emptiness is
/// re-evaluated when items are added or removed and when the visibility of an
/// item changes. <see cref="EmptyText"/> is empty by default, so an empty
/// section shows only its header.
/// </para>
/// <para>
/// The visual structure lives in the default
/// <see cref="ControlTemplate"/> (Themes/Generic.xaml) and can be replaced by
/// the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;molecules:SectionBlock EmptyText="Nothing to show." Title="Summary"&gt;
///   &lt;TextBlock
///     Text="{Binding SummaryText}"
///     Visibility="{Binding SummaryText, Converter={converters:NullToVisibilityConverter}}"
///   /&gt;
/// &lt;/molecules:SectionBlock&gt;
/// </code>
/// </remarks>
public class SectionBlock : ItemsControl
{
    private static readonly DependencyPropertyDescriptor VisibilityDescriptor =
        DependencyPropertyDescriptor.FromProperty(
            VisibilityProperty,
            typeof(UIElement)
        );

    private readonly List<UIElement> _observedItems = [];

    static SectionBlock()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SectionBlock),
            new FrameworkPropertyMetadata(typeof(SectionBlock))
        );
    }

    /// <summary>
    /// Identifies the <see cref="Title"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(
            nameof(Title),
            typeof(string),
            typeof(SectionBlock),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Identifies the <see cref="EmptyText"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty EmptyTextProperty =
        DependencyProperty.Register(
            nameof(EmptyText),
            typeof(string),
            typeof(SectionBlock),
            new PropertyMetadata(string.Empty)
        );

    private static readonly DependencyPropertyKey IsEmptyPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(IsEmpty),
            typeof(bool),
            typeof(SectionBlock),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Identifies the <see cref="IsEmpty"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsEmptyProperty =
        IsEmptyPropertyKey.DependencyProperty;

    /// <summary>
    /// Gets or sets the text displayed above the items. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Gets or sets the text displayed instead of the items when the section
    /// is empty. The default is <see cref="string.Empty"/>.
    /// </summary>
    public string EmptyText
    {
        get => (string)GetValue(EmptyTextProperty);
        set => SetValue(EmptyTextProperty, value);
    }

    /// <summary>
    /// Gets whether the section is currently showing its empty state. The
    /// default is <see langword="false"/>; the value is recomputed when the
    /// control is initialized, when its items change and when the visibility
    /// of an item changes.
    /// </summary>
    public bool IsEmpty => (bool)GetValue(IsEmptyProperty);

    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        UpdateIsEmpty();
    }

    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        base.OnItemsChanged(e);
        ObserveItemVisibility();
        UpdateIsEmpty();
    }

    private void ObserveItemVisibility()
    {
        foreach (UIElement item in _observedItems)
        {
            VisibilityDescriptor.RemoveValueChanged(
                item,
                OnItemVisibilityChanged
            );
        }

        _observedItems.Clear();

        foreach (UIElement item in Items.OfType<UIElement>())
        {
            VisibilityDescriptor.AddValueChanged(item, OnItemVisibilityChanged);
            _observedItems.Add(item);
        }
    }

    private void OnItemVisibilityChanged(object? sender, EventArgs e)
    {
        UpdateIsEmpty();
    }

    private void UpdateIsEmpty()
    {
        bool hasDisplayedItem = Items
            .Cast<object>()
            .Any(item =>
                item is not UIElement element
                || element.Visibility != Visibility.Collapsed
            );

        SetValue(IsEmptyPropertyKey, !hasDisplayedItem);
    }
}

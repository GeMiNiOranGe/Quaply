using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Quaply.Ui.Views.Atoms.Primitives;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A presentational atom that displays a read-only, virtualized table whose
/// columns adapt to the available width.
/// </summary>
///
/// <remarks>
/// <para>
/// The control only lays out and virtualizes rows. It does not edit cells,
/// sort, page or resize columns, and it does not keep checked rows in sync
/// with the selection: pair it with <c>ListViewMultiSelectBehavior</c> for that.
/// </para>
/// <para>
/// The content is <see cref="Columns"/>, read top to bottom as the final column
/// order. Each <see cref="AdaptiveTableColumn"/> is resolved against the width
/// (<see cref="ReferenceWidth"/>, or the control's own width when unset); rows
/// are rebuilt only when the resolved set changes. Column widths are pixel,
/// star or Auto (shared across the header and the rows) so they stay aligned.
/// <see cref="Control.Padding"/> is applied around the rows inside
/// the scroll viewer. Virtualization, recycling and pixel scrolling
/// are on by default.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer. A replacement
/// should keep the <c>PART_HeaderHost</c> border and the
/// <c>PART_ScrollViewer</c> scroll viewer so the header stays aligned.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;atoms:Table
///   ItemsSource="{Binding Items}"
///   ReferenceWidth="{Binding ActualWidth, ElementName=host}"&gt;
///   &lt;atoms:TableColumn Width="*" Header="Title" Binding="{Binding Title}"
/// /&gt;
///   &lt;atoms:AdaptiveTableColumn Breakpoints="0;960"&gt;
///     &lt;atoms:AdaptiveTableColumn.Compact&gt;...&lt;/atoms:AdaptiveTableColumn.Compact&gt;
///     &lt;atoms:AdaptiveTableColumn.Medium&gt;...&lt;/atoms:AdaptiveTableColumn.Medium&gt;
///   &lt;/atoms:AdaptiveTableColumn&gt;
/// &lt;/atoms:Table&gt;
/// </code>
/// </remarks>
[ContentProperty(nameof(Columns))]
public sealed class Table : ListView
{
    private const string HeaderHostPartName = "PART_HeaderHost";
    private const string ScrollViewerPartName = "PART_ScrollViewer";

    private Border? _headerHost;
    private ScrollViewer? _scrollViewer;
    private double _headerGutter = -1;

    static Table()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(Table),
            new FrameworkPropertyMetadata(typeof(Table))
        );
    }

    /// <summary>
    /// Identifies the <see cref="ReferenceWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ReferenceWidthProperty =
        DependencyProperty.Register(
            nameof(ReferenceWidth),
            typeof(double),
            typeof(Table),
            new PropertyMetadata(double.NaN, OnReferenceWidthChanged)
        );

    private static readonly DependencyPropertyKey ResolvedColumnsPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(ResolvedColumns),
            typeof(IReadOnlyList<TableColumn>),
            typeof(Table),
            new PropertyMetadata(Array.Empty<TableColumn>())
        );

    /// <summary>
    /// Identifies the <see cref="ResolvedColumns"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ResolvedColumnsProperty =
        ResolvedColumnsPropertyKey.DependencyProperty;

    /// <summary>
    /// Gets the ordered logical columns: <see cref="TableColumn"/> or
    /// <see cref="AdaptiveTableColumn"/>.
    /// </summary>
    public ObservableCollection<TableColumnBase> Columns { get; } = [];

    /// <summary>
    /// Gets or sets the width used to pick each column's size class. The
    /// default is <see cref="double.NaN"/>, which uses the control's own width.
    /// </summary>
    public double ReferenceWidth
    {
        get => (double)GetValue(ReferenceWidthProperty);
        set => SetValue(ReferenceWidthProperty, value);
    }

    /// <summary>
    /// Gets the physical columns resolved for the current width. The default
    /// is an empty list.
    /// </summary>
    public IReadOnlyList<TableColumn> ResolvedColumns
    {
        get => (IReadOnlyList<TableColumn>)GetValue(ResolvedColumnsProperty);
        private set => SetValue(ResolvedColumnsPropertyKey, value);
    }

    public override void OnApplyTemplate()
    {
        _scrollViewer?.ScrollChanged -= OnScrollChanged;

        base.OnApplyTemplate();

        _headerHost = GetTemplateChild(HeaderHostPartName) as Border;
        _scrollViewer = GetTemplateChild(ScrollViewerPartName) as ScrollViewer;
        _headerGutter = -1;

        _scrollViewer?.ScrollChanged += OnScrollChanged;
    }

    /// <summary>
    /// Determines whether an object is a TableItem.
    /// </summary>
    /// <param name="item">
    /// The object to evaluate.
    /// </param>
    /// <returns>
    /// true if the item is a TableItem; otherwise, false.
    /// </returns>
    protected override bool IsItemItsOwnContainerOverride(object item)
    {
        return item is TableItem;
    }

    /// <summary>
    /// Creates and returns a new TableItem container.
    /// </summary>
    /// <returns>
    /// A new TableItem control.
    /// </returns>
    protected override DependencyObject GetContainerForItemOverride()
    {
        return new TableItem();
    }

    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        // Lets Auto columns of the header and of every row share one width.
        SetValue(Grid.IsSharedSizeScopeProperty, true);

        Columns.CollectionChanged += (_, _) => Refresh();
        Refresh();
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);

        if (double.IsNaN(ReferenceWidth))
        {
            Refresh();
        }
    }

    private static void OnReferenceWidthChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e
    )
    {
        ((Table)d).Refresh();
    }

    private void Refresh()
    {
        // Wait for XAML load to finish adding columns (OnInitialized re-runs this).
        if (!IsInitialized)
        {
            return;
        }

        double width = double.IsNaN(ReferenceWidth)
            ? ActualWidth
            : ReferenceWidth;

        // Not measured yet: don't resolve columns for a width we don't know.
        if (width <= 0)
        {
            return;
        }

        List<TableColumn> desired = [];

        foreach (TableColumnBase column in Columns)
        {
            desired.AddRange(column.Resolve(width));
        }

        // Same columns (by reference) = same rows: touch nothing.
        if (!desired.SequenceEqual(ResolvedColumns))
        {
            ResolvedColumns = desired;
        }
    }

    // The header sits outside the scroll viewer (so it stays put while the rows
    // scroll). When the vertical scrollbar appears it takes width from the rows
    // only, so the header gets the same width back as right padding.
    private void OnScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (_headerHost is null || _scrollViewer is null)
        {
            return;
        }

        double gutter = Math.Max(
            0,
            _scrollViewer.ActualWidth - _scrollViewer.ViewportWidth
        );

        if (gutter == _headerGutter)
        {
            return;
        }

        _headerGutter = gutter;
        _headerHost.Padding = new Thickness(0, 0, gutter, 0);
    }
}

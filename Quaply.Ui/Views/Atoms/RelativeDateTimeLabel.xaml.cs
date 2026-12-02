using System.Windows;
using System.Windows.Controls;

namespace Quaply.Ui.Views.Atoms;

/// <summary>
/// A presentational atom that displays a date and time relative to now.
/// </summary>
///
/// <remarks>
/// <para>
/// The full date and time is shown in a tooltip. The prefix is empty by
/// default.
/// </para>
/// <para>
/// The visual structure lives in the default <see cref="ControlTemplate"/>
/// (Themes/Generic.xaml) and can be replaced by the consumer.
/// </para>
///
/// <para><b>Example</b></para>
/// <code>
/// &lt;atoms:RelativeDateTimeLabel
///   Prefix="Modified"
///   Value="{Binding SortDate}"
/// /&gt;
/// </code>
/// </remarks>
public class RelativeDateTimeLabel : Control
{
    static RelativeDateTimeLabel()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(RelativeDateTimeLabel),
            new FrameworkPropertyMetadata(typeof(RelativeDateTimeLabel))
        );
    }

    /// <summary>
    /// Identifies the <see cref="Value"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(
            nameof(Value),
            typeof(DateTime?),
            typeof(RelativeDateTimeLabel),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Identifies the <see cref="Prefix"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PrefixProperty =
        DependencyProperty.Register(
            nameof(Prefix),
            typeof(string),
            typeof(RelativeDateTimeLabel),
            new PropertyMetadata(string.Empty)
        );

    /// <summary>
    /// Gets or sets the date and time to display. The default is
    /// <see langword="null"/>.
    /// </summary>
    public DateTime? Value
    {
        get => (DateTime?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Gets or sets the text shown before the relative time. The default is
    /// <see cref="string.Empty"/>.
    /// </summary>
    public string Prefix
    {
        get => (string)GetValue(PrefixProperty);
        set => SetValue(PrefixProperty, value);
    }
}

using System.Windows;
using Wpf.Ui.Controls;

namespace Quaply.Ui.Utilities;

/// <summary>
/// Creates independent copies of an icon. An element can have only one
/// parent, so a prototype shared by many buttons must be copied per use.
/// </summary>
internal static class IconCloner
{
    internal static IconElement? Clone(IconElement? source)
    {
        if (source is null)
        {
            return null;
        }

        IconElement clone = (IconElement)
            Activator.CreateInstance(source.GetType())!;

        // Copy the values set on the prototype (Symbol, Filled, ...)
        // exclude FontSize. Bindings and resource references are expressions:
        // they cannot be copied as plain values, so they are skipped.
        LocalValueEnumerator locals = source.GetLocalValueEnumerator();

        while (locals.MoveNext())
        {
            LocalValueEntry entry = locals.Current;

            if (
                entry.Property.ReadOnly
                || entry.Property.Name == "FontSize"
                || entry.Value is Expression
            )
            {
                continue;
            }

            clone.SetValue(entry.Property, entry.Value);
        }

        return clone;
    }
}

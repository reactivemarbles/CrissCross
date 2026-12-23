// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Keeps the color states of pickers equal, in both directions.</summary>
internal sealed class ColorStateLinks
{
    /// <summary>The property callbacks to remove when the links end.</summary>
    private readonly List<(DependencyObject Owner, DependencyProperty Property, long Token)> _registrations = [];

    /// <summary>Copies a state from one picker to another, and then follows changes on either side.</summary>
    /// <param name="source">The picker that supplies the first state.</param>
    /// <param name="target">The picker that receives it, or <see langword="null"/> when the template has no such part.</param>
    /// <param name="property">The color state property to share.</param>
    internal void Add(DependencyObject source, DependencyObject? target, DependencyProperty property)
    {
        if (target is null)
        {
            return;
        }

        Copy(source, target, property);
        Follow(source, target, property);
        Follow(target, source, property);
    }

    /// <summary>Ends all links.</summary>
    internal void Clear()
    {
        foreach (var (owner, property, token) in _registrations)
        {
            owner.UnregisterPropertyChangedCallback(property, token);
        }

        _registrations.Clear();
    }

    /// <summary>Copies a state when the two sides differ. The check ends the exchange once both are equal.</summary>
    /// <param name="from">The picker to read.</param>
    /// <param name="to">The picker to write.</param>
    /// <param name="property">The color state property.</param>
    private static void Copy(DependencyObject from, DependencyObject to, DependencyProperty property)
    {
        var state = (ColorState)from.GetValue(property);
        if (state == (ColorState)to.GetValue(property))
        {
            return;
        }

        to.SetValue(property, state);
    }

    /// <summary>Copies each change of one picker to the other.</summary>
    /// <param name="from">The picker to watch.</param>
    /// <param name="to">The picker to write.</param>
    /// <param name="property">The color state property.</param>
    private void Follow(DependencyObject from, DependencyObject to, DependencyProperty property)
    {
        var token = from.RegisterPropertyChangedCallback(property, (_, _) => Copy(from, to, property));
        _registrations.Add((from, property, token));
    }
}

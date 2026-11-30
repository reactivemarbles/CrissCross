// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents an icon that uses an IconSource as its content.</summary>
[ContentProperty(nameof(IconSource))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class IconSourceElement : IconElement
{
    /// <summary>Identifies the <see cref="IconSource"/> dependency property.</summary>
    public static readonly DependencyProperty IconSourceProperty = DependencyProperty.Register(
        nameof(IconSource),
        typeof(IconSource),
        typeof(IconSourceElement),
        new FrameworkPropertyMetadata(null));

    /// <summary>Gets or sets <see cref="IconSource"/>.</summary>
    public IconSource? IconSource
    {
        get => (IconSource?)GetValue(IconSourceProperty);
        set => SetValue(IconSourceProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Creates the icon element.</summary>
    /// <returns>An IconElement.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IconElement? CreateIconElement() => IconSource?.CreateIconElement();

    /// <summary>Initializes the children.</summary>
    /// <returns>A UIElement.</returns>
    /// <exception cref="System.InvalidOperationException">Use {nameof(CreateIconElement)}.</exception>
    protected override UIElement InitializeChildren()
    {
        // TODO: Come up with an elegant solution
        throw new InvalidOperationException($"Use {nameof(CreateIconElement)}");
    }
}

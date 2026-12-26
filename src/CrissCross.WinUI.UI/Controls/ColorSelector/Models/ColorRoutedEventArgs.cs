// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Carries the color that a picker reports.</summary>
/// <param name="color">The color to report to event handlers.</param>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("ColorRoutedEventArgs: {Color}")]
public class ColorRoutedEventArgs(Color color) : RoutedEventArgs
{
    /// <summary>Gets the reported color, including its opacity.</summary>
    public Color Color { get; } = color;
}

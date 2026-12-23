// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Holds the red, green and blue intensities of a color.</summary>
/// <param name="Red">The red intensity from 0 to 1.</param>
/// <param name="Green">The green intensity from 0 to 1.</param>
/// <param name="Blue">The blue intensity from 0 to 1.</param>
[DebuggerDisplay("RgbColorComponents: {Red}")]
public sealed record RgbColorComponents(double Red, double Green, double Blue);

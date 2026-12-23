// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Holds the hue, saturation and lightness (HSL) of a color.</summary>
/// <param name="Hue">The hue in degrees.</param>
/// <param name="Saturation">The saturation from 0 to 1.</param>
/// <param name="Lightness">The lightness from 0 to 1.</param>
[DebuggerDisplay("HslColorComponents: {Hue}")]
public sealed record HslColorComponents(double Hue, double Saturation, double Lightness);

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Converts between a platform color and the components that the pickers edit.</summary>
internal static class PickerColors
{
    /// <summary>The scale between a component from 0 to 1 and a color byte.</summary>
    private const double ChannelScale = byte.MaxValue;

    /// <summary>Builds the color that a state describes.</summary>
    /// <param name="state">The color components.</param>
    /// <returns>The color, with each channel rounded to the nearest byte.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color ToColor(ColorState state) =>
        Color.FromArgb(ToByte(state.A), ToByte(state.RGB_R), ToByte(state.RGB_G), ToByte(state.RGB_B));

    /// <summary>Builds a color from components.</summary>
    /// <param name="alpha">The opacity from 0 to 1.</param>
    /// <param name="rgb">The red, green and blue components from 0 to 1.</param>
    /// <returns>The color, with each channel rounded to the nearest byte.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color ToColor(double alpha, Tuple<double, double, double> rgb) =>
        Color.FromArgb(ToByte(alpha), ToByte(rgb.Item1), ToByte(rgb.Item2), ToByte(rgb.Item3));

    /// <summary>Replaces the opacity and the color of a state.</summary>
    /// <param name="state">The current state. It supplies the hue or saturation when the new color has none.</param>
    /// <param name="color">The new color.</param>
    /// <returns>The state of the new color.</returns>
    internal static ColorState WithColor(ColorState state, Color color)
    {
        state.SetARGB(color.A / ChannelScale, color.R / ChannelScale, color.G / ChannelScale, color.B / ChannelScale);
        return state;
    }

    /// <summary>Converts a component to a color byte.</summary>
    /// <param name="component">The component. Values outside 0 to 1 use the nearest limit.</param>
    /// <returns>The nearest byte.</returns>
    internal static byte ToByte(double component) =>
        double.IsNaN(component) ? byte.MinValue : (byte)Math.Round(Math.Clamp(component, 0D, 1D) * ChannelScale);
}

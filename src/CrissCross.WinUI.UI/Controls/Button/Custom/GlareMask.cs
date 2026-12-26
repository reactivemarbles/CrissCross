// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Applies an opacity mask to a brush.</summary>
/// <remarks>WinUI elements have no opacity mask, so the alpha of the mask is multiplied into the colors of the brush.</remarks>
internal static class GlareMask
{
    /// <summary>Creates a brush that is as transparent as its mask.</summary>
    /// <param name="brush">The brush to mask.</param>
    /// <param name="mask">The mask. Only its alpha is used.</param>
    /// <returns>The masked brush, or the original brush when either brush is not a solid color or a gradient.</returns>
    internal static Brush? Apply(Brush? brush, Brush? mask)
    {
        if (brush is null || mask is null || GetStops(brush) is not { } colors || GetStops(mask) is not { } alphas)
        {
            return brush;
        }

        // A gradient mask on a solid color keeps the shape of the mask. In all other cases the shape of the brush is kept.
        var shape = brush is SolidColorBrush ? mask : brush;
        var stops = Multiply(colors, brush.Opacity, alphas, mask.Opacity);
        return CreateBrush(shape, stops);
    }

    /// <summary>Multiplies the alpha of two gradients at every offset that either of them names.</summary>
    /// <param name="colors">The stops with the colors, in order of offset.</param>
    /// <param name="colorOpacity">The opacity of the brush with the colors.</param>
    /// <param name="alphas">The stops of the mask, in order of offset.</param>
    /// <param name="maskOpacity">The opacity of the mask.</param>
    /// <returns>The combined stops, in order of offset.</returns>
    internal static (double Offset, Color Color)[] Multiply(
        ReadOnlySpan<(double Offset, Color Color)> colors,
        double colorOpacity,
        ReadOnlySpan<(double Offset, Color Color)> alphas,
        double maskOpacity)
    {
        var result = new (double Offset, Color Color)[colors.Length + alphas.Length];
        var colorIndex = 0;
        var alphaIndex = 0;
        for (var index = 0; index < result.Length; index++)
        {
            var takesColor = alphaIndex == alphas.Length || (colorIndex < colors.Length && colors[colorIndex].Offset <= alphas[alphaIndex].Offset);
            double offset;
            if (takesColor)
            {
                offset = colors[colorIndex].Offset;
                colorIndex++;
            }
            else
            {
                offset = alphas[alphaIndex].Offset;
                alphaIndex++;
            }

            var color = GetColor(colors, colorIndex, offset);
            var alpha = color.A * colorOpacity * GetColor(alphas, alphaIndex, offset).A * maskOpacity / byte.MaxValue;
            result[index] = (offset, Color.FromArgb((byte)Math.Clamp(Math.Round(alpha), 0D, byte.MaxValue), color.R, color.G, color.B));
        }

        return result;
    }

    /// <summary>Gets the color of a gradient at an offset.</summary>
    /// <param name="stops">The stops, in order of offset.</param>
    /// <param name="offset">The offset.</param>
    /// <returns>The color between the nearest stops, or transparent when there are no stops.</returns>
    internal static Color GetColor(ReadOnlySpan<(double Offset, Color Color)> stops, double offset)
    {
        if (stops.IsEmpty)
        {
            return default;
        }

        for (var index = 0; index < stops.Length; index++)
        {
            var (end, endColor) = stops[index];
            if (offset > end)
            {
                continue;
            }

            if (index == 0)
            {
                return endColor;
            }

            var (start, startColor) = stops[index - 1];
            var amount = (offset - start) / (end - start);
            return Color.FromArgb(
                Mix(startColor.A, endColor.A, amount),
                Mix(startColor.R, endColor.R, amount),
                Mix(startColor.G, endColor.G, amount),
                Mix(startColor.B, endColor.B, amount));
        }

        return stops[^1].Color;
    }

    /// <summary>Gets the color of a gradient at an offset. Stops that share an offset make a hard edge, and the last one read gives the color.</summary>
    /// <param name="stops">The stops, in order of offset.</param>
    /// <param name="read">The number of stops that were already read. None of them lies after the offset.</param>
    /// <param name="offset">The offset.</param>
    /// <returns>The color.</returns>
    private static Color GetColor(ReadOnlySpan<(double Offset, Color Color)> stops, int read, double offset) =>
        read > 0 && stops[read - 1].Offset >= offset ? stops[read - 1].Color : GetColor(stops, offset);

    /// <summary>Mixes two channel values.</summary>
    /// <param name="start">The first value.</param>
    /// <param name="end">The second value.</param>
    /// <param name="amount">The share of the second value, from 0 to 1.</param>
    /// <returns>The mixed value.</returns>
    private static byte Mix(byte start, byte end, double amount) => (byte)Math.Round(start + ((end - start) * amount));

    /// <summary>Reads the stops of a brush.</summary>
    /// <param name="brush">The brush.</param>
    /// <returns>The stops in order of offset, or null when the brush has no colors to read.</returns>
    private static (double Offset, Color Color)[]? GetStops(Brush brush)
    {
        IList<GradientStop>? source = brush switch
        {
            LinearGradientBrush linear => linear.GradientStops,
            RadialGradientBrush radial => radial.GradientStops,
            _ => null,
        };

        if (source is null)
        {
            return brush is SolidColorBrush solid ? [(0D, solid.Color)] : null;
        }

        var stops = new (double Offset, Color Color)[source.Count];
        for (var index = 0; index < stops.Length; index++)
        {
            stops[index] = (source[index].Offset, source[index].Color);
        }

        Array.Sort(stops, static (left, right) => left.Offset.CompareTo(right.Offset));
        return stops;
    }

    /// <summary>Creates a brush with the shape of another brush.</summary>
    /// <param name="shape">The brush whose shape is copied.</param>
    /// <param name="stops">The colors.</param>
    /// <returns>The new brush.</returns>
    private static Brush CreateBrush(Brush shape, (double Offset, Color Color)[] stops)
    {
        if (shape is RadialGradientBrush radial)
        {
            var result = new RadialGradientBrush
            {
                Center = radial.Center,
                GradientOrigin = radial.GradientOrigin,
                RadiusX = radial.RadiusX,
                RadiusY = radial.RadiusY,
                MappingMode = radial.MappingMode,
                SpreadMethod = radial.SpreadMethod,
            };
            foreach (var (offset, color) in stops)
            {
                result.GradientStops.Add(new() { Offset = offset, Color = color });
            }

            return result;
        }

        if (shape is not LinearGradientBrush linear)
        {
            return new SolidColorBrush(stops[0].Color);
        }

        var gradient = new LinearGradientBrush { StartPoint = linear.StartPoint, EndPoint = linear.EndPoint, MappingMode = linear.MappingMode, SpreadMethod = linear.SpreadMethod };
        foreach (var (offset, color) in stops)
        {
            gradient.GradientStops.Add(new() { Offset = offset, Color = color });
        }

        return gradient;
    }
}

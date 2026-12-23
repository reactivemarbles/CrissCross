// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using PlotColor = CrissCross.Plot.Color;
using PlotColors = CrissCross.Plot.Colors;

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Reads the colors of chart lines, which are given as text.</summary>
internal static class ColorNames
{
    /// <summary>The length of # and six digits.</summary>
    private const int OpaqueLength = 7;

    /// <summary>The length of # and eight digits.</summary>
    private const int TransparentLength = 9;

    /// <summary>Checks whether text is a color.</summary>
    /// <param name="text">The text.</param>
    /// <returns><see langword="true"/> for a known name, or for # and six or eight hexadecimal digits.</returns>
    internal static bool IsColor(string text)
    {
        if (!text.StartsWith('#'))
        {
            return System.Drawing.Color.FromName(text).IsKnownColor;
        }

        if (text.Length is not (OpaqueLength or TransparentLength))
        {
            return false;
        }

        for (var i = 1; i < text.Length; i++)
        {
            if (!Uri.IsHexDigit(text[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Converts text to a color.</summary>
    /// <param name="text">A color name, or # and six or eight hexadecimal digits.</param>
    /// <returns>The color, or white when the text is not a color.</returns>
    internal static PlotColor Resolve(string? text)
    {
        if (text is null || !IsColor(text))
        {
            return PlotColors.White;
        }

        return text.StartsWith('#')
            ? PlotColor.FromHex(text)
            : PlotColor.FromColor(System.Drawing.Color.FromName(text));
    }
}

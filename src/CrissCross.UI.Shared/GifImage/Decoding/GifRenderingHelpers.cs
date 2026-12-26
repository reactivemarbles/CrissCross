// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
namespace CrissCross.WPF.UI.Controls.Decoding;
#endif

/// <summary>Maps encoded GIF rows to the display canvas.</summary>
internal static class GifRenderingHelpers
{
    /// <summary>The first row and row step of each GIF interlace pass.</summary>
    private static readonly (int Start, int Step)[] InterlacePasses = [(0, 8), (4, 8), (2, 4), (1, 2)];

    /// <summary>Maps stored rows to display rows across the four interlace passes.</summary>
    /// <param name="height">The frame height.</param>
    /// <returns>The display row for each stored row.</returns>
    internal static int[] GetInterlacedRows(int height)
    {
        var rows = new int[height];
        var stored = 0;
        foreach (var (start, step) in InterlacePasses)
        {
            for (var row = start; row < height; row += step)
            {
                rows[stored] = row;
                stored++;
            }
        }

        return rows;
    }
}

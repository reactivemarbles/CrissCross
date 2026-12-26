// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Compresses color indexes as a GIF encoder does.</summary>
internal static class LzwEncoder
{
    /// <summary>The largest number of codes.</summary>
    private const int MaximumCodes = 4096;

    /// <summary>The number of bits in a byte.</summary>
    private const int BitsPerByte = 8;

    /// <summary>The first code after the reset code and the stop code, counted from the reset code.</summary>
    private const int FirstFreeOffset = 2;

    /// <summary>Compresses data with one table that is not reset when it is full.</summary>
    /// <param name="data">The color indexes.</param>
    /// <param name="codeSize">The number of bits in an index.</param>
    /// <returns>The packed codes: a reset, the data and a stop code.</returns>
    internal static byte[] Encode(byte[] data, int codeSize)
    {
        var clear = 1 << codeSize;
        var next = clear + FirstFreeOffset;
        var width = codeSize + 1;
        var position = 0;
        List<byte> packed = [];
        Dictionary<(int Prefix, byte Last), int> table = [];
        Write(packed, ref position, clear, width);

        var prefix = -1;
        foreach (var value in data)
        {
            if (prefix < 0)
            {
                prefix = value;
                continue;
            }

            if (table.TryGetValue((prefix, value), out var known))
            {
                prefix = known;
                continue;
            }

            Write(packed, ref position, prefix, width);
            if (next < MaximumCodes)
            {
                table.Add((prefix, value), next);
                width += next == 1 << width ? 1 : 0;
                next++;
            }

            prefix = value;
        }

        if (prefix >= 0)
        {
            Write(packed, ref position, prefix, width);
            width += next < MaximumCodes && next == 1 << width ? 1 : 0;
        }

        Write(packed, ref position, clear + 1, width);
        return [.. packed];
    }

    /// <summary>Packs a code after the codes so far, starting with its lowest bit.</summary>
    /// <param name="packed">The packed bytes.</param>
    /// <param name="position">The number of bits so far.</param>
    /// <param name="code">The code.</param>
    /// <param name="width">The number of bits in the code.</param>
    private static void Write(List<byte> packed, ref int position, int code, int width)
    {
        for (var bit = 0; bit < width; bit++)
        {
            if (position % BitsPerByte == 0)
            {
                packed.Add(0);
            }

            packed[^1] |= (byte)(((code >> bit) & 1) << (position % BitsPerByte));
            position++;
        }
    }
}

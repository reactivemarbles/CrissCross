// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Extensions;
#else
namespace CrissCross.WPF.UI.Controls.Extensions;
#endif

/// <summary>Converts bit arrays into integer values for GIF decoding.</summary>
internal static class BitArrayExtensions
{
    /// <summary>Adds an integer conversion to bit arrays.</summary>
    /// <param name="bitArray">The source bits, with the least significant bit at index zero.</param>
    extension(BitArray bitArray)
    {
        /// <summary>Combines the low 16 bits into a signed integer.</summary>
        /// <returns>The combined value. An empty array returns zero.</returns>
        internal short ToInt16()
        {
            short n = 0;
            for (var i = bitArray.Length - 1; i >= 0; i--)
            {
                n = (short)((n << 1) + (bitArray[i] ? 1 : 0));
            }

            return n;
        }
    }
}

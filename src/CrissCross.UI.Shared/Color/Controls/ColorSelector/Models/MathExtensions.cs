// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Keeps slider values within bounds and wraps values that repeat in a cycle.</summary>
internal static class MathExtensions
{
    /// <summary>Extends numbers with operations for bounded or repeating ranges.</summary>
    /// <param name="value">The number to clamp or wrap.</param>
    extension(double value)
    {
        /// <summary>Limits the number to the inclusive range.</summary>
        /// <param name="min">The lower bound. Supply a value no greater than the upper bound.</param>
        /// <param name="max">The upper bound.</param>
        /// <returns>The number itself when it lies within the range, or the nearest bound otherwise.</returns>
        internal double Clamp(double min, double max)
        {
            if (value < min)
            {
                return min;
            }

            return value > max ? max : value;
        }

        /// <summary>Wraps the number into a repeating range that starts at zero.</summary>
        /// <param name="m">The positive length of the range.</param>
        /// <returns>The nonnegative remainder below the range length, even for a negative input.</returns>
        internal double Mod(double m) => ((value % m) + m) % m;
    }
}

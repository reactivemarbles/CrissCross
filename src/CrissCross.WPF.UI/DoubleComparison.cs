// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Provides scale-aware comparisons for floating-point values.</summary>
internal static class DoubleComparison
{
    /// <summary>The absolute comparison tolerance.</summary>
    private const double AbsoluteTolerance = 1E-10;

    /// <summary>The relative comparison tolerance.</summary>
    private const double RelativeTolerance = 1E-10;

    /// <summary>Compares two numbers using an absolute or relative tolerance, whichever is larger.</summary>
    /// <param name="left">One number to compare.</param>
    /// <param name="right">The other number. The larger absolute number sets the scale.</param>
    /// <returns>True when the difference is within tolerance, both values are NaN, or both are the same infinity.</returns>
    internal static bool AreClose(double left, double right)
    {
        if (double.IsNaN(left) || double.IsNaN(right))
        {
            return double.IsNaN(left) && double.IsNaN(right);
        }

        if (double.IsInfinity(left) || double.IsInfinity(right))
        {
            return (double.IsPositiveInfinity(left) && double.IsPositiveInfinity(right))
                || (double.IsNegativeInfinity(left) && double.IsNegativeInfinity(right));
        }

        var difference = Math.Abs(left - right);
        var scale = Math.Max(Math.Abs(left), Math.Abs(right));
        return difference <= Math.Max(AbsoluteTolerance, RelativeTolerance * scale);
    }
}

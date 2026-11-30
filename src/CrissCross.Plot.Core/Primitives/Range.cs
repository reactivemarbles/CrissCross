// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Represents an inclusive range between two finite values.</summary>
[System.Diagnostics.DebuggerDisplay("Range: {Min}")]
public readonly struct Range : IEquatable<Range> // TODO: evaluate if this can be replaced with more task-specific primitives
{
    /// <summary>Initializes a new instance of the <see cref="Range"/> struct.</summary>
    /// <param name="min">The minimum value. It must be a finite number.</param>
    /// <param name="max">The maximum value. It must be a finite number that is at least <paramref name="min"/>.</param>
    /// <exception cref="ArgumentException">A value is infinite or NaN (not a number), or <paramref name="min"/> is greater than <paramref name="max"/>.</exception>
    public Range(double min, double max)
    {
        if (double.IsInfinity(min) || double.IsNaN(min))
        {
            throw new ArgumentException($"{nameof(min)} must be a real number");
        }

        if (double.IsInfinity(max) || double.IsNaN(max))
        {
            throw new ArgumentException($"{nameof(max)} must be a real number");
        }

        if (min > max)
        {
            throw new ArgumentException($"Argument ${nameof(min)} must be less than or equal to ${nameof(max)}.");
        }

        Min = min;
        Max = max;
    }

    /// <summary>Gets the minimum value in the range.</summary>
    public double Min { get; }

    /// <summary>Gets the maximum value in the range.</summary>
    public double Max { get; }

    /// <summary>Determines whether two ranges are equal.</summary>
    /// <param name="left">The first range.</param>
    /// <param name="right">The second range.</param>
    /// <returns><see langword="true"/> when both endpoints match.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Range left, Range right) => left.Equals(right);

    /// <summary>Determines whether two ranges differ.</summary>
    /// <param name="left">The first range.</param>
    /// <param name="right">The second range.</param>
    /// <returns><see langword="true"/> when either endpoint differs.</returns>
    public static bool operator !=(Range left, Range right) => !left.Equals(right);

    /// <summary>Creates a range from the lowest and highest values in a two-dimensional array. NaN values are skipped.</summary>
    /// <param name="input">The values to examine.</param>
    /// <returns>The range from the lowest value to the highest value.</returns>
    /// <exception cref="ArgumentException">There are no values other than NaN, or the lowest or highest value is infinite.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "PerformanceSharp",
        "PSH1020",
        Justification = "This overload preserves the established rectangular-array API; changing to a jagged array would break callers.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST1001",
        Justification = "The multidimensional array rank syntax requires adjacent commas.")]
    public static Range GetRange(double[,] input)
    {
        var min = double.PositiveInfinity;
        var max = double.NegativeInfinity;
        for (int row = 0; row < input.GetLength(0); row++)
        {
            for (int column = 0; column < input.GetLength(1); column++)
            {
                var current = input[row, column];
                if (double.IsNaN(current))
                {
                    continue;
                }

                min = Math.Min(min, current);
                max = Math.Max(max, current);
            }
        }

        return new(min, max);
    }

    /// <summary>Creates a range from the lowest and highest values in a sequence. NaN values are skipped.</summary>
    /// <param name="input">The values to examine.</param>
    /// <returns>The range from the lowest value to the highest value.</returns>
    /// <exception cref="ArgumentException">There are no values other than NaN, or the lowest or highest value is infinite.</exception>
    public static Range GetRange(IEnumerable<double> input)
    {
        var min = double.PositiveInfinity;
        var max = double.NegativeInfinity;
        foreach (var curr in input)
        {
            if (double.IsNaN(curr))
            {
                continue;
            }

            min = Math.Min(min, curr);
            max = Math.Max(max, curr);
        }

        return new(min, max);
    }

    /// <summary>Formats this range as text.</summary>
    /// <returns>A textual representation of this range.</returns>
    public override string ToString() => $"Range: [{Min}, {Max}]";

    /// <summary>Normalizes a value, which means expressing it as a fraction of the way from <see cref="Min"/> to <see cref="Max"/>.</summary>
    /// <param name="value">The value to normalize.</param>
    /// <param name="clamp"><see langword="true"/> to limit the result to between 0 and 1. The default is <see langword="false"/>.</param>
    /// <returns>0 for <see cref="Min"/>, 1 for <see cref="Max"/>, and values in proportion for others.</returns>
    /// <exception cref="ArgumentException"><see cref="Min"/> and <see cref="Max"/> are equal.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleSharp", "SST2309", Justification = "The optional parameter default is retained for source and binary compatibility.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleSharp", "SST1473", Justification = "An exact zero-span check preserves the range normalization contract.")]
    public double Normalize(double value, bool clamp = false)
    {
        if (Max == Min)
        {
            throw new ArgumentException($"Cannot normalize to the range if {nameof(Min)} == {nameof(Max)}");
        }

        var normalized = (value - Min) / (Max - Min);

        Range unitRange = new(0, 1);
        return clamp ? unitRange.Clamp(normalized) : normalized;
    }

    /// <summary>Clamps a value to this range, inclusive.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <returns>The clamped value.</returns>
    public double Clamp(double value)
    {
        if (value < Min)
        {
            return Min;
        }

        return value > Max ? Max : value;
    }

    /// <summary>Determines whether this range equals another range.</summary>
    /// <param name="other">The range to compare.</param>
    /// <returns><see langword="true"/> when both endpoints match.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleSharp", "SST1473", Justification = "Exact equality is required for value equality to remain consistent with the hash code.")]
    public bool Equals(Range other) => Min.Equals(other.Min) && Max.Equals(other.Max);

    /// <summary>Determines whether this range equals the specified object.</summary>
    /// <param name="obj">The object to compare.</param>
    /// <returns><see langword="true"/> when the object is an equal range.</returns>
    public override bool Equals(object? obj) => obj is Range other && Equals(other);

    /// <summary>Gets a hash code for this range.</summary>
    /// <returns>A hash code based on both endpoints.</returns>
    public override int GetHashCode() => Min.GetHashCode() ^ Max.GetHashCode();
}

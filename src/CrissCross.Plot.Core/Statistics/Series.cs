// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Statistics;

/// <summary>Provides moving-window calculations for numeric series.</summary>
public static class Series
{
    /// <summary>The minimum supported number of values in a moving window.</summary>
    private const int MinimumWindowSize = 2;

    /// <summary>Calculates a moving-window average for the given data. The first average belongs to the last value of the first full window.</summary>
    /// <param name="values">The input data.</param>
    /// <param name="window">The number of values in each window.</param>
    /// <param name="preserveLength">Whether to put NaN before the first full window, so that each average keeps the index of its last value.</param>
    /// <returns>The moving averages.</returns>
    /// <exception cref="ArgumentException"><paramref name="window"/> is less than 2, or more than the number of values.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleSharp", "SST2309", Justification = "The optional default is retained for source and binary compatibility.")]
    public static double[] MovingAverage(double[] values, int window, bool preserveLength = false) =>
        CalculateWindows(values, window, preserveLength, Descriptive.Mean);

    /// <summary>Calculates a moving-window sample standard deviation for the given data. The first result belongs to the last value of the first full window.</summary>
    /// <param name="values">The input data.</param>
    /// <param name="window">The number of values in each window.</param>
    /// <param name="preserveLength">Whether to put NaN before the first full window, so that each result keeps the index of its last value.</param>
    /// <returns>The moving standard deviations.</returns>
    /// <exception cref="ArgumentException"><paramref name="window"/> is less than 2, or more than the number of values.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleSharp", "SST2309", Justification = "The optional default is retained for source and binary compatibility.")]
    public static double[] SimpleMovingStandardDeviation(double[] values, int window, bool preserveLength = false) =>
        CalculateWindows(values, window, preserveLength, Descriptive.StandardDeviation);

    /// <summary>Calculates one result for each full window.</summary>
    /// <param name="values">The input data.</param>
    /// <param name="window">The number of values in each window.</param>
    /// <param name="preserveLength">Whether to put NaN before the first full window.</param>
    /// <param name="calculate">The calculation. It must not keep the array, which is used again for the next window.</param>
    /// <returns>The results.</returns>
    /// <exception cref="ArgumentException"><paramref name="window"/> is less than 2, or more than the number of values.</exception>
    private static double[] CalculateWindows(double[] values, int window, bool preserveLength, Func<double[], double> calculate)
    {
        if (window < MinimumWindowSize)
        {
            throw new ArgumentException("period must be 2 or greater");
        }

        if (window > values.Length)
        {
            throw new ArgumentException("period cannot be longer than number of values");
        }

        var leading = preserveLength ? window - 1 : 0;
        var windowCount = values.Length - window + 1;
        var results = new double[leading + windowCount];
        for (int i = 0; i < leading; i++)
        {
            results[i] = double.NaN;
        }

        var windowValues = new double[window];
        for (int start = 0; start < windowCount; start++)
        {
            Array.Copy(values, start, windowValues, 0, window);
            results[leading + start] = calculate(windowValues);
        }

        return results;
    }
}

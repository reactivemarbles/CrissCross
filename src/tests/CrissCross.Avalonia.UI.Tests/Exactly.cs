// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Compares numbers that must be copies of each other, so no rounding is allowed.</summary>
internal static class Exactly
{
    /// <summary>Checks two numbers are the same. NaN matches NaN.</summary>
    /// <param name="actual">The first number.</param>
    /// <param name="expected">The second number.</param>
    /// <returns>Whether they are the same.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Same(double actual, double expected) => EqualityComparer<double>.Default.Equals(actual, expected);
}

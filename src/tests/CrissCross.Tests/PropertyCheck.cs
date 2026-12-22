// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Runs CsCheck properties and reports how many inputs they checked.</summary>
internal static class PropertyCheck
{
    /// <summary>The inputs to draw for a cheap rule.</summary>
    private const int DefaultIterations = 2_000;

    /// <summary>Checks a rule against generated inputs. A broken rule throws with the smallest failing input.</summary>
    /// <typeparam name="T">The input type.</typeparam>
    /// <param name="inputs">The input generator.</param>
    /// <param name="rule">The rule that must hold for every input.</param>
    /// <param name="threads">The number of threads, or -1 for every processor. The test runner already fills the processors with tests.</param>
    /// <returns>The number of inputs checked, so a test can assert that the rule ran.</returns>
    internal static long Holds<T>(Gen<T> inputs, Func<T, bool> rule, int threads = 1)
    {
        long count = 0;
        inputs.Sample(
            input =>
            {
                _ = Interlocked.Increment(ref count);
                return rule(input);
            },
            iter: DefaultIterations,
            threads: threads);
        return Interlocked.Read(ref count);
    }
}

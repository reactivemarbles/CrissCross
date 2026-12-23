// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="SegmentedTree{T}"/> against a plain scan of the same values.</summary>
public sealed class SegmentedTreePropertyTests
{
    /// <summary>The longest source array to try.</summary>
    private const int MaximumLength = 40;

    /// <summary>The largest sample value, kept small so that ties are common.</summary>
    private const int MaximumValue = 20;

    /// <summary>Source arrays of every length up to the maximum.</summary>
    private static readonly Gen<int[]> _sources = Gen.Int[-MaximumValue, MaximumValue].Array[1, MaximumLength];

    /// <summary>Checks a built tree answers every range as a scan does, with both ends included.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BuiltTree_MatchesAScan()
    {
        var checks = PropertyCheck.Holds(_sources, static source => MatchesScan(new() { SourceArray = source }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a tree that is not ready gives the same answers as one that is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnreadyTree_MatchesAScan()
    {
        var checks = PropertyCheck.Holds(_sources, static source => MatchesScan(new() { SourceArray = source, TreesReady = false }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks replacing one value leaves the tree as if it had been built with that value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateElement_MatchesAScan()
    {
        var inputs =
            from source in _sources
            from index in Gen.Int[0, source.Length - 1]
            from value in Gen.Int[-MaximumValue, MaximumValue]
            select (source, index, value);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var tree = new SegmentedTree<int> { SourceArray = [.. input.source] };
            tree.UpdateElement(input.index, input.value);
            return tree.SourceArray[input.index] == input.value && MatchesScan(tree);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks replacing part of the source changes only that part, and leaves the tree correct.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateRange_MatchesAScan()
    {
        var checks = PropertyCheck.Holds(CreateReplacements(), static input =>
        {
            var tree = new SegmentedTree<int> { SourceArray = [.. input.Source] };
            tree.UpdateRange(input.From, input.From + input.Data.Length, [0, .. input.Data], 1);
            return tree.SourceArray.SequenceEqual(Replace(input)) && MatchesScan(tree);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks new data replaces as many values as it holds, starting where it is told to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateData_ReplacesAsManyValuesAsItHolds()
    {
        var checks = PropertyCheck.Holds(CreateReplacements(), static input =>
        {
            var tree = new SegmentedTree<int> { SourceArray = [.. input.Source] };
            tree.UpdateData(input.From, input.Data);
            var fromStart = new SegmentedTree<int> { SourceArray = [.. input.Source] };
            fromStart.UpdateData(input.Data);
            return tree.SourceArray.SequenceEqual(Replace(input))
                && MatchesScan(tree)
                && fromStart.SourceArray.SequenceEqual(Replace(input with { From = 0 }))
                && MatchesScan(fromStart);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes replacements that fit inside their source array, including empty and whole ones.</summary>
    /// <returns>The generator.</returns>
    private static Gen<Replacement> CreateReplacements() =>
        from source in _sources
        from start in Gen.Int[0, source.Length]
        from end in Gen.Int[start, source.Length]
        from whole in Gen.Int[0, MaximumValue]
        let first = whole == 0 ? 0 : start
        let last = whole == 0 ? source.Length : end
        from data in Gen.Int[-MaximumValue, MaximumValue].Array[last - first]
        select new Replacement(source, first, data);

    /// <summary>Applies a replacement to a copy of its source.</summary>
    /// <param name="input">The replacement.</param>
    /// <returns>The expected values.</returns>
    private static int[] Replace(Replacement input)
    {
        int[] expected = [.. input.Source];
        input.Data.CopyTo(expected, input.From);
        return expected;
    }

    /// <summary>Compares every range of a tree with a scan.</summary>
    /// <param name="tree">The tree.</param>
    /// <returns>Whether every range matches.</returns>
    private static bool MatchesScan(SegmentedTree<int> tree)
    {
        var source = tree.SourceArray;
        for (var first = 0; first < source.Length; first++)
        {
            var lowest = source[first];
            var highest = source[first];
            for (var last = first; last < source.Length; last++)
            {
                lowest = Math.Min(lowest, source[last]);
                highest = Math.Max(highest, source[last]);
                tree.MinMaxRangeQuery(first, last, out var actualLowest, out var actualHighest);
                if (!Exactly.Same(actualLowest, lowest) || !Exactly.Same(actualHighest, highest))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>New values for part of a source array.</summary>
    /// <param name="Source">The original values.</param>
    /// <param name="From">The first index to replace.</param>
    /// <param name="Data">The new values.</param>
    private sealed record Replacement(int[] Source, int From, int[] Data);
}

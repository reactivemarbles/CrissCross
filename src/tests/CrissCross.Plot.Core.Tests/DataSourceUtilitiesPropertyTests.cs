// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Collections;
using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the searches in <see cref="DataSourceUtilities"/> against looking at every item.</summary>
public sealed class DataSourceUtilitiesPropertyTests
{
    /// <summary>The most items to search.</summary>
    private const int MaximumLength = 20;

    /// <summary>The largest coordinate.</summary>
    private const int MaximumValue = 15;

    /// <summary>The largest scale to apply to a source.</summary>
    private const int MaximumScale = 3;

    /// <summary>The largest search distance, in pixels.</summary>
    private const int MaximumReach = 200;

    /// <summary>The largest rounding error allowed in a distance.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>A finished render, which supplies the pixel scale.</summary>
    private static readonly RenderDetails _render = CreateRender();

    /// <summary>Sorted whole numbers with repeats.</summary>
    private static readonly Gen<double[]> _sorted = Gen.Int[-MaximumValue, MaximumValue].Array[0, MaximumLength].Select(static values =>
    {
        Array.Sort(values);
        return Array.ConvertAll(values, static value => (double)value);
    });

    /// <summary>Checks every kind of list finds a value, or the place where it belongs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BinarySearch_FindsTheValueOrItsPlace()
    {
        var checks = PropertyCheck.Holds(Gen.Select(CreateRanges(), Gen.Int[-MaximumValue, MaximumValue]), static input =>
        {
            var ((values, first, last), value) = input;
            var length = last - first + 1;
            var buffer = new CircularBuffer<double>(MaximumLength);
            Array.ForEach(values, buffer.Add);
            IReadOnlyList<double> readOnly = new List<double>(values).AsReadOnly();
            return IsAnswer(values.BinarySearch<double, double[]>(first, length, value, null))
                && IsAnswer(new List<double>(values).BinarySearch<double, List<double>>(first, length, value, null))
                && IsAnswer(buffer.BinarySearch<double, CircularBuffer<double>>(first, length, value, null))
                && IsAnswer(readOnly.BinarySearch<double, IReadOnlyList<double>>(first, length, value, null))
                && IsAnswer(readOnly.BinarySearch(first, length, value));

            bool IsAnswer(int index) => index >= 0
                ? index >= first && index <= last && Exactly.Same(values[index], value)
                : ~index == CountBelow(values, first, last, value) && !Array.Exists(values[first..(last + 1)], item => Exactly.Same(item, value));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the index for a value is where it is, or the next larger item, and never outside the range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetClosestIndex_IsTheValueOrTheNextItem()
    {
        var checks = PropertyCheck.Holds(Gen.Select(CreateRanges(), Gen.Int[-MaximumValue, MaximumValue]), static input =>
        {
            var ((values, first, last), value) = input;
            var range = new IndexRange(first, last);
            var points = Array.ConvertAll(values, static item => new Coordinates(item, 0));
            var target = new Coordinates(value, 0);
            return IsAnswer(DataSourceUtilities.GetClosestIndex(values, value, range))
                && IsAnswer(DataSourceUtilities.GetClosestIndex(new List<double>(values), value, range))
                && IsAnswer(DataSourceUtilities.GetClosestIndex(points, target, range))
                && IsAnswer(DataSourceUtilities.GetClosestIndex(new List<Coordinates>(points), target, range))
                && IsAnswer(values.GetClosestIndex<double, double[]>(value, range, null));

            bool IsAnswer(int index) => index >= first
                && index <= last
                && (Exactly.Same(values[index], value) || index == Math.Min(last, CountBelow(values, first, last, value)));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the fast search finds a point as near as the nearest that is drawn, or none when all are too far.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNearestFast_MatchesLookingAtEveryPoint()
    {
        var checks = PropertyCheck.Holds(CreateSearches(), static search =>
        {
            var source = search.CreateSource();
            var smart = DataSourceUtilities.GetNearestSmart(source, search.Mouse, _render, search.Reach);
            return IsNearest(search, smart, static (x, y) => Math.Sqrt((x * x) + (y * y)))
                && IsNearest(search, DataSourceUtilities.GetNearest(source, search.Mouse, _render, search.Reach), static (x, y) => Math.Sqrt((x * x) + (y * y)));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the fast horizontal search finds a point as near as the nearest that is drawn, or none when all are too far.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNearestXFast_MatchesLookingAtEveryPoint()
    {
        var checks = PropertyCheck.Holds(CreateSearches(), static search =>
        {
            var source = search.CreateSource();
            var smart = DataSourceUtilities.GetNearestXSmart(source, search.Mouse, _render, search.Reach);
            return IsNearest(search, smart, static (x, _) => Math.Abs(x))
                && IsNearest(search, DataSourceUtilities.GetNearestX(source, search.Mouse, _render, search.Reach), static (x, _) => Math.Abs(x));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a list is ascending exactly when sorting leaves it unchanged. An empty list is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsAscending_MatchesSorting()
    {
        var checks = PropertyCheck.Holds(Gen.OneOf(_sorted, Gen.Double[0, 1].Array[0, MaximumScale]), static values =>
        {
            double[] sorted = [.. values];
            Array.Sort(sorted);
            return values.IsAscending(null) == (values.Length > 0 && sorted.SequenceEqual(values));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks removing a scale and offset undoes adding them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Unscaling_UndoesScaling()
    {
        var number = Gen.Double[-MaximumValue, MaximumValue];
        var scale = Gen.Double[1, MaximumScale];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, scale, number, scale, number), static input =>
        {
            var (x, y, scaleX, offsetX, scaleY, offsetY) = input;
            var scaled = DataSourceUtilities.ScaleCoordinate(new(x, y), scaleX, offsetX, scaleY, offsetY);
            var restored = DataSourceUtilities.UnScaleCoordinate(scaled, scaleX, offsetX, scaleY, offsetY);
            return Math.Abs(restored.X - x) < Tolerance
                && Math.Abs(restored.Y - y) < Tolerance
                && Math.Abs(DataSourceUtilities.UnscaleXY(DataSourceUtilities.ScaleXY([x], 0, scaleX, offsetX), scaleX, offsetX) - x) < Tolerance
                && Math.Abs(DataSourceUtilities.ScaleXY(new List<double> { y }, 0, scaleY, offsetY) - scaled.Y) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks searches refuse missing lists and ranges that do not fit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Searches_RefuseInvalidInput()
    {
        IReadOnlyList<double> values = new List<double> { 1 }.AsReadOnly();

        await Assert.That(() => values.BinarySearch(-1, 1, 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => values.BinarySearch(0, -1, 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => values.BinarySearch(1, 1, 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => ((IReadOnlyList<double>)null!).BinarySearch(0, 0, 1)).Throws<ArgumentNullException>();
        await Assert.That(static () => ((double[])null!).BinarySearch<double, double[]>(0, 0, 1, null)).Throws<ArgumentNullException>();
        await Assert.That(static () => new Queue<double>().BinarySearch<double, Queue<double>>(0, 0, 1, null)).Throws<NotSupportedException>();
        await Assert.That(static () => ((double[])null!).IsAscending(null)).Throws<ArgumentNullException>();
        await Assert.That(static () => DataSourceUtilities.GetNearest(null!, default, _render, 1)).Throws<ArgumentNullException>();
        await Assert.That(static () => DataSourceUtilities.GetNearestX(null!, default, _render, 1)).Throws<ArgumentNullException>();
        await Assert.That(static () => DataSourceUtilities.GetClosestIndex((List<double>)null!, 0, default)).Throws<ArgumentNullException>();
        await Assert.That(static () => DataSourceUtilities.GetClosestIndex((List<Coordinates>)null!, default, default)).Throws<ArgumentNullException>();
    }

    /// <summary>Renders an empty plot.</summary>
    /// <returns>The details of the render.</returns>
    private static RenderDetails CreateRender()
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(-MaximumValue, MaximumValue, -MaximumValue, MaximumValue);
        plot.RenderInMemory();
        return plot.LastRender;
    }

    /// <summary>Makes sorted lists with a range inside each.</summary>
    /// <returns>The generator.</returns>
    private static Gen<(double[] Values, int First, int Last)> CreateRanges() =>
        from values in _sorted.Where(static values => values.Length > 0)
        from first in Gen.Int[0, values.Length - 1]
        from last in Gen.Int[first, values.Length - 1]
        select (values, first, last);

    /// <summary>Makes searches near a sorted line, part of which may be hidden.</summary>
    /// <returns>The generator.</returns>
    private static Gen<Search> CreateSearches() =>
        from xs in _sorted
        from ys in Gen.Int[-MaximumValue, MaximumValue].Select(static value => (double)value).Array[xs.Length]
        from scale in Gen.OneOf(-1, 1, MaximumScale)
        from offset in Gen.Int[-1, 1]
        from first in Gen.Int[0, Math.Max(0, xs.Length - 1)]
        from last in Gen.Int[first, Math.Max(first, xs.Length - 1)]
        from hides in Gen.Bool
        from mouseX in Gen.Double[-MaximumValue, MaximumValue]
        from mouseY in Gen.Double[-MaximumValue, MaximumValue]
        from reach in Gen.Int[1, MaximumReach]
        select new Search(xs, ys, scale, offset, hides ? first : 0, hides && xs.Length > 0 ? last : xs.Length - 1, new(mouseX, mouseY), reach);

    /// <summary>Counts how many items of a range come before a value, starting from the front of the list.</summary>
    /// <param name="values">The sorted values.</param>
    /// <param name="first">The first index in the range.</param>
    /// <param name="last">The last index in the range.</param>
    /// <param name="value">The value.</param>
    /// <returns>The index where the value belongs.</returns>
    private static int CountBelow(double[] values, int first, int last, double value)
    {
        var index = first;
        while (index <= last && values[index] < value)
        {
            index++;
        }

        return index;
    }

    /// <summary>Checks a found point is as near as any drawn point.</summary>
    /// <param name="search">The search.</param>
    /// <param name="found">The point found.</param>
    /// <param name="measure">Measures a distance from its horizontal and vertical parts, in pixels.</param>
    /// <returns>Whether the answer is right.</returns>
    private static bool IsNearest(Search search, DataPoint found, Func<double, double, double> measure)
    {
        var nearest = double.PositiveInfinity;
        for (var index = search.First; index <= search.Last; index++)
        {
            nearest = Math.Min(nearest, DistanceTo(index));
        }

        return found.IsReal
            ? found.Index >= search.First
                && found.Index <= search.Last
                && Math.Abs(DistanceTo(found.Index) - nearest) < Tolerance
                && nearest < search.Reach + Tolerance
            : nearest > search.Reach - Tolerance;

        double DistanceTo(int index) => measure(
            ((search.Xs[index] * search.Scale) + search.Offset - search.Mouse.X) * _render.PxPerUnitX,
            ((search.Ys[index] * search.Scale) + search.Offset - search.Mouse.Y) * _render.PxPerUnitY);
    }

    /// <summary>A search for the point nearest the mouse.</summary>
    /// <param name="Xs">The sorted X values.</param>
    /// <param name="Ys">The Y values.</param>
    /// <param name="Scale">The scale of both axes.</param>
    /// <param name="Offset">The offset of both axes.</param>
    /// <param name="First">The first drawn index.</param>
    /// <param name="Last">The last drawn index.</param>
    /// <param name="Mouse">The mouse position.</param>
    /// <param name="Reach">The furthest distance to accept, in pixels.</param>
    private sealed record Search(double[] Xs, double[] Ys, double Scale, double Offset, int First, int Last, Coordinates Mouse, float Reach)
    {
        /// <summary>Creates the source to search.</summary>
        /// <returns>The source.</returns>
        internal SignalXYSourceDoubleArray CreateSource() =>
            new(Xs, Ys) { XScale = Scale, YScale = Scale, XOffset = Offset, YOffset = Offset, MinimumIndex = First, MaximumIndex = Last };
    }
}

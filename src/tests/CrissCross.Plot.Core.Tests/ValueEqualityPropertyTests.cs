// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Numerics;
using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.IO;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks two values are equal exactly when every part of them is the same.</summary>
public sealed class ValueEqualityPropertyTests
{
    /// <summary>The largest part. Few values are used, so that parts are often the same.</summary>
    private const int MaximumPart = 2;

    /// <summary>A distance that keeps a second part above the first.</summary>
    private const int Above = 10;

    /// <summary>The position of the third part, which is also the number of parts before it.</summary>
    private const int Third = 2;

    /// <summary>The position of the fourth part, which is also the number of parts before it.</summary>
    private const int Fourth = 3;

    /// <summary>The position of the fifth part, which is also the number of parts before it.</summary>
    private const int Fifth = 4;

    /// <summary>The position of the sixth part, which is also the number of parts before it.</summary>
    private const int Sixth = 5;

    /// <summary>A tenth of a figure.</summary>
    private const double Tenth = 0.1;

    /// <summary>Lists to share between values that compare them by reference.</summary>
    private static readonly float[][] _numbers = [[0], [1], []];

    /// <summary>Paths to share between values that compare them by reference.</summary>
    private static readonly Coordinates[][] _paths = [[new(0, 0)], [new(1, 1)], []];

    /// <summary>Pixel paths to share between values that compare them by reference.</summary>
    private static readonly Pixel[][] _pixelPaths = [[new(0, 0)], [new(1, 1)], []];

    /// <summary>Rectangle lists to share between values that compare them by reference.</summary>
    private static readonly PixelRect[][] _rects = [[PixelRect.Zero], [PixelRect.NaN], []];

    /// <summary>Legend item lists to share between values that compare them by reference.</summary>
    private static readonly LegendItem[][] _items = [[new()], [new()], []];

    /// <summary>Checks the coordinate types.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Coordinates_CompareEveryPart()
    {
        var checks = Compares(Third, static p => new Coordinates(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fourth, static p => new Coordinates3d(p[0], p[1], p[Third]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new CoordinateOffset(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new CoordinateSize(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new CoordinateRange(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new CoordinateRangeMutable(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fifth, static p => new CoordinateRect(p[0], p[1], p[Third], p[Fourth]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fifth, static p => new CoordinateLine(p[0], p[1], p[Third], p[Fourth]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new CoordinatePath(_paths[p[0]], p[1] > 0), static (a, b) => a == b, static (a, b) => a != b, 1)
            + Compares(Third, static p => new PolarCoordinates(p[0], Angle.FromDegrees(p[1])), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fifth, static p => new RootedCoordinateVector(new(p[0], p[1]), new Vector2(p[Third], p[Fourth])), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(1, static p => Angle.FromDegrees(p[0]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fourth, static p => new DataPoint(p[0], p[1], p[Third]), static (a, b) => a == b, static (a, b) => a != b);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the axis and range types.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_CompareEveryPart()
    {
        var checks = Compares(Fifth, static p => new AxisLimits(p[0], p[1], p[Third], p[Fourth]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fifth, CreateExpanding, static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Sixth + 1, CreateLimits3d, static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new Range(p[0], p[1] + Above), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new SignalRangeY(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fourth, static p => new Tick(p[0], p[1].ToString(), p[Third] > 0), static (a, b) => a == b, static (a, b) => a != b, 1)
            + Compares(Fifth, CreatePrice, static (a, b) => a == b, static (a, b) => a != b);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the pixel types.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pixels_CompareEveryPart()
    {
        var checks = Compares(Third, static p => new Pixel(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new PixelSize(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(1, static p => new PixelLength(p[0]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new PixelRangeX(p[0], p[1] + Above), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new PixelRangeY(p[0], p[1] + Above), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fifth, static p => new PixelRect(p[0], p[1] + Above, p[Third] + Above, p[Fourth]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fifth, static p => new PixelLine(p[0], p[1], p[Third], p[Fourth]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fifth, static p => new PixelPadding(p[0], p[1], p[Third], p[Fourth]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Sixth, static p => new PixelColumn(p[0], p[1], p[Third], p[Fourth], p[Fifth]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new PixelPath(_pixelPaths[p[0]], p[1] > 0), static (a, b) => a == b, static (a, b) => a != b, 1)
            + Compares(Fifth, static p => new RootedPixelVector(new(p[0], p[1]), new Vector2(p[Third], p[Fourth])), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fifth, static p => new FractionRect(p[0] * Tenth, p[1] * Tenth, p[Third] * Tenth, p[Fourth] * Tenth), static (a, b) => a == b, static (a, b) => a != b);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the style, layout and file types.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StylesAndLayouts_CompareEveryPart()
    {
        var checks = Compares(Fifth, static p => new Color((byte)p[0], (byte)p[1], (byte)p[Third], (byte)p[Fourth]), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fourth, static p => new LinePattern(_numbers[p[0]], p[1], p[Third].ToString()), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new Layout(new(p[0], 1F), new(p[1], 1F), [], []), static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Sixth, CreateText, static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Fifth, CreateLegend, static (a, b) => a == b, static (a, b) => a != b)
            + Compares(Third, static p => new BitmapHeader(p[0] + 1, p[1] + 1), static (a, b) => a == b, static (a, b) => a != b);

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(default(LegendLayout).GetHashCode()).IsEqualTo(default(LegendLayout).GetHashCode());
        await Assert.That(default(LinePattern) == default).IsTrue();
        await Assert.That(default(LinePattern).GetHashCode()).IsEqualTo(default(LinePattern).GetHashCode());
        await Assert.That(default(MeasuredText).GetHashCode()).IsEqualTo(default(MeasuredText).GetHashCode());
        await Assert.That(default(Tick).GetHashCode()).IsEqualTo(default(Tick).GetHashCode());
        await Assert.That(default(PixelPath).GetHashCode()).IsEqualTo(default(PixelPath).GetHashCode());
        await Assert.That(default(CoordinatePath).GetHashCode()).IsEqualTo(default(CoordinatePath).GetHashCode());
    }

    /// <summary>Checks growing limits can be compared with fixed limits, and are never equal to nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExpandingLimits_CompareWithFixedLimits()
    {
        var checks = PropertyCheck.Holds(Pairs(Fifth), static pair =>
        {
            var expanding = CreateExpanding(pair.First);
            AxisLimits limits = new(pair.Second[0], pair.Second[1], pair.Second[Third], pair.Second[Fourth]);
            var expected = pair.First.AsSpan().SequenceEqual(pair.Second);
            return expanding.Equals(limits) == expected && expanding == limits == expected && expanding != limits != expected;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(new ExpandingAxisLimits().Equals((ExpandingAxisLimits?)null)).IsFalse();
        await Assert.That(new CoordinateRangeMutable(0, 1).Equals((CoordinateRangeMutable?)null)).IsFalse();
    }

    /// <summary>Checks a type is equal exactly when the parts it was made from are the same.</summary>
    /// <typeparam name="T">The type to check.</typeparam>
    /// <param name="count">The number of parts.</param>
    /// <param name="create">Makes a value from its parts.</param>
    /// <param name="equal">The equality operator.</param>
    /// <param name="different">The inequality operator.</param>
    /// <param name="largestLast">The largest last part, which is 1 when that part is a yes or no.</param>
    /// <returns>The number of pairs checked.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static long Compares<T>(int count, Func<int[], T> create, Func<T, T, bool> equal, Func<T, T, bool> different, int largestLast = MaximumPart)
        where T : IEquatable<T> =>
        PropertyCheck.Holds(Pairs(count), pair =>
        {
            pair.First[count - 1] = Math.Min(pair.First[count - 1], largestLast);
            pair.Second[count - 1] = Math.Min(pair.Second[count - 1], largestLast);
            var expected = pair.First.AsSpan().SequenceEqual(pair.Second);
            var first = create(pair.First);
            var second = create(pair.Second);
            return first.Equals(second) == expected
                && first.Equals((object)second) == expected
                && equal(first, second) == expected
                && different(first, second) != expected
                && !first.Equals("another type")
                && (!expected || first.GetHashCode() == second.GetHashCode());
        });

    /// <summary>Makes two sets of parts. The second is a copy of the first a third of the time, and differs in one part another third of the time.</summary>
    /// <param name="count">The number of parts.</param>
    /// <returns>The generator.</returns>
    private static Gen<(int[] First, int[] Second)> Pairs(int count) =>
        from first in Gen.Int[0, MaximumPart].Array[count]
        from other in Gen.Int[0, MaximumPart].Array[count]
        from kind in Gen.Int[0, MaximumPart]
        from index in Gen.Int[0, count - 1]
        select ((int[])first.Clone(), Mix(first, other, kind, index));

    /// <summary>Makes the second set of parts.</summary>
    /// <param name="first">The first set.</param>
    /// <param name="other">Unrelated parts.</param>
    /// <param name="kind">Zero for a copy, one for a copy with one part changed, and two for unrelated parts.</param>
    /// <param name="index">The part to change.</param>
    /// <returns>The second set.</returns>
    private static int[] Mix(int[] first, int[] other, int kind, int index)
    {
        var second = (int[])(kind > 1 ? other : first).Clone();
        if (kind == 1)
        {
            second[index] = other[index];
        }

        return second;
    }

    /// <summary>Makes growing limits.</summary>
    /// <param name="parts">The four limits.</param>
    /// <returns>The limits.</returns>
    private static ExpandingAxisLimits CreateExpanding(int[] parts)
    {
        ExpandingAxisLimits limits = new();
        limits.SetX(parts[0], parts[1]);
        limits.SetY(parts[Third], parts[Fourth]);
        return limits;
    }

    /// <summary>Makes limits around two points.</summary>
    /// <param name="parts">The three smallest limits, then how far each largest one is above a fixed value.</param>
    /// <returns>The limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static AxisLimits3d CreateLimits3d(int[] parts) => AxisLimits3d.FromPoints(
        [new(parts[0], parts[1], parts[Third]), new(parts[Fourth] + Above, parts[Fifth] + Above, parts[Sixth] + Above)]);

    /// <summary>Makes a price.</summary>
    /// <param name="parts">The opening price, closing price, day and length.</param>
    /// <returns>The price.</returns>
    private static OHLC CreatePrice(int[] parts) => new(
        parts[0],
        Above,
        -Above,
        parts[1],
        DateTime.UnixEpoch.AddDays(parts[Third]),
        TimeSpan.FromDays(parts[Fourth]));

    /// <summary>Makes measured text.</summary>
    /// <param name="parts">The five parts.</param>
    /// <returns>The measurement.</returns>
    private static MeasuredText CreateText(int[] parts) => new()
    {
        Size = new(parts[0], 1F),
        LineHeight = parts[1],
        LineWidths = _numbers[parts[Third]],
        VerticalOffset = parts[Fourth],
        Bottom = parts[Fifth],
    };

    /// <summary>Makes a legend layout.</summary>
    /// <param name="parts">The four parts.</param>
    /// <returns>The layout.</returns>
    private static LegendLayout CreateLegend(int[] parts) => new()
    {
        LegendItems = _items[parts[0]],
        LegendRect = new(parts[1], 1F),
        LabelRects = _rects[parts[Third]],
        SymbolRects = _rects[parts[Fourth]],
    };
}

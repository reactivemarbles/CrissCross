// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Numerics;
using CrissCross.Plot.PathStrategies;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the shape of arrows in a vector field.</summary>
public sealed class ArrowsPropertyTests
{
    /// <summary>The largest position, length and width.</summary>
    private const int Maximum = 50;

    /// <summary>The number of corners in a path: two for the shaft and four for the head.</summary>
    private const int Corners = 6;

    /// <summary>The index of the first side of the head.</summary>
    private const int FirstSide = 3;

    /// <summary>The index of the second side of the head.</summary>
    private const int SecondSide = 5;

    /// <summary>How wide each side of a head is, as a part of the arrow's length.</summary>
    private const float SideFraction = 0.2F;

    /// <summary>The middle of an arrow, as a part of its length.</summary>
    private const float Middle = 0.5F;

    /// <summary>The largest rounding error allowed.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>Checks an arrow points the right way from its anchor, and both sides of its head are as wide as allowed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Arrow_IsTheSameShapeInEveryDirection()
    {
        var parts = Gen.Int[-Maximum, Maximum];
        var inputs = Gen.Select(parts, parts, parts, parts, Gen.Enum<ArrowAnchor>(), Gen.OneOf(Gen.Const(float.PositiveInfinity), Gen.Int[1, Maximum / FirstSide].Select(static width => (float)width)))
            .Where(static input => input.Item3 != 0 || input.Item4 != 0);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (x, y, across, down, anchor, width) = input;
            var vector = new Vector2(across, down);
            using var path = Arrows.GetPath([new(new(x, y), vector)], new() { Anchor = anchor }, width);
            var points = Array.ConvertAll(path.Points, static point => new Vector2(point.X, point.Y));
            var (tail, tip) = (points[0], points[1]);
            var held = anchor switch
            {
                ArrowAnchor.Tail => tail,
                ArrowAnchor.Tip => tip,
                _ => Vector2.Lerp(tail, tip, Middle),
            };
            var expected = Math.Min(vector.Length() * SideFraction, width);
            return points.Length >= Corners
                && Vector2.Distance(held, new(x, y)) < Tolerance
                && Vector2.Distance(tip - tail, vector) < Tolerance
                && Math.Abs(GetSide(points[FirstSide] - tail, vector) - expected) < Tolerance
                && Math.Abs(GetSide(points[SecondSide] - tail, vector) + expected) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an unknown anchor is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownAnchor_IsRefused() =>
        await Assert.That(static () => Arrows.GetPath([new(new(0, 0), new(1, 1))], new() { Anchor = (ArrowAnchor)Maximum })).Throws<ArgumentOutOfRangeException>();

    /// <summary>Measures how far a point is to the side of a line.</summary>
    /// <param name="point">The point, from the start of the line.</param>
    /// <param name="line">The direction of the line.</param>
    /// <returns>The distance, which is negative on the other side.</returns>
    private static float GetSide(Vector2 point, Vector2 line) => ((line.X * point.Y) - (line.Y * point.X)) / line.Length();
}

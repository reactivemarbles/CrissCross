// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="Delaunator"/> against the definition of a Delaunay triangulation.</summary>
public sealed class DelaunatorPropertyTests
{
    /// <summary>The side of the square that holds every point.</summary>
    private const int Side = 20;

    /// <summary>The most points to add to the corners.</summary>
    private const int MaximumPoints = 30;

    /// <summary>The number of corners in a triangle.</summary>
    private const int Corners = 3;

    /// <summary>The largest rounding error allowed in a measured length or area.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>
    /// Distinct whole-number points that always include the corners of the square, so that they never lie on one line,
    /// the hull is known, and the tests can use exact arithmetic.
    /// </summary>
    private static readonly Gen<Coordinates3d[]> _points =
        Gen.Select(Gen.Int[0, Side], Gen.Int[0, Side]).Array[0, MaximumPoints].Select(static drawn =>
        {
            HashSet<(int X, int Y)> distinct = [(0, 0), (Side, 0), (Side, Side), (0, Side), .. drawn];
            return Array.ConvertAll([.. distinct], static point => new Coordinates3d(point.X, point.Y, 0));
        });

    /// <summary>Checks no point lies inside the circle through the corners of any triangle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Triangles_HaveNoPointInsideTheirCircle()
    {
        var checks = PropertyCheck.Holds(_points, static points =>
        {
            foreach (var triangle in new Delaunator(points).GetTriangles())
            {
                Coordinates3d[] corners = [.. triangle.Points];
                if (Array.Exists(points, point => IsInsideCircle(corners, point)))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the triangles cover the whole square without overlapping.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Triangles_CoverTheHull()
    {
        var checks = PropertyCheck.Holds(_points, static points =>
        {
            double doubleArea = 0;
            foreach (var triangle in new Delaunator(points).GetTriangles())
            {
                Coordinates3d[] corners = [.. triangle.Points];
                doubleArea += Math.Abs(Cross(corners[0], corners[1], corners[Corners - 1]));
            }

            return Math.Abs(doubleArea - (Side * Side) - (Side * Side)) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks neighbouring triangles agree about the edge they share, and each edge is listed once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HalfEdges_PairUp()
    {
        var checks = PropertyCheck.Holds(_points, static points =>
        {
            var mesh = new Delaunator(points);
            var unpaired = 0;
            for (var edge = 0; edge < mesh.HalfEdges.Length; edge++)
            {
                var opposite = mesh.HalfEdges[edge];
                if (opposite == -1)
                {
                    unpaired++;
                }
                else if (mesh.HalfEdges[opposite] != edge
                    || mesh.Triangles[edge] != mesh.Triangles[Delaunator.NextHalfedge(opposite)]
                    || Delaunator.PreviousHalfedge(Delaunator.NextHalfedge(edge)) != edge)
                {
                    return false;
                }
            }

            var edges = new List<Edge3D>(mesh.GetEdges());
            var shared = new List<Edge3D>(mesh.GetVoronoEdgesBasedOnCircumCenter());
            return unpaired == mesh.Hull.Length
                && new List<Edge3D>(mesh.GetHullEdges()).Count == unpaired
                && edges.Count + shared.Count == mesh.HalfEdges.Length
                && new List<Edge3D>(mesh.GetVoronoEdgesBasedOnCentroids()).Count == shared.Count;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the edges of a triangle join its own corners, and its neighbours are those across its edges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EdgesOfATriangle_JoinItsCorners()
    {
        var checks = PropertyCheck.Holds(_points, static points =>
        {
            var mesh = new Delaunator(points);
            for (var triangle = 0; triangle < mesh.Triangles.Length / Corners; triangle++)
            {
                var corners = mesh.GetTrianglePoints(triangle);
                Edge3D[] edges = [.. mesh.GetEdgesOfTriangle(triangle)];
                if (!Array.ConvertAll(edges, static edge => edge.P).SequenceEqual(corners)
                    || !Array.ConvertAll(edges, static edge => edge.Q).SequenceEqual([corners[1], corners[Corners - 1], corners[0]])
                    || !new List<int>(mesh.TrianglesAdjacentToTriangle(triangle)).TrueForAll(other => new List<int>(mesh.TrianglesAdjacentToTriangle(other)).Contains(triangle)))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each point gets one cell, whose corners are all as far from the point as from the corners of their triangle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VoronoiCells_SurroundEachPoint()
    {
        var checks = PropertyCheck.Holds(_points, static points =>
        {
            var mesh = new Delaunator(points);
            var cells = new List<VoronoiCell>(mesh.GetVoronoiCellsBasedOnCircumcenters());
            var circumcenters = new List<Coordinates3d>();
            for (var triangle = 0; triangle < mesh.Triangles.Length / Corners; triangle++)
            {
                var center = mesh.GetTriangleCircumcenter(triangle);
                var corners = mesh.GetTrianglePoints(triangle);
                if (!Array.TrueForAll(corners, corner => Math.Abs(DistanceBetween(corner, center) - DistanceBetween(corners[0], center)) < Tolerance))
                {
                    return false;
                }

                circumcenters.Add(center);
            }

            return cells.Count == points.Length
                && new List<VoronoiCell>(mesh.GetVoronoiCellsBasedOnCentroids()).Count == points.Length
                && mesh.GetRelaxedPoints().Length == points.Length
                && cells.TrueForAll(cell => Array.TrueForAll(cell.Points, circumcenters.Contains));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks inputs that hold no triangle are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointsWithoutATriangle_AreRefused()
    {
        await Assert.That(static () => new Delaunator(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new Delaunator(new Coordinates3d[Corners - 1])).Throws<ArgumentException>();
        await Assert.That(static () => new Delaunator([new(0, 0, 0), new(1, 1, 0), new(Corners, Corners, 0)])).Throws<Exception>();
        await Assert.That(static () => Delaunator.CreateHull(null!)).Throws<ArgumentNullException>();
        await Assert.That(Delaunator.CreateHull([])).IsEmpty();
    }

    /// <summary>Checks the balance point of a rectangle is its middle, and a flat shape has none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetCentroid_FindsTheMiddle()
    {
        var inputs = Gen.Select(Gen.Int[-Side, Side], Gen.Int[-Side, Side], Gen.Int[1, Side], Gen.Int[1, Side]);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (left, bottom, width, height) = input;
            var centroid = Delaunator.GetCentroid([new(left, bottom, 0), new(left + width, bottom, 0), new(left + width, bottom + height, 0), new(left, bottom + height, 0)]);
            var flat = Delaunator.GetCentroid([new(left, bottom, 0), new(left + width, bottom, 0)]);
            return Math.Abs((centroid.X - left) - (left + width - centroid.X)) < Tolerance
                && Math.Abs((centroid.Y - bottom) - (bottom + height - centroid.Y)) < Tolerance
                && flat == default;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks contour lines over a sloping plane follow the height they are drawn for, including across flat edges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContourLines_FollowTheirHeight()
    {
        var inputs = Gen.Select(_points, Gen.Int[-1, 1], Gen.Int[-1, 1], Gen.Int[-Side, Side]);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (points, slopeX, slopeY, z) = input;
            var network = new TriangulatedIrregularNetwork(Array.ConvertAll(points, point => new Coordinates3d(point.X, point.Y, (point.X * slopeX) + (point.Y * slopeY))));
            var lines = network.GetContourLines([z]);
            return lines.Length > 0 == (z >= network.MinZ && z <= network.MaxZ)
                && network.GetCells().Length == points.Length
                && Array.TrueForAll(lines, line => Array.TrueForAll(line.Path.Points, point => Math.Abs((point.X * slopeX) + (point.Y * slopeY) - z) < Tolerance));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks heights start at the lowest point, rise by the interval and stay within the points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContourHeights_StayWithinThePoints()
    {
        var network = new TriangulatedIrregularNetwork([new(0, 0, 0), new(Side, 0, Side), new(0, Side, 0)]);

        await Assert.That(network.GetZsByInterval(Side)).IsEquivalentTo([0D, Side]);
        await Assert.That(network.GetZsByCount(1)).IsEquivalentTo([0D, Side / (Corners - 1D), Side]);
        await Assert.That(network.GetLines().Length).IsEqualTo(Corners);
        await Assert.That(() => network.Update([])).Throws<InvalidOperationException>();
    }

    /// <summary>Checks whether a point is strictly inside the circle through three corners. Exact for whole numbers.</summary>
    /// <param name="corners">The corners.</param>
    /// <param name="point">The point.</param>
    /// <returns>Whether the point is inside.</returns>
    private static bool IsInsideCircle(Coordinates3d[] corners, Coordinates3d point)
    {
        var (a, b, c) = (corners[0], corners[1], corners[Corners - 1]);
        var determinant = (SquaredDistance(a, point) * Cross(point, b, c))
            + (SquaredDistance(b, point) * Cross(point, c, a))
            + (SquaredDistance(c, point) * Cross(point, a, b));
        return determinant * Cross(a, b, c) > 0;
    }

    /// <summary>Gets twice the signed area of a triangle.</summary>
    /// <param name="a">The first corner.</param>
    /// <param name="b">The second corner.</param>
    /// <param name="c">The third corner.</param>
    /// <returns>Twice the area, positive when the corners turn left.</returns>
    private static double Cross(Coordinates3d a, Coordinates3d b, Coordinates3d c) => ((b.X - a.X) * (c.Y - a.Y)) - ((b.Y - a.Y) * (c.X - a.X));

    /// <summary>Gets the squared distance between two points.</summary>
    /// <param name="a">The first point.</param>
    /// <param name="b">The second point.</param>
    /// <returns>The squared distance.</returns>
    private static double SquaredDistance(Coordinates3d a, Coordinates3d b) => ((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y));

    /// <summary>Gets the distance between two points.</summary>
    /// <param name="a">The first point.</param>
    /// <param name="b">The second point.</param>
    /// <returns>The distance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double DistanceBetween(Coordinates3d a, Coordinates3d b) => Math.Sqrt(SquaredDistance(a, b));
}

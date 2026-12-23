// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Triangulation;

/// <summary>Extracts contour lines from values arranged on a rectangular coordinate grid.</summary>
public static class RectangularGrid
{
    /// <summary>The bit assigned to a lower-left vertex above the contour level.</summary>
    private const int BottomLeft = 1;

    /// <summary>The bit assigned to a lower-right vertex above the contour level.</summary>
    private const int BottomRight = 2;

    /// <summary>The bit assigned to an upper-right vertex above the contour level.</summary>
    private const int TopRight = 4;

    /// <summary>The bit assigned to an upper-left vertex above the contour level.</summary>
    private const int TopLeft = 8;

    /// <summary>The marching-squares index when all four vertices are above the contour.</summary>
    private const int AllCornersAbove = BottomLeft | BottomRight | TopRight | TopLeft;

    /// <summary>The first ambiguous marching-squares saddle case.</summary>
    private const int SaddleCaseA = BottomLeft | TopRight;

    /// <summary>The second ambiguous marching-squares saddle case.</summary>
    private const int SaddleCaseB = BottomRight | TopLeft;

    /// <summary>The number of vertices used to compute a cell's average Z value.</summary>
    private const int CornerCount = 4;

    /// <summary>Creates contour lines for the requested Z levels on a rectangular grid.</summary>
    /// <param name="coordinateGrid">The coordinates and Z values arranged by row and column.</param>
    /// <param name="zs">The Z levels at which to extract contours.</param>
    /// <param name="fixContourDirections">Whether to orient closed contours from the top and open contours from the left.</param>
    /// <returns>The contour lines, grouped by the order of the requested Z levels.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "Style",
        "SST2309",
        Justification = "The optional default is part of the established public API and must remain for source compatibility.")]
    public static List<ContourLine> GetContourLines(RectangularGrid<Coordinates3d> coordinateGrid, double[] zs, bool fixContourDirections = true)
    {
        var gridWidth = coordinateGrid.GetLength(1);
        List<ContourLine> result = [];

        foreach (var z in zs)
        {
            Dictionary<int, EdgeLine> edgeLines = [];
            foreach (var edgeLine in MarchingSquares(coordinateGrid, z))
            {
                edgeLines.Add(edgeLine.CellID, edgeLine);
            }

            foreach (var mergedPath in MergeContourParts(edgeLines, gridWidth))
            {
                List<Coordinates> points = [];
                foreach (var edge in mergedPath)
                {
                    points.Add(edge.Interpolate(coordinateGrid, z));
                }

                result.Add(new(CoordinatePath.Open(points), z));
            }
        }

        return fixContourDirections ? FixContourDirections(result) : result;
    }

    /// <summary>Orients closed contours from their highest point and open contours from their leftmost endpoint.</summary>
    /// <param name="contours">The contours to orient.</param>
    /// <returns>The same list with its contour paths reoriented in place.</returns>
    public static List<ContourLine> FixContourDirections(List<ContourLine> contours)
    {
        for (var i = 0; i < contours.Count; i++)
        {
            var points = contours[i].Path.Points;
            if (points[0] == points[^1])
            {
                FixClosedContourDirection(contours, i, points);
                continue;
            }

            if (points[0].X > points[^1].X)
            {
                ReverseOpenContour(contours, i, points);
            }
        }

        return contours;
    }

    /// <summary>Determines the marching-squares edge lines for every cell in the grid.</summary>
    /// <param name="coordinateGrid">The coordinates and Z values arranged by row and column.</param>
    /// <param name="z">The contour level.</param>
    /// <returns>The edge lines produced by the non-empty grid cells.</returns>
    private static IEnumerable<EdgeLine> MarchingSquares(RectangularGrid<Coordinates3d> coordinateGrid, double z)
    {
        var gridWidth = coordinateGrid.GetLength(1);
        for (var j = 0; j < coordinateGrid.GetLength(0) - 1; j++)
        {
            for (var i = 0; i < gridWidth - 1; i++)
            {
                var edgeLine = CreateCellEdgeLine(coordinateGrid, z, i, j);
                if (edgeLine is not null)
                {
                    yield return edgeLine;
                }
            }
        }
    }

    /// <summary>Creates edge lines for one cell, or returns <see langword="null"/> when the cell has no contour.</summary>
    /// <param name="coordinateGrid">The coordinates and Z values arranged by row and column.</param>
    /// <param name="z">The contour level.</param>
    /// <param name="i">The column of the cell's lower-left vertex.</param>
    /// <param name="j">The row of the cell's lower-left vertex.</param>
    /// <returns>The cell's edge lines, or <see langword="null"/> for an empty cell.</returns>
    /// <exception cref="InvalidOperationException">The operation is not valid in the current state.</exception>
    private static EdgeLine? CreateCellEdgeLine(RectangularGrid<Coordinates3d> coordinateGrid, double z, int i, int j)
    {
        Vertex lowerLeft = new(i, j);
        Vertex upperLeft = new(i, j + 1);
        Vertex lowerRight = new(i + 1, j);
        Vertex upperRight = new(i + 1, j + 1);
        var cellID = (j * coordinateGrid.GetLength(1)) + i;
        var index = GetCellIndex(coordinateGrid, z, lowerLeft, lowerRight, upperRight, upperLeft);

        if (index is 0 or AllCornersAbove)
        {
            return null;
        }

        IEdge left = new VerticalEdge(lowerLeft);
        IEdge right = new VerticalEdge(lowerRight);
        IEdge bottom = new HorizontalEdge(lowerLeft);
        IEdge top = new HorizontalEdge(upperLeft);

        return index switch
        {
            BottomLeft or (AllCornersAbove - BottomLeft) => new EdgeLine(left, bottom, cellID),
            BottomRight or (AllCornersAbove - BottomRight) => new EdgeLine(bottom, right, cellID),
            (BottomLeft | BottomRight) or (AllCornersAbove - (BottomLeft | BottomRight)) => new EdgeLine(left, right, cellID),
            TopRight or (AllCornersAbove - TopRight) => new EdgeLine(top, right, cellID),
            SaddleCaseA => new EdgeLinePair(left, top, bottom, right, cellID),
            (BottomRight | TopRight) or (AllCornersAbove - (BottomRight | TopRight)) => new EdgeLine(bottom, top, cellID),
            (BottomLeft | BottomRight | TopRight) or TopLeft => new EdgeLine(left, top, cellID),
            SaddleCaseB => new EdgeLinePair(left, bottom, top, right, cellID),
            _ => throw new InvalidOperationException("Unexpected marching-squares case."),
        };
    }

    /// <summary>Calculates the four-corner marching-squares case and resolves saddle cases.</summary>
    /// <param name="coordinateGrid">The coordinates and Z values arranged by row and column.</param>
    /// <param name="z">The contour level.</param>
    /// <param name="lowerLeft">The cell's lower-left vertex.</param>
    /// <param name="lowerRight">The cell's lower-right vertex.</param>
    /// <param name="upperRight">The cell's upper-right vertex.</param>
    /// <param name="upperLeft">The cell's upper-left vertex.</param>
    /// <returns>The case index for the cell.</returns>
    private static int GetCellIndex(RectangularGrid<Coordinates3d> coordinateGrid, double z, Vertex lowerLeft, Vertex lowerRight, Vertex upperRight, Vertex upperLeft)
    {
        var index = 0;
        if (coordinateGrid[lowerLeft.j, lowerLeft.i].Z > z)
        {
            index |= BottomLeft;
        }

        if (coordinateGrid[lowerRight.j, lowerRight.i].Z > z)
        {
            index |= BottomRight;
        }

        if (coordinateGrid[upperRight.j, upperRight.i].Z > z)
        {
            index |= TopRight;
        }

        if (coordinateGrid[upperLeft.j, upperLeft.i].Z > z)
        {
            index |= TopLeft;
        }

        return index is SaddleCaseA or SaddleCaseB
            ? ResolveSaddleCase(coordinateGrid, z, index, lowerLeft, lowerRight, upperRight, upperLeft)
            : index;
    }

    /// <summary>Uses the cell's average Z value to choose a consistent saddle-case connection.</summary>
    /// <param name="coordinateGrid">The coordinates and Z values arranged by row and column.</param>
    /// <param name="z">The contour level.</param>
    /// <param name="index">The saddle-case index.</param>
    /// <param name="lowerLeft">The cell's lower-left vertex.</param>
    /// <param name="lowerRight">The cell's lower-right vertex.</param>
    /// <param name="upperRight">The cell's upper-right vertex.</param>
    /// <param name="upperLeft">The cell's upper-left vertex.</param>
    /// <returns>The resolved saddle-case index.</returns>
    private static int ResolveSaddleCase(RectangularGrid<Coordinates3d> coordinateGrid, double z, int index, Vertex lowerLeft, Vertex lowerRight, Vertex upperRight, Vertex upperLeft)
    {
        var midpoint = coordinateGrid[lowerLeft.j, lowerLeft.i].Z
                       + coordinateGrid[lowerRight.j, lowerRight.i].Z
                       + coordinateGrid[upperRight.j, upperRight.i].Z
                       + coordinateGrid[upperLeft.j, upperLeft.i].Z;
        midpoint /= CornerCount;
        return midpoint <= z ? AllCornersAbove - index : index;
    }

    /// <summary>Merges adjacent cell edge lines into complete contour paths.</summary>
    /// <param name="edgeLines">The edge lines keyed by their source cell IDs.</param>
    /// <param name="gridWidth">The number of columns in the coordinate grid.</param>
    /// <returns>The merged contour paths.</returns>
    private static List<List<IEdge>> MergeContourParts(Dictionary<int, EdgeLine> edgeLines, int gridWidth)
    {
        List<List<IEdge>> paths = [];
        int[] cells = [.. edgeLines.Keys];
        foreach (var cell in cells)
        {
            // A saddle cell holds two lines, so it can start two paths.
            while (edgeLines.TryGetValue(cell, out var line))
            {
                RemoveFirstLine(edgeLines, line);
                List<IEdge> path = [line.First];
                FollowNeighbors(path, cell, edgeLines, gridWidth);
                path.Reverse();
                path.Add(line.Second);
                FollowNeighbors(path, cell, edgeLines, gridWidth);
                paths.Add(path);
            }
        }

        return paths;
    }

    /// <summary>Follows neighboring cells from the end of a path until it reaches a boundary or its own start.</summary>
    /// <param name="path">The path to extend.</param>
    /// <param name="startCellId">The ID of the cell containing the last edge of the path.</param>
    /// <param name="edgeLines">The remaining edge lines keyed by cell ID.</param>
    /// <param name="gridWidth">The number of columns in the coordinate grid.</param>
    private static void FollowNeighbors(List<IEdge> path, int startCellId, Dictionary<int, EdgeLine> edgeLines, int gridWidth)
    {
        var current = path[^1];
        var cell = GetNeighborCell(current, startCellId, gridWidth);
        while (TakeNextEdge(edgeLines, cell, current) is { } next)
        {
            path.Add(next);
            current = next;
            cell = GetNeighborCell(current, cell, gridWidth);
        }
    }

    /// <summary>Removes the line that continues a contour through a cell. The other line of a saddle cell stays.</summary>
    /// <param name="edgeLines">The remaining edge lines keyed by cell ID.</param>
    /// <param name="cell">The ID of the cell.</param>
    /// <param name="current">The edge where the contour enters the cell.</param>
    /// <returns>The edge where the contour leaves the cell, or <see langword="null"/> when no line there continues it.</returns>
    private static IEdge? TakeNextEdge(Dictionary<int, EdgeLine> edgeLines, int cell, IEdge current)
    {
        if (!edgeLines.TryGetValue(cell, out var line))
        {
            return null;
        }

        if (GetOtherEnd(line.First, line.Second, current) is { } end)
        {
            RemoveFirstLine(edgeLines, line);
            return end;
        }

        if (line is not EdgeLinePair pair || GetOtherEnd(pair.First1, pair.Second1, current) is not { } otherEnd)
        {
            return null;
        }

        edgeLines[cell] = new(pair.First, pair.Second, cell);
        return otherEnd;
    }

    /// <summary>Removes the first line of a cell. The second line of a saddle cell stays.</summary>
    /// <param name="edgeLines">The remaining edge lines keyed by cell ID.</param>
    /// <param name="line">The lines of the cell.</param>
    private static void RemoveFirstLine(Dictionary<int, EdgeLine> edgeLines, EdgeLine line)
    {
        if (line is EdgeLinePair pair)
        {
            edgeLines[line.CellID] = new(pair.First1, pair.Second1, line.CellID);
            return;
        }

        _ = edgeLines.Remove(line.CellID);
    }

    /// <summary>Gets the end of a line that is not the given one.</summary>
    /// <param name="first">One end of the line.</param>
    /// <param name="second">The other end of the line.</param>
    /// <param name="current">The known end.</param>
    /// <returns>The other end, or <see langword="null"/> when the line does not reach the known end.</returns>
    private static IEdge? GetOtherEnd(IEdge first, IEdge second, IEdge current)
    {
        if (first.Equals(current))
        {
            return second;
        }

        return second.Equals(current) ? first : null;
    }

    /// <summary>Gets the neighboring cell across an edge.</summary>
    /// <param name="edge">The edge shared with the neighboring cell.</param>
    /// <param name="edgeCell">The current cell ID.</param>
    /// <param name="gridWidth">The number of columns in the coordinate grid.</param>
    /// <returns>The neighboring cell ID.</returns>
    private static int GetNeighborCell(IEdge edge, int edgeCell, int gridWidth)
    {
        var step = edge is VerticalEdge ? 1 : gridWidth;
        return (edge.First.j * gridWidth) + edge.First.i == edgeCell ? edgeCell - step : edgeCell + step;
    }

    /// <summary>Rotates a closed contour so its highest point is first.</summary>
    /// <param name="contours">The contours to update.</param>
    /// <param name="contourIndex">The index of the contour to rotate.</param>
    /// <param name="points">The points of the contour to rotate.</param>
    private static void FixClosedContourDirection(List<ContourLine> contours, int contourIndex, Coordinates[] points)
    {
        var maximumY = points[0].Y;
        var maximumIndex = 0;
        for (var i = 0; i < points.Length; i++)
        {
            if (!(points[i].Y > maximumY))
            {
                continue;
            }

            maximumY = points[i].Y;
            maximumIndex = i;
        }

        if (maximumIndex == 0)
        {
            return;
        }

        var rotatedPoints = new Coordinates[points.Length];
        var destinationIndex = 0;
        for (var i = maximumIndex; i < points.Length; i++)
        {
            rotatedPoints[destinationIndex] = points[i];
            destinationIndex++;
        }

        for (var i = 1; i < maximumIndex; i++)
        {
            rotatedPoints[destinationIndex] = points[i];
            destinationIndex++;
        }

        rotatedPoints[destinationIndex] = points[maximumIndex];
        contours[contourIndex] = new(CoordinatePath.Open(rotatedPoints), contours[contourIndex].Z);
    }

    /// <summary>Reverses an open contour so its leftmost endpoint is first.</summary>
    /// <param name="contours">The contours to update.</param>
    /// <param name="contourIndex">The index of the contour to reverse.</param>
    /// <param name="points">The points of the contour to reverse.</param>
    private static void ReverseOpenContour(List<ContourLine> contours, int contourIndex, Coordinates[] points)
    {
        var reversedPoints = new Coordinates[points.Length];
        for (var i = 0; i < points.Length; i++)
        {
            reversedPoints[i] = points[points.Length - i - 1];
        }

        contours[contourIndex] = new(CoordinatePath.Open(reversedPoints), contours[contourIndex].Z);
    }
}

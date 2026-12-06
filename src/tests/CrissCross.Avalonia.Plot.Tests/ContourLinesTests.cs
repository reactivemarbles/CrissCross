// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Tests contour level selection.</summary>
public sealed class ContourLinesTests
{
    /// <summary>Verifies that empty levels draw zero contours and null levels calculate them.</summary>
    /// <returns>A task that completes after the assertions.</returns>
    [Test]
    public async Task SetContourLineLevels_DistinguishesEmptyLevelsFromAutomaticLevels()
    {
        const double highestElevation = 2;
        var contours = new ContourLines();
        var coordinates = new RectangularGrid<Coordinates3d>(
            [
                [new(0, 0, 0), new(1, 0, 1)],
                [new(0, 1, 1), new(1, 1, highestElevation)],
            ]);

        contours.SetContourLineLevels([]);
        contours.Update(coordinates);

        await Assert.That(contours.Lines.Count).IsEqualTo(0);

        contours.SetContourLineLevels(null);
        contours.Update(coordinates);

        await Assert.That(contours.Lines.Count).IsGreaterThan(0);
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the geometry of <see cref="Arc"/>.</summary>
public sealed class ArcTests
{
    /// <summary>The horizontal radius of the test ellipse.</summary>
    private const double Horizontal = 50D;

    /// <summary>The vertical radius of the test ellipse.</summary>
    private const double Vertical = 20D;

    /// <summary>The largest accepted rounding error.</summary>
    private const double Tolerance = 1E-9;

    /// <summary>Only a sweep above half a circle needs the large segment.</summary>
    /// <param name="start">The start angle.</param>
    /// <param name="end">The end angle.</param>
    /// <param name="expected">Whether the segment is large.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 90D, false)]
    [Arguments(0D, 180D, false)]
    [Arguments(0D, 181D, true)]
    [Arguments(0D, 270D, true)]
    [Arguments(270D, 0D, true)]
    [Arguments(-100D, 100D, true)]
    public async Task IsLarge_FollowsTheSweep(double start, double end, bool expected) =>
        await Assert.That(Arc.IsLarge(start, end)).IsEqualTo(expected);

    /// <summary>Angles start at the top and grow in the direction of the arc.</summary>
    /// <param name="angle">The angle.</param>
    /// <param name="counterclockwise">Whether angles grow to the left.</param>
    /// <param name="x">The expected horizontal position.</param>
    /// <param name="y">The expected vertical position.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, false, 50D, 0D)]
    [Arguments(90D, false, 100D, 20D)]
    [Arguments(180D, false, 50D, 40D)]
    [Arguments(270D, false, 0D, 20D)]
    [Arguments(450D, false, 100D, 20D)]
    [Arguments(-90D, false, 0D, 20D)]
    [Arguments(0D, true, 50D, 0D)]
    [Arguments(90D, true, 0D, 20D)]
    [Arguments(180D, true, 50D, 40D)]
    [Arguments(270D, true, 100D, 20D)]
    public async Task GetPoint_StartsAtTheTop(double angle, bool counterclockwise, double x, double y)
    {
        var direction = counterclockwise ? SweepDirection.Counterclockwise : SweepDirection.Clockwise;

        var point = Arc.GetPoint(angle, (Horizontal, Vertical), direction);

        await Assert.That(point.X).IsEqualTo(x).Within(Tolerance);
        await Assert.That(point.Y).IsEqualTo(y).Within(Tolerance);
    }
}

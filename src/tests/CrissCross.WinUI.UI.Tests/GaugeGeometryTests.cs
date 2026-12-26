// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the geometry of <see cref="GaugeGeometry"/>.</summary>
public sealed class GaugeGeometryTests
{
    /// <summary>The end of the range.</summary>
    private const double Maximum = 100D;

    /// <summary>The angle of the whole range.</summary>
    private const double Sweep = 240D;

    /// <summary>The start of the optimal range.</summary>
    private const double OptimalStart = 40D;

    /// <summary>The end of the optimal range.</summary>
    private const double OptimalEnd = 60D;

    /// <summary>The largest accepted rounding error.</summary>
    private const double Tolerance = 1E-9;

    /// <summary>The angle grows evenly with the value.</summary>
    /// <param name="value">The value.</param>
    /// <param name="expected">The expected angle.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 0D)]
    [Arguments(50D, 120D)]
    [Arguments(100D, 240D)]
    [Arguments(-1D, 0D)]
    [Arguments(101D, 240D)]
    [Arguments(double.NegativeInfinity, 0D)]
    [Arguments(double.PositiveInfinity, 240D)]
    [Arguments(double.NaN, 0D)]
    public async Task GetSweepOffset_IsProportionalToTheValue(double value, double expected) =>
        await Assert.That(GaugeGeometry.GetSweepOffset(value, 0D, Maximum, Sweep)).IsEqualTo(expected);

    /// <summary>The start of the scale can differ from zero, and a scale without length has no angle.</summary>
    /// <param name="minimum">The lower limit.</param>
    /// <param name="maximum">The upper limit.</param>
    /// <param name="expected">The expected angle of the value zero.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-100D, 100D, 120D)]
    [Arguments(-50D, 150D, 60D)]
    [Arguments(0D, 0D, 0D)]
    [Arguments(10D, -10D, 0D)]
    public async Task GetSweepOffset_StartsAtTheMinimum(double minimum, double maximum, double expected) =>
        await Assert.That(GaugeGeometry.GetSweepOffset(0D, minimum, maximum, Sweep)).IsEqualTo(expected);

    /// <summary>The optimal range stays on the scale and never runs backward.</summary>
    /// <param name="start">The requested start.</param>
    /// <param name="end">The requested end.</param>
    /// <param name="expectedStart">The expected start.</param>
    /// <param name="expectedEnd">The expected end.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(40D, 60D, 40D, 60D)]
    [Arguments(-10D, 110D, 0D, 100D)]
    [Arguments(60D, 40D, 60D, 60D)]
    [Arguments(-20D, -10D, 0D, 0D)]
    [Arguments(120D, 130D, 100D, 100D)]
    public async Task GetOptimalRange_StaysOnTheScale(double start, double end, double expectedStart, double expectedEnd) =>
        await Assert.That(GaugeGeometry.GetOptimalRange(0D, Maximum, start, end)).IsEqualTo((expectedStart, expectedEnd));

    /// <summary>Both limits belong to the optimal range.</summary>
    /// <param name="value">The reading.</param>
    /// <param name="expected">The expected part of the scale.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(39.9D, "Below")]
    [Arguments(40D, "Optimal")]
    [Arguments(60D, "Optimal")]
    [Arguments(60.1D, "Above")]
    public async Task GetRange_IncludesTheLimits(double value, string expected) =>
        await Assert.That(GaugeGeometry.GetRange(value, (OptimalStart, OptimalEnd)).ToString()).IsEqualTo(expected);

    /// <summary>A scale never draws an unlimited number of divisions.</summary>
    /// <param name="divisions">The requested number.</param>
    /// <param name="expected">The expected number.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(2.5D, 2.5D)]
    [Arguments(0D, 0D)]
    [Arguments(-1D, 0D)]
    [Arguments(double.NaN, 0D)]
    [Arguments(1001D, 1000D)]
    [Arguments(double.PositiveInfinity, 1000D)]
    public async Task GetDivisionCount_IsLimited(double divisions, double expected) =>
        await Assert.That(GaugeGeometry.GetDivisionCount(divisions)).IsEqualTo(expected);

    /// <summary>Only whole divisions get a tick, and a rounding error does not remove the last one.</summary>
    /// <param name="divisions">The length in divisions.</param>
    /// <param name="expected">The expected number of ticks.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 0)]
    [Arguments(2.5D, 2)]
    [Arguments(3D, 3)]
    [Arguments(2.9999999999D, 3)]
    public async Task CountTicks_CountsWholeDivisions(double divisions, int expected) =>
        await Assert.That(GaugeGeometry.CountTicks(divisions)).IsEqualTo(expected);

    /// <summary>Minor ticks do not cover the next major tick, and stop at the end of the scale.</summary>
    /// <param name="majorIndex">The major division.</param>
    /// <param name="majorDivisions">The number of major divisions.</param>
    /// <param name="minorDivisions">The number of minor divisions in a major one.</param>
    /// <param name="expected">The expected number of ticks.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 10D, 5D, 4)]
    [Arguments(9, 10D, 5D, 4)]
    [Arguments(0, 10D, 2.5D, 2)]
    [Arguments(2, 2.5D, 4D, 2)]
    [Arguments(2, 2D, 4D, 0)]
    [Arguments(0, 10D, 1D, 0)]
    [Arguments(0, 10D, 0D, 0)]
    public async Task CountMinorTicks_StaysInsideTheMajorDivision(int majorIndex, double majorDivisions, double minorDivisions, int expected) =>
        await Assert.That(GaugeGeometry.CountMinorTicks(majorIndex, majorDivisions, minorDivisions)).IsEqualTo(expected);

    /// <summary>Tick values divide the range evenly and are rounded.</summary>
    /// <param name="index">The tick.</param>
    /// <param name="divisions">The number of divisions.</param>
    /// <param name="precision">The number of decimal places.</param>
    /// <param name="expected">The expected value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 3D, 2, 0D)]
    [Arguments(1, 3D, 2, 33.33D)]
    [Arguments(2, 3D, 0, 67D)]
    [Arguments(1, 3D, -1, 33D)]
    [Arguments(3, 3D, 20, 100D)]
    [Arguments(2, 2.5D, 0, 80D)]
    public async Task GetTickValue_IsRounded(int index, double divisions, int precision, double expected) =>
        await Assert.That(GaugeGeometry.GetTickValue(index, divisions, 0D, Maximum, precision)).IsEqualTo(expected);

    /// <summary>Angles start at the right and grow clockwise.</summary>
    /// <param name="angle">The angle.</param>
    /// <param name="x">The expected horizontal position.</param>
    /// <param name="y">The expected vertical position.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 160D, 100D)]
    [Arguments(90D, 100D, 160D)]
    [Arguments(180D, 40D, 100D)]
    [Arguments(-90D, 100D, 40D)]
    public async Task GetPoint_StartsAtTheRight(double angle, double x, double y)
    {
        var point = GaugeGeometry.GetPoint(Maximum, OptimalEnd, angle);

        await Assert.That(point.X).IsEqualTo(x).Within(Tolerance);
        await Assert.That(point.Y).IsEqualTo(y).Within(Tolerance);
    }

    /// <summary>The middle does not depend on the order of the angles.</summary>
    /// <param name="start">One angle.</param>
    /// <param name="end">The other angle.</param>
    /// <param name="expected">The expected middle.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(150D, 390D, 270D)]
    [Arguments(390D, 150D, 270D)]
    [Arguments(-30D, 30D, 0D)]
    public async Task GetMiddle_IsHalfway(double start, double end, double expected) =>
        await Assert.That(GaugeGeometry.GetMiddle(start, end)).IsEqualTo(expected);

    /// <summary>The pointer needs the same time for the same angle in both directions.</summary>
    /// <param name="from">The first angle.</param>
    /// <param name="to">The last angle.</param>
    /// <param name="milliseconds">The expected time.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 100D, 600D)]
    [Arguments(100D, 0D, 600D)]
    [Arguments(50D, 50D, 0D)]
    public async Task GetPointerDuration_FollowsTheAngle(double from, double to, double milliseconds) =>
        await Assert.That(GaugeGeometry.GetPointerDuration(from, to)).IsEqualTo(TimeSpan.FromMilliseconds(milliseconds));

    /// <summary>An unchanged reading becomes an error after the time-out, at two checks per second.</summary>
    /// <param name="hasChanged">Whether the reading changed.</param>
    /// <param name="unchangedChecks">The number of checks before this one.</param>
    /// <param name="timeOutSeconds">The time-out.</param>
    /// <param name="expectedChecks">The expected number of checks.</param>
    /// <param name="expectedError">Whether an error is expected, or null for no decision.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, 9, 5, 0, false)]
    [Arguments(false, 0, 5, 1, null)]
    [Arguments(false, 8, 5, 9, null)]
    [Arguments(false, 9, 5, 0, true)]
    [Arguments(false, 100, int.MaxValue, 101, null)]
    public async Task CheckReading_ReportsAnErrorAfterTheTimeOut(
        bool hasChanged,
        int unchangedChecks,
        int timeOutSeconds,
        int expectedChecks,
        bool? expectedError) =>
        await Assert.That(GaugeGeometry.CheckReading(hasChanged, unchangedChecks, timeOutSeconds)).IsEqualTo((expectedChecks, expectedError));
}

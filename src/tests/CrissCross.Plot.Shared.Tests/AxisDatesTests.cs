// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how positions on a time axis are shown as text.</summary>
[NotInParallel]
public sealed class AxisDatesTests
{
    /// <summary>The format of a time.</summary>
    private const string TimeFormat = "T";

    /// <summary>Checks a position is a date exactly when .NET can convert it.</summary>
    /// <param name="position">The position.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(46_000.5)]
    [Arguments(-657_434)]
    [Arguments(-657_435)]
    [Arguments(-657_435.5)]
    [Arguments(2_958_465.9)]
    [Arguments(2_958_465.999_999_988)]
    [Arguments(2_958_465.999_999_995)]
    [Arguments(2_958_466)]
    [Arguments(double.MaxValue)]
    [Arguments(double.NaN)]
    [Arguments(double.NegativeInfinity)]
    public async Task Position_IsADateWhenItConverts(double position)
    {
        string expected;
        try
        {
            expected = DateTime.FromOADate(position).ToString(TimeFormat, CultureInfo.CurrentCulture);
        }
        catch (ArgumentException)
        {
            expected = position.ToString("F2", CultureInfo.CurrentCulture);
        }

        await Assert.That(AxisDates.ToText(position, TimeFormat)).IsEqualTo(expected);
    }

    /// <summary>Checks a crosshair follows the pointer past the last date without failing.</summary>
    /// <param name="hasDates">Whether the chart shows dates.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Crosshair_FollowsThePointerAnywhere(bool hasDates)
    {
        const double PastTheLastDate = 3_000_000;
        var labels = await PlotTestApp.Run(() =>
        {
            using var pointer = new Signal<Coordinates>();
            using var crosshair = new Crosshair_UI(new(), ("Pointer", 0), "Blue", new CrosshairUIOptions(hasDates, false, false, pointer, TimeProvider.System));
            pointer.OnNext(new(PastTheLastDate, 1));
            var past = crosshair.ChartSettings.MarkerText!.LabelText;
            pointer.OnNext(new(1, 1));
            return (past, crosshair.ChartSettings.MarkerText!.LabelText);
        });

        var number = PastTheLastDate.ToString(hasDates ? "F2" : "0.##", CultureInfo.CurrentCulture);
        var first = hasDates ? DateTime.FromOADate(1).ToString(TimeFormat, CultureInfo.CurrentCulture) : "1";
        await Assert.That(labels).IsEqualTo(($"1\n{number}", $"1\n{first}"));
    }
}

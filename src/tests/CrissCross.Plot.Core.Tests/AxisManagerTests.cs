// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AutoScalers;
using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.AxisRules;
using CrissCross.Plot.Testing;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks adding, replacing, styling and linking the axes of a plot.</summary>
public sealed class AxisManagerTests
{
    /// <summary>The longest a drawing may take.</summary>
    private static readonly TimeSpan _drawingTimeout = TimeSpan.FromSeconds(30);

    /// <summary>Checks zooming out from a view much narrower than a tick does not stop the plot from drawing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapToTicks_AfterANarrowView_FinishesDrawing()
    {
        const double Start = 5;
        const double End = 5.5;
        const double FarStart = -100;
        using var plot = new Plot();
        plot.Axes.SetLimits(Start, Start + 1, Start, Start + 1);
        plot.RenderInMemory();
        plot.Axes.Rules.Add(new SnapToTicksX(plot.Axes.Bottom));
        plot.Axes.Rules.Add(new SnapToTicksY(plot.Axes.Left));
        plot.Axes.SetLimits(FarStart, End, FarStart, End);

        await Assert.That(Task.Run(() => plot.RenderInMemory())).CompletesWithin(_drawingTimeout);
    }

    /// <summary>Checks new axes join the edge they are for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddAxis_JoinsItsEdge()
    {
        using var plot = new Plot();
        var axes = plot.Axes;
        IAxis[] added = [axes.AddLeftAxis(), axes.AddRightAxis(), axes.AddBottomAxis(), axes.AddTopAxis()];
        axes.AddLeftAxis(new LeftAxis());
        axes.AddRightAxis(new RightAxis());
        axes.AddBottomAxis(new BottomAxis());
        axes.AddTopAxis(new TopAxis());
        const int PerEdge = 3;

        foreach (var axis in added)
        {
            await Assert.That(axes.GetAxes(axis.Edge)).Contains(axis).And.Count().IsEqualTo(PerEdge);
            axes.Remove(axis);
            await Assert.That(axes.GetAxes()).DoesNotContain(axis);
        }
    }

    /// <summary>Checks an axis for another edge is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddAxis_ForAnotherEdge_Throws()
    {
        using var plot = new Plot();

        await Assert.That(() => plot.Axes.AddLeftAxis(new RightAxis())).Throws<InvalidOperationException>();
        await Assert.That(() => plot.Axes.AddRightAxis(new LeftAxis())).Throws<InvalidOperationException>();
        await Assert.That(() => plot.Axes.AddBottomAxis(new TopAxis())).Throws<InvalidOperationException>();
        await Assert.That(() => plot.Axes.AddTopAxis(new BottomAxis())).Throws<InvalidOperationException>();
    }

    /// <summary>Checks asking for an axis on an empty edge says what is missing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remove_LeavesTheEdgeEmpty()
    {
        using var plot = new Plot();
        foreach (var edge in Enum.GetValues<Edge>())
        {
            plot.Axes.Remove(edge);
        }

        await Assert.That(plot.Axes.GetAxes()).IsEmpty();
        await Assert.That(() => plot.Axes.Left).Throws<InvalidOperationException>();
        await Assert.That(() => plot.Axes.Right).Throws<InvalidOperationException>();
        await Assert.That(() => plot.Axes.Bottom).Throws<InvalidOperationException>();
        await Assert.That(() => plot.Axes.Top).Throws<InvalidOperationException>();
    }

    /// <summary>Checks panels can be added and removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddPanel_JoinsThePanels()
    {
        using var plot = new Plot();
        var panel = new LeftAxis();
        plot.Axes.AddPanel(panel);

        await Assert.That(plot.Axes.GetPanels()).Contains(panel);
        plot.Axes.Remove((IPanel)panel);
        await Assert.That(plot.Axes.GetPanels()).DoesNotContain(panel);
    }

    /// <summary>Checks a new bottom axis takes over the data and the grid, and shows the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplacingTheBottomAxis_MovesTheData()
    {
        using var plot = new Plot();
        var data = plot.Add.Line(1, 1, new DateTime(2_026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToOADate(), 1);
        plot.Axes.ReplaceNullAxesWithDefaults();
        IXAxis[] replacements = [plot.Axes.DateTimeTicksBottom(), plot.Axes.NumericTicksBottom()];

        await Assert.That(plot.Axes.GetAxes(Edge.Bottom)).HasSingleItem();
        await Assert.That(plot.Axes.Bottom).IsSameReferenceAs(replacements[1]);
        await Assert.That(data.Axes.XAxis).IsSameReferenceAs(replacements[1]);
        await Assert.That(plot.Axes.DefaultGrid.XAxis).IsSameReferenceAs(replacements[1]);
        await Assert.That(replacements[1].Range.Contains(data.GetAxisLimits().Right)).IsTrue();
    }

    /// <summary>Checks multiplier notation is set up once for each axis, and draws from the first render.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetupMultiplierNotation_IsDoneOnce()
    {
        using var plot = new Plot();
        const double Large = 5_000;
        plot.Axes.SetLimits(0, Large, 0, Large);
        var bottom = plot.Axes.SetupMultiplierNotation(plot.Axes.Bottom);
        var left = plot.Axes.SetupMultiplierNotation(plot.Axes.Left);
        plot.RenderInMemory();
        plot.RenderInMemory();

        await Assert.That(plot.Axes.SetupMultiplierNotation(plot.Axes.Bottom)).IsSameReferenceAs(bottom);
        await Assert.That(plot.Axes.SetupMultiplierNotation(plot.Axes.Left)).IsSameReferenceAs(left);
        await Assert.That(() => plot.Axes.SetupMultiplierNotation(plot.Axes.Right)).Throws<NotSupportedException>();
        await Assert.That(Array.Exists(plot.Axes.Bottom.TickGenerator.Ticks, static tick => tick is { IsMajor: true, Label: "5.00" })).IsTrue();
    }

    /// <summary>Checks styles reach every axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Styles_ReachEveryAxis()
    {
        const float Width = 3;
        using var plot = new Plot();
        plot.Axes.Color(Colors.Red);
        plot.Axes.FrameColor(Colors.Green);
        plot.Axes.FrameWidth(Width);
        plot.Axes.Frame(false);
        plot.Axes.AntiAlias(true);
        plot.Axes.Hairline(true);
        plot.Axes.Color(plot.Axes.Left, Colors.Blue);

        foreach (var candidate in plot.Axes.GetAxes())
        {
            var axis = (AxisBase)candidate;
            var isLeft = candidate == plot.Axes.Left;
            await Assert.That(axis.TickLabelStyle.ForeColor).IsEqualTo(isLeft ? Colors.Blue : Colors.Red);
            await Assert.That(axis.FrameLineStyle.Color).IsEqualTo(isLeft ? Colors.Blue : Colors.Green);
            await Assert.That(axis.FrameLineStyle.Width).IsEqualTo(Width);
            await Assert.That(axis.FrameLineStyle.IsVisible).IsFalse();
            await Assert.That(axis.FrameLineStyle.AntiAlias && axis.MajorTickStyle.AntiAlias && axis.MinorTickStyle.AntiAlias).IsTrue();
            await Assert.That(axis.FrameLineStyle.Hairline && axis.MajorTickStyle.Hairline && axis.MinorTickStyle.Hairline).IsTrue();
        }
    }

    /// <summary>Checks a frameless plot hides its axes and title, and can show them again.</summary>
    /// <param name="hides">Whether to hide them.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Frameless_HidesTheAxes(bool hides)
    {
        using var plot = new Plot();
        plot.Axes.Frameless(hides);

        foreach (var axis in plot.Axes.GetAxes())
        {
            await Assert.That(axis.IsVisible).IsEqualTo(!hides);
        }

        await Assert.That(plot.Axes.Title.IsVisible).IsEqualTo(!hides);
    }

    /// <summary>Checks square units add one rule, chosen for the plot, and take only that kind away.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SquareUnits_CanBeTurnedOff()
    {
        using var plot = new Plot();
        plot.Axes.SquareUnits(true);
        await Assert.That(plot.Axes.Rules[0]).IsTypeOf<SquareZoomOut>();

        var control = new MockPlotControl();
        control.Plot.Axes.SquareUnits();
        await Assert.That(control.Plot.Axes.Rules[0]).IsTypeOf<SquarePreserveX>();

        var other = new LockedLeft(plot.Axes.Bottom, 0);
        plot.Axes.Rules.Add(other);
        plot.Axes.Rules.Add(new SquarePreserveY(plot.Axes.Bottom, plot.Axes.Left));
        plot.Axes.SquareUnits(false);
        await Assert.That(plot.Axes.Rules).IsEquivalentTo([(IAxisRule)other]);
    }

    /// <summary>Checks zooming by nothing or less is refused.</summary>
    /// <param name="zoom">The zoom.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(-1)]
    public async Task Zoom_ByNothing_Throws(double zoom)
    {
        using var plot = new Plot();

        await Assert.That(() => plot.Axes.Zoom(zoom)).Throws<ArgumentException>();
        await Assert.That(() => plot.Axes.Zoom(1, zoom)).Throws<ArgumentException>();
        await Assert.That(() => plot.Axes.ZoomIn(zoom)).Throws<ArgumentException>();
        await Assert.That(() => plot.Axes.ZoomIn(1, zoom)).Throws<ArgumentException>();
        await Assert.That(() => plot.Axes.ZoomOut(zoom)).Throws<ArgumentException>();
        await Assert.That(() => plot.Axes.ZoomOut(1, zoom)).Throws<ArgumentException>();
        await Assert.That(() => plot.Axes.ZoomOutX(zoom)).Throws<ArgumentException>();
        await Assert.That(() => plot.Axes.ZoomOutY(zoom)).Throws<ArgumentException>();
    }

    /// <summary>Checks moving by pixels does nothing before the plot has a size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovingByPixels_BeforeADrawing_DoesNothing()
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(0, 1, 0, 1);
        var before = plot.Axes.GetLimits();
        var end = new Pixel(1, 1);
        plot.Axes.Pan(default, end);
        plot.Axes.Pan(new PixelOffset(1, 1));
        plot.Axes.Zoom(default, end);
        plot.Axes.Zoom(end, 1 / Math.PI, Math.PI);

        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(before);
    }

    /// <summary>Checks turning an axis of a new plot first gives it limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TurningAnAxis_WithoutLimits_ScalesFirst()
    {
        Action<AxisManager>[] turns = [static axes => axes.InvertX(), static axes => axes.InvertY(), static axes => axes.RectifyX(), static axes => axes.RectifyY()];
        foreach (var turn in turns)
        {
            using var plot = new Plot();
            _ = plot.Add.Line(0, 0, 1, 1);
            turn(plot.Axes);

            await Assert.That(plot.Axes.LimitsHaveBeenSet).IsTrue();
        }
    }

    /// <summary>Checks scaling to some of the data ignores the rest, and data from another plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScale_ToSomeData_IgnoresTheRest()
    {
        const double Far = 50;
        using var plot = new Plot();
        using var other = new Plot();
        var near = plot.Add.Line(0, 0, 1, 1);
        _ = plot.Add.Line(0, 0, Far, Far);
        IPlottable[] chosen = [near, other.Add.Line(-Far, -Far, Far, Far)];
        plot.Axes.SetLimits(-Far, Far, -Far, Far);
        var before = plot.Axes.GetLimits();
        plot.Axes.AutoScale([]);
        plot.Axes.AutoScaleX([]);
        plot.Axes.AutoScaleY([]);
        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(before);

        plot.Axes.AutoScaleX(chosen);
        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(new(0, 1, -Far, Far));
        plot.Axes.AutoScaleY(chosen);
        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(new(0, 1, 0, 1));
        plot.Axes.SetLimits(before);
        plot.Axes.AutoScale(chosen);
        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(new(0, 1, 0, 1));
    }

    /// <summary>Checks scaling one direction leaves the other alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScale_OneDirection_LeavesTheOther()
    {
        const double Far = 50;
        using var plot = new Plot();
        plot.Axes.AutoScaler = new FractionalAutoScaler(0, 0);
        _ = plot.Add.Line(0, 0, 1, 1);
        var wide = new AxisLimits(-Far, Far, -Far, Far);

        plot.Axes.SetLimits(wide);
        plot.Axes.AutoScaleX();
        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(new(0, 1, -Far, Far));
        plot.Axes.AutoScaleY();
        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(new(0, 1, 0, 1));
        plot.Axes.SetLimits(wide);
        plot.Axes.AutoScale(plot.Axes.Bottom, plot.Axes.Left, vertical: false);
        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(new(0, 1, -Far, Far));
        plot.Axes.SetLimits(wide);
        plot.Axes.AutoScale(plot.Axes.Bottom, plot.Axes.Left, horizontal: false);
        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(new(-Far, Far, 0, 1));
    }

    /// <summary>Checks expanding named axes changes those, and not the bottom and left ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleExpand_ChangesTheNamedAxes()
    {
        const double Far = 50;
        using var plot = new Plot();
        var data = plot.Add.Line(0, 0, Far, Far);
        data.Axes.XAxis = plot.Axes.Top;
        data.Axes.YAxis = plot.Axes.Right;
        plot.Axes.SetLimits(0, 1, 0, 1);
        plot.Axes.SetLimits(0, 1, 0, 1, plot.Axes.Top, plot.Axes.Right);
        plot.Axes.AutoScaleExpand(plot.Axes.Top, plot.Axes.Right);

        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(new(0, 1, 0, 1));
        await Assert.That(plot.Axes.Top.Range.Contains(Far) && plot.Axes.Right.Range.Contains(Far)).IsTrue();
    }

    /// <summary>Checks a single value too large to pad is still inside limits that run the right way.</summary>
    /// <param name="value">The value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1e20)]
    [Arguments(-1e20)]
    public async Task AutoScale_SingleLargeValue_IsInside(double value)
    {
        using var plot = new Plot();
        _ = plot.Add.Marker(value, value);
        plot.Axes.AutoScale();
        var limits = plot.Axes.GetLimits();

        await Assert.That(limits.Left).IsLessThan(value);
        await Assert.That(limits.Right).IsGreaterThan(value);
        await Assert.That(limits.Bottom).IsLessThan(value);
        await Assert.That(limits.Top).IsGreaterThan(value);
    }

    /// <summary>Checks margins for one direction work when the plot has no autoscaler with margins.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Margins_ReplaceAnotherAutoScaler()
    {
        using var plot = new Plot();
        plot.Axes.AutoScaler = null!;
        plot.Axes.MarginsX(0);
        await Assert.That(plot.Axes.AutoScaler).IsTypeOf<FractionalAutoScaler>();
        plot.Axes.AutoScaler = null!;
        plot.Axes.MarginsY(0);
        await Assert.That(plot.Axes.AutoScaler).IsTypeOf<FractionalAutoScaler>();
    }

    /// <summary>Checks a link redraws a control, and stops when its axis is unlinked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Link_RedrawsTheControl()
    {
        using var plot = new Plot();
        var control = new MockPlotControl();
        plot.Axes.Link(control);
        plot.Axes.SetLimits(0, 1, 0, 1);
        var before = control.RefreshCount;
        plot.RenderInMemory();
        await Assert.That(control.RefreshCount).IsGreaterThan(before);
        await Assert.That(control.Plot.Axes.GetLimits()).IsEqualTo(plot.Axes.GetLimits());

        plot.Axes.Unlink(plot.Axes.Bottom);
        plot.Axes.Unlink(control.Plot.Axes.Left);
        plot.Axes.Link(control);
        plot.Axes.Unlink(control);
        plot.Axes.SetLimits(-1, 1, -1, 1);
        plot.RenderInMemory();
        await Assert.That(control.Plot.Axes.GetLimits()).IsEqualTo(new(0, 1, 0, 1));
        await Assert.That(() => plot.Axes.Link(control.Plot.Axes.Left, plot.Axes.Left, plot)).Throws<InvalidOperationException>();
    }
}

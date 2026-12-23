// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Testing;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the mouse can hover over items and drag them.</summary>
public sealed class MouseInteractWithPlottablesTests
{
    /// <summary>The distance from the middle of the plot to an empty place, in pixels.</summary>
    private const float Away = 60;

    /// <summary>The event for pressing an item.</summary>
    private const string Pressed = "pressed";

    /// <summary>The event for moving over an item.</summary>
    private const string OverItem = "over item";

    /// <summary>The position of a second item.</summary>
    private const double Beside = 5;

    /// <summary>The value at the end of both axes.</summary>
    private const double Limit = 10;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-3;

    /// <summary>Checks dragging an item moves it, reports each step in order and leaves the axes alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drag_MovesTheItem()
    {
        var control = Open(out var events);
        var marker = control.Plot.Add.InteractiveMarker(new(0, 0));
        control.Refresh();
        var limits = control.Plot.Axes.GetLimits();
        var from = control.Plot.GetPixel(marker.Point);
        var to = new Pixel(from.X + Away, from.Y - Away);
        var expected = control.Plot.GetCoordinates(to);

        control.LeftClickDrag(from, to);

        await Assert.That(events).IsEquivalentTo([Pressed, "moved", "released"]);
        await Assert.That(marker.Point.Distance(expected)).IsLessThan(Tolerance);
        await Assert.That(control.Plot.Axes.GetLimits()).IsEqualTo(limits);
    }

    /// <summary>Checks other buttons and empty places do not drag the item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherPresses_LeaveTheItem()
    {
        var control = Open(out var events);
        var marker = control.Plot.Add.InteractiveMarker(new(0, 0));
        control.Refresh();
        var item = control.Plot.GetPixel(marker.Point);
        var empty = new Pixel(item.X + Away, item.Y);

        control.LeftClickDrag(empty, new(empty.X, empty.Y + Away));
        control.RightClickDrag(control.Plot.GetPixel(marker.Point), empty);
        control.LeftClickDrag(new(-Away, -Away), empty);

        await Assert.That(events).DoesNotContain(Pressed);
        await Assert.That(marker.Point).IsEqualTo(new(0, 0));
    }

    /// <summary>Checks moving over items reports each change once, not every move.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hover_IsReportedWhenItChanges()
    {
        var control = Open(out var events);
        var first = control.Plot.Add.InteractiveMarker(new(0, 0));
        var second = control.Plot.Add.InteractiveMarker(new(Beside, 0));
        control.Refresh();
        var middle = control.Plot.GetPixel(first.Point);

        control.MoveMouse(new(middle.X, middle.Y + Away));
        await Assert.That(events).IsEmpty();

        control.MoveMouse(middle);
        control.MoveMouse(new(middle.X + 1, middle.Y));
        control.MoveMouse(new(middle.X, middle.Y + 1));
        await Assert.That(events).HasSingleItem();

        control.MoveMouse(control.Plot.GetPixel(second.Point));
        control.MoveMouse(new(middle.X, middle.Y + Away));
        control.MoveMouse(new(-Away, -Away));
        await Assert.That(events).IsEquivalentTo([OverItem, OverItem, "over nothing"]);
    }

    /// <summary>Checks losing focus drops the item, and the next drag works straight away.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LostFocus_EndsTheDrag()
    {
        var control = Open(out _);
        var marker = control.Plot.Add.InteractiveMarker(new(0, 0));
        control.Refresh();
        var item = control.Plot.GetPixel(marker.Point);
        var empty = new Pixel(item.X + Away, item.Y);
        var limits = control.Plot.Axes.GetLimits();

        control.LeftMouseDown(item);
        control.UserInputProcessor.ProcessLostFocus();
        control.LeftClickDrag(empty, new(empty.X, empty.Y + Away));

        await Assert.That(marker.Point).IsEqualTo(new(0, 0));
        await Assert.That(control.Plot.Axes.GetLimits()).IsNotEqualTo(limits);
    }

    /// <summary>Checks turning off a kind of drag during one leaves the others working.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemovedResponse_DoesNotBlockTheOthers()
    {
        var control = Open(out _);
        control.Refresh();
        var from = control.Center;
        var to = new Pixel(from.X + Away, from.Y);
        control.LeftMouseDown(from);
        control.MoveMouse(to);
        control.UserInputProcessor.LeftClickDragPan(false);
        control.LeftMouseUp(to);
        var limits = control.Plot.Axes.GetLimits();

        control.RightClickDrag(from, to);

        await Assert.That(control.Plot.Axes.GetLimits()).IsNotEqualTo(limits);
    }

    /// <summary>Opens a control and records its events.</summary>
    /// <param name="events">The events so far.</param>
    /// <returns>The control.</returns>
    private static MockPlotControl Open(out List<string> events)
    {
        var control = new MockPlotControl();
        var seen = new List<string>();
        control.Plot.Axes.SetLimits(-Limit, Limit, -Limit, Limit);
        control.Plot.HandlePressed += (_, _) => seen.Add(Pressed);
        control.Plot.HandleMoved += (_, _) => seen.Add("moved");
        control.Plot.HandleReleased += (_, _) => seen.Add("released");
        control.Plot.HandleHoverChanged += (_, handle) => seen.Add(handle is null ? "over nothing" : OverItem);
        events = seen;
        return control;
    }
}

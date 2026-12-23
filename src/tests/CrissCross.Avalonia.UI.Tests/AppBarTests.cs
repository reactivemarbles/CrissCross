// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Input;
#if REACTIVELIST_REACTIVE
using AppBar = CrissCross.Reactive.Avalonia.UI.Controls.AppBar;
#else
using AppBar = CrissCross.Avalonia.UI.Controls.AppBar;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks when an application bar opens and closes.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class AppBarTests
{
    /// <summary>The height of the bar.</summary>
    private const double Height = 40;

    /// <summary>Checks a click outside closes the bar, unless it is sticky or the click opens a menu.</summary>
    /// <param name="isSticky">Whether the bar is sticky.</param>
    /// <param name="button">The mouse button.</param>
    /// <param name="isOpen">Whether the bar is open after the click.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, MouseButton.Left, false)]
    [Arguments(false, MouseButton.Right, true)]
    [Arguments(true, MouseButton.Left, true)]
    public async Task ClickOutside_ClosesTheBar(bool isSticky, MouseButton button, bool isOpen)
    {
        var bar = new AppBar { AppBarHeight = Height };
        var outside = new Button { Content = "Outside" };
        using var host = new ControlHost(new StackPanel { Children = { outside, bar } });
        bar.ShowAppBar(isSticky);
        host.Window.UpdateLayout();
        await Assert.That(bar.Bounds.Height).IsEqualTo(Height);
        await Assert.That(bar.AppBarIsSticky).IsEqualTo(isSticky);

        host.Click(outside, button);
        await Assert.That(bar.IsOpen).IsEqualTo(isOpen);
    }

    /// <summary>Checks a click on the bar or on one of its controls leaves it open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClickInside_LeavesTheBarOpen()
    {
        var clicks = 0;
        var left = new Button { Content = "Left" };
        var right = new Button { Content = "Right" };
        left.Click += (_, _) => clicks++;
        right.Click += (_, _) => clicks++;
        var bar = new AppBar();
        bar.AppBarLeft.Add(left);
        bar.AppBarRight.Add(right);
        using var host = new ControlHost(bar);
        bar.ShowAppBar();
        host.Click(left);
        host.Click(right);
        host.Click(bar);
        await Assert.That(clicks).IsEqualTo(bar.AppBarLeft.Count + bar.AppBarRight.Count);
        await Assert.That(bar.IsOpen).IsTrue();
    }

    /// <summary>Checks a bar that left its window no longer reacts to clicks there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemovedBar_IgnoresClicks()
    {
        var bar = new AppBar { IsOpen = true };
        var outside = new Button { Content = "Outside" };
        var panel = new StackPanel { Children = { outside, bar } };
        using var host = new ControlHost(panel);
        _ = panel.Children.Remove(bar);
        host.Click(outside);
        await Assert.That(bar.IsOpen).IsTrue();
    }

    /// <summary>Checks a disabled bar closes when code tries to show it, and a sticky bar can be closed by code.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Code_ShowsAndHidesTheBar()
    {
        var bar = new AppBar();
        bar.ShowAppBar(isSticky: true);
        await Assert.That(bar.IsOpen).IsTrue();
        bar.HideAppBar();
        await Assert.That(bar.IsOpen).IsFalse();

        bar.IsOpen = true;
        bar.AppBarEnabled = false;
        bar.ShowAppBar();
        await Assert.That(bar.IsOpen).IsFalse();
    }
}

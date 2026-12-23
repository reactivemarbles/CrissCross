// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="TitleBar"/> follows its window.</summary>
public sealed class TitleBarTests
{
    /// <summary>The accepted rounding error of an outline.</summary>
    private const double Tolerance = 0.5;

    /// <summary>The longest wait for the title bar to load.</summary>
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(10);

    /// <summary>A title bar that is still in the tree while its window closes does not use the closed window.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Window_ClosesWithItsTitleBar()
    {
        var isLoadedAgain = false;
        await WinUiThread.Run(async () =>
        {
            var window = new Microsoft.UI.Xaml.Window();
            var titleBar = new TitleBar { Title = "Closing" };
            var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            titleBar.Loaded += (_, _) => _ = loaded.TrySetResult();
            window.Content = titleBar;
            window.Activate();
            await loaded.Task.WaitAsync(LoadTimeout);
            titleBar.UpdateLayout();
            titleBar.Header = new Microsoft.UI.Xaml.Controls.TextBlock { Text = "Changed" };
            window.Close();

            // Another window needs layout passes, and these also reach the old title bar.
            await TestWindow.Show(new Microsoft.UI.Xaml.Controls.Grid(), () => isLoadedAgain = true);
        });

        await Assert.That(isLoadedAgain).IsTrue();
    }

    /// <summary>A title bar that moves to another place in its window still controls the window.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MaximizeButton_AfterAMove_ChangesTheWindow()
    {
        var isMaximized = false;
        await WinUiThread.Run(async () =>
        {
            var titleBar = new TitleBar { Title = "Moving" };
            var panel = new Microsoft.UI.Xaml.Controls.Grid { Children = { titleBar } };
            await TestWindow.Show(panel, async () =>
            {
                // WinUI can raise the two events in either order.
                var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var unloaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                titleBar.Loaded += (_, _) => _ = loaded.TrySetResult();
                titleBar.Unloaded += (_, _) => _ = unloaded.TrySetResult();
                _ = panel.Children.Remove(titleBar);
                panel.Children.Add(titleBar);
                panel.UpdateLayout();
                await Task.WhenAll(loaded.Task, unloaded.Task).WaitAsync(LoadTimeout);
                TestWindow.Find<TitleBarButton>(titleBar, "PART_MaximizeButton")!.InvokeClick();
                isMaximized = await TestWindow.WaitUntil(() => titleBar.IsMaximized);
            });
        });

        await Assert.That(isMaximized).IsTrue();
    }

    /// <summary>The outlines of the button icons stay inside their canvas.</summary>
    /// <param name="iconName">The name of the icon in the template.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("HelpIcon")]
    [Arguments("MinimizeIcon")]
    [Arguments("RestoreIcon")]
    [Arguments("MaximizeIcon")]
    [Arguments("CloseIcon")]
    public async Task Icon_FitsItsCanvas(string iconName)
    {
        var isInside = false;
        await WinUiThread.Run(async () =>
        {
            var titleBar = new TitleBar { Title = "Icons" };
            await TestWindow.Show(titleBar, () =>
            {
                var button = TestWindow.Find<TitleBarButton>(titleBar, "PART_MaximizeButton")!;
                var viewbox = TestWindow.Find<Microsoft.UI.Xaml.Controls.Viewbox>(button, iconName)!;
                var canvas = (Microsoft.UI.Xaml.Controls.Canvas)viewbox.Child;
                var bounds = ((Microsoft.UI.Xaml.Shapes.Path)canvas.Children[0]).Data.Bounds;
                isInside = bounds.Left >= -Tolerance
                    && bounds.Top >= -Tolerance
                    && bounds.Right <= canvas.Width + Tolerance
                    && bounds.Bottom <= canvas.Height + Tolerance;
            });
        });

        await Assert.That(isInside).IsTrue();
    }
}

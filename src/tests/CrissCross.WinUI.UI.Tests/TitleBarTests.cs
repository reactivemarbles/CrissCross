// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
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

    /// <summary>The maximize button template part.</summary>
    private const string MaximizeButtonPart = "PART_MaximizeButton";

    /// <summary>The longest wait for the title bar to load.</summary>
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(10);

    /// <summary>Commands remain safe before the title bar has a window.</summary>
    /// <param name="buttonType">The requested action.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(TitleBarButtonType.Unknown)]
    [Arguments(TitleBarButtonType.Help)]
    [Arguments(TitleBarButtonType.Minimize)]
    [Arguments(TitleBarButtonType.Maximize)]
    [Arguments(TitleBarButtonType.Restore)]
    [Arguments(TitleBarButtonType.Close)]
    public async Task TemplateButtonCommand_WithoutWindow_RaisesOnlyItsEvent(TitleBarButtonType buttonType)
    {
        var finalStateMatches = false;
        await WinUiThread.Run(async () =>
        {
            var titleBar = new TitleBar();
            var close = 0;
            var maximize = 0;
            var minimize = 0;
            var help = 0;
            titleBar.CloseClicked += (_, _) => close++;
            titleBar.MaximizeClicked += (_, _) => maximize++;
            titleBar.MinimizeClicked += (_, _) => minimize++;
            titleBar.HelpClicked += (_, _) => help++;
            ((ICommand)titleBar.TemplateButtonCommand).Execute(buttonType);

            await Assert.That(close).IsEqualTo(buttonType == TitleBarButtonType.Close ? 1 : 0);
            await Assert.That(maximize).IsEqualTo(buttonType is TitleBarButtonType.Maximize or TitleBarButtonType.Restore ? 1 : 0);
            await Assert.That(minimize).IsEqualTo(buttonType == TitleBarButtonType.Minimize ? 1 : 0);
            finalStateMatches = help == (buttonType == TitleBarButtonType.Help ? 1 : 0);
        });

        await Assert.That(finalStateMatches).IsTrue();
    }

    /// <summary>Visibility properties update the corresponding template button immediately.</summary>
    /// <param name="partName">The button template part.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("PART_HelpButton")]
    [Arguments("PART_MinimizeButton")]
    [Arguments(MaximizeButtonPart)]
    [Arguments("PART_CloseButton")]
    public async Task ButtonVisibility_FollowsItsProperty(string partName)
    {
        var finalStateMatches = false;
        await WinUiThread.Run(async () =>
        {
            var titleBar = new TitleBar { ShowHelp = true };
            await TestWindow.Show(titleBar, async () =>
            {
                var button = TestWindow.Find<TitleBarButton>(titleBar, partName)!;
                await Assert.That(button.Visibility).IsEqualTo(Visibility.Visible);
                titleBar.ShowHelp = false;
                titleBar.ShowMinimize = false;
                titleBar.ShowMaximize = false;
                titleBar.ShowClose = false;
                await Assert.That(button.Visibility).IsEqualTo(Visibility.Collapsed);
                titleBar.ShowHelp = true;
                titleBar.ShowMinimize = true;
                titleBar.ShowMaximize = true;
                titleBar.ShowClose = true;
                finalStateMatches = button.Visibility == Visibility.Visible;
            });
        });

        await Assert.That(finalStateMatches).IsTrue();
    }

    /// <summary>Maximizing can be disabled while the click event still reaches the application.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MaximizeButton_WhenDisabled_RaisesEventWithoutRunningOverride()
    {
        var finalStateMatches = false;
        await WinUiThread.Run(async () =>
        {
            var clicks = 0;
            var overrides = 0;
            var titleBar = new TitleBar { CanMaximize = false, MaximizeActionOverride = (_, _) => overrides++ };
            titleBar.MaximizeClicked += (_, _) => clicks++;
            await TestWindow.Show(titleBar, async () =>
            {
                TestWindow.Find<TitleBarButton>(titleBar, MaximizeButtonPart)!.InvokeClick();
                await Assert.That(await TestWindow.WaitUntil(() => clicks == 1)).IsTrue();
                await Assert.That(overrides).IsEqualTo(0);
                finalStateMatches = !titleBar.IsMaximized;
            });
        });

        await Assert.That(finalStateMatches).IsTrue();
    }

    /// <summary>The maximize command restores a window that it previously maximized.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MaximizeButton_Twice_RestoresTheWindow()
    {
        var finalStateMatches = false;
        await WinUiThread.Run(async () =>
        {
            var titleBar = new TitleBar { Title = "Restoring" };
            await TestWindow.Show(titleBar, async () =>
            {
                var button = TestWindow.Find<TitleBarButton>(titleBar, MaximizeButtonPart)!;
                button.InvokeClick();
                await Assert.That(await TestWindow.WaitUntil(() => titleBar.IsMaximized)).IsTrue();
                await Assert.That(button.ButtonType).IsEqualTo(TitleBarButtonType.Restore);
                button.InvokeClick();
                await Assert.That(await TestWindow.WaitUntil(() => !titleBar.IsMaximized)).IsTrue();
                finalStateMatches = button.ButtonType == TitleBarButtonType.Maximize;
            });
        });

        await Assert.That(finalStateMatches).IsTrue();
    }

    /// <summary>The title area appears when an icon or custom title content is supplied.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TitleArea_FollowsIconAndCustomContent()
    {
        var finalStateMatches = false;
        await WinUiThread.Run(async () =>
        {
            var titleBar = new TitleBar();
            await TestWindow.Show(titleBar, async () =>
            {
                var icon = TestWindow.Find<Microsoft.UI.Xaml.Controls.ContentPresenter>(titleBar, "PART_Icon")!;
                var panel = TestWindow.Find<FrameworkElement>(titleBar, "TitleStackPanel")!;
                await Assert.That(panel.Visibility).IsEqualTo(Visibility.Collapsed);
                titleBar.Icon = new Microsoft.UI.Xaml.Controls.FontIcon { Glyph = "A" };
                await Assert.That(icon.Visibility).IsEqualTo(Visibility.Visible);
                await Assert.That(panel.Visibility).IsEqualTo(Visibility.Visible);
                titleBar.Icon = null;
                await Assert.That(icon.Visibility).IsEqualTo(Visibility.Collapsed);
                titleBar.TitleContent = new Microsoft.UI.Xaml.Controls.TextBlock { Text = "Custom title" };
                await Assert.That(panel.Visibility).IsEqualTo(Visibility.Visible);
                titleBar.TitleContent = null!;
                finalStateMatches = panel.Visibility == Visibility.Collapsed;
            });
        });

        await Assert.That(finalStateMatches).IsTrue();
    }

    /// <summary>Window action overrides receive the registered window and replace its native action.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WindowActionOverrides_ReceiveTheRegisteredWindow()
    {
        var finalStateMatches = false;
        await WinUiThread.Run(async () =>
        {
            var titleBar = new TitleBar { Title = "Overrides" };
            var window = new Microsoft.UI.Xaml.Window { Content = titleBar };
            UiApplication.Current.RegisterWindow(window);
            var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            titleBar.Loaded += (_, _) => _ = loaded.TrySetResult();
            TitleBar? maximizeSender = null;
            TitleBar? minimizeSender = null;
            Microsoft.UI.Xaml.Window? maximizeWindow = null;
            Microsoft.UI.Xaml.Window? minimizeWindow = null;
            titleBar.MaximizeActionOverride = (sender, target) =>
            {
                maximizeSender = sender;
                maximizeWindow = target;
            };
            titleBar.MinimizeActionOverride = (sender, target) =>
            {
                minimizeSender = sender;
                minimizeWindow = target;
            };
            try
            {
                window.Activate();
                await loaded.Task.WaitAsync(LoadTimeout);
                titleBar.UpdateLayout();
                ((ICommand)titleBar.TemplateButtonCommand).Execute(TitleBarButtonType.Maximize);
                ((ICommand)titleBar.TemplateButtonCommand).Execute(TitleBarButtonType.Minimize);
                await Assert.That(maximizeSender).IsSameReferenceAs(titleBar);
                await Assert.That(minimizeSender).IsSameReferenceAs(titleBar);
                await Assert.That(maximizeWindow).IsSameReferenceAs(window);
                await Assert.That(minimizeWindow).IsSameReferenceAs(window);
                finalStateMatches = !titleBar.IsMaximized;
            }
            finally
            {
                window.Content = null;
                window.Close();
            }
        });

        await Assert.That(finalStateMatches).IsTrue();
    }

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
                TestWindow.Find<TitleBarButton>(titleBar, MaximizeButtonPart)!.InvokeClick();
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
                var button = TestWindow.Find<TitleBarButton>(titleBar, MaximizeButtonPart)!;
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

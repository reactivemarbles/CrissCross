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

/// <summary>Checks the rules of <see cref="AppBar"/>.</summary>
public sealed class AppBarTests
{
    /// <summary>Loaded bars expose item collections and respond to show, hide and disable requests.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task LoadedBar_RespondsToHostCommandsAndBindsItsItems()
    {
        const string HiddenState = "Hidden";
        var completed = false;
        await WinUiThread.Run(async () =>
        {
            var bar = new AppBar();
            var controller = new Controller();
            var leftItem = new Microsoft.UI.Xaml.Controls.Button { Content = "Left" };
            var rightItem = new Microsoft.UI.Xaml.Controls.Button { Content = "Right" };
            bar.AppBarLeft.Add(leftItem);
            bar.AppBarRight.Add(rightItem);
            await TestWindow.Show(bar, async () =>
            {
                var left = TestWindow.Find<Microsoft.UI.Xaml.Controls.ItemsControl>(bar, "AppBarLeftControl");
                var right = TestWindow.Find<Microsoft.UI.Xaml.Controls.ItemsControl>(bar, "AppBarRightControl");
                var root = TestWindow.Find<Microsoft.UI.Xaml.Controls.Grid>(bar, "AppBarVisualRoot");
                var bottom = TestWindow.Find<Microsoft.UI.Xaml.Controls.Grid>(bar, "BottomAppBar");
                await Assert.That(left).IsNotNull();
                await Assert.That(right).IsNotNull();
                await Assert.That(root).IsNotNull();
                await Assert.That(bottom).IsNotNull();
                await Assert.That(left!.Items.Contains(leftItem)).IsTrue();
                await Assert.That(right!.Items.Contains(rightItem)).IsTrue();
                await Assert.That(controller.AppBarLeft()).IsSameReferenceAs(bar.AppBarLeft);
                await Assert.That(controller.AppBarRight()).IsSameReferenceAs(bar.AppBarRight);
                var states = Microsoft.UI.Xaml.VisualStateManager.GetVisualStateGroups(root!)[0];
                controller.ShowAppBar(true);
                await Assert.That(states.CurrentState.Name).IsEqualTo("Shown");
                await Assert.That(await TestWindow.WaitUntil(() => bottom!.Visibility == Microsoft.UI.Xaml.Visibility.Visible)).IsTrue();
                await Assert.That(bar.AppBarIsSticky).IsTrue();
                controller.ShowAppBar(false);
                await Assert.That(bar.AppBarIsSticky).IsFalse();
                controller.AppBarIsSticky(true);
                await Assert.That(bar.AppBarIsSticky).IsTrue();
                controller.HideAppBar();
                await Assert.That(states.CurrentState.Name).IsEqualTo(HiddenState);
                await Assert.That(await TestWindow.WaitUntil(() => bottom!.Visibility == Microsoft.UI.Xaml.Visibility.Collapsed)).IsTrue();
                controller.HideAppBar();
                controller.ShowAppBar();
                bar.AppBarEnabled = false;
                await Assert.That(states.CurrentState.Name).IsEqualTo(HiddenState);
                controller.ShowAppBar(true);
                await Assert.That(states.CurrentState.Name).IsEqualTo(HiddenState);
                bar.AppBarEnabled = true;
                controller.ShowAppBar(false);
                completed = states.CurrentState.Name == "Shown";
            });
        });

        await Assert.That(completed).IsTrue();
    }

    /// <summary>Only a right click opens a closed bar.</summary>
    /// <param name="isVisible">Whether the bar is open.</param>
    /// <param name="isRightButton">Whether the right button is pressed.</param>
    /// <param name="expected">Whether the bar opens.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, true, true)]
    [Arguments(false, false, false)]
    [Arguments(true, true, false)]
    [Arguments(true, false, false)]
    public async Task Opens_NeedsARightClick(bool isVisible, bool isRightButton, bool expected) =>
        await Assert.That(AppBar.Opens(isVisible, isRightButton)).IsEqualTo(expected);

    /// <summary>Any other click closes an open bar that is not sticky.</summary>
    /// <param name="isVisible">Whether the bar is open.</param>
    /// <param name="isRightButton">Whether the right button is pressed.</param>
    /// <param name="isSticky">Whether the bar stays open.</param>
    /// <param name="expected">Whether the bar closes.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, false, false, true)]
    [Arguments(true, false, true, false)]
    [Arguments(true, true, false, false)]
    [Arguments(false, false, false, false)]
    public async Task Closes_KeepsAStickyBar(bool isVisible, bool isRightButton, bool isSticky, bool expected) =>
        await Assert.That(AppBar.Closes(isVisible, isRightButton, isSticky)).IsEqualTo(expected);

    /// <summary>Requests bar actions through the public host contract.</summary>
    private sealed class Controller : IControlAppBar
    {
        /// <inheritdoc />
        public bool AppBarIsSticky => false;
    }
}

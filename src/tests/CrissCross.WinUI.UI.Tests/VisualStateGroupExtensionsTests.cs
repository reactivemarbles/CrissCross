// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks visual state lookup and storyboard tracking.</summary>
public sealed class VisualStateGroupExtensionsTests
{
    /// <summary>Lookup finds the exact named state in a loaded control and rejects missing or differently cased names.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetState_UsesExactStateName()
    {
        const string ClosedState = "Hidden";
        const string OpenState = "Shown";
        var foundWrongCase = true;
        await WinUiThread.Run(async () =>
        {
            var bar = new AppBar();
            await TestWindow.Show(bar, async () =>
            {
                var root = TestWindow.Find<NativeGrid>(bar, "AppBarVisualRoot")!;
                var group = VisualStateManager.GetVisualStateGroups(root)[0];
                var hidden = group.GetState(ClosedState);
                var shown = group.GetState(OpenState);

                await Assert.That(hidden).IsNotNull();
                await Assert.That(shown).IsNotNull();
                await Assert.That(hidden!.Name).IsEqualTo(ClosedState);
                await Assert.That(shown!.Name).IsEqualTo(OpenState);
                foundWrongCase = group.GetState(ClosedState.ToLowerInvariant()) is not null;
                await Assert.That(group.GetState("Missing")).IsNull();
                await Assert.That(new VisualStateGroup().GetState(ClosedState)).IsNull();
            });
        });

        await Assert.That(foundWrongCase).IsFalse();
    }

    /// <summary>Each group keeps its own live storyboard collection as animations are replaced and cleared.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task StartNewThenStopOld_TracksReusedAndReplacementStoryboards()
    {
        const int TwoStoryboards = 2;
        var otherCount = -1;
        await WinUiThread.Run(async () =>
        {
            var group = new VisualStateGroup();
            var otherGroup = new VisualStateGroup();
            var first = new Storyboard();
            var second = new Storyboard();
            var active = group.GetCurrentStoryboards();
            await Assert.That(active.Count).IsEqualTo(0);
            await Assert.That(group.GetCurrentStoryboards()).IsSameReferenceAs(active);
            await Assert.That(otherGroup.GetCurrentStoryboards()).IsNotSameReferenceAs(active);

            group.StartNewThenStopOld(first, null);
            await Assert.That(active.Count).IsEqualTo(1);
            await Assert.That(active[0]).IsSameReferenceAs(first);
            group.StartNewThenStopOld(first, second);
            await Assert.That(active.Count).IsEqualTo(TwoStoryboards);
            await Assert.That(active[0]).IsSameReferenceAs(first);
            await Assert.That(active[1]).IsSameReferenceAs(second);
            group.StartNewThenStopOld(second);
            await Assert.That(active.Count).IsEqualTo(1);
            await Assert.That(active[0]).IsSameReferenceAs(second);
            group.StartNewThenStopOld();
            await Assert.That(active.Count).IsEqualTo(0);
            otherCount = otherGroup.GetCurrentStoryboards().Count;
        });

        await Assert.That(otherCount).IsEqualTo(0);
    }
}

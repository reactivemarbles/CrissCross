// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks listener attachment and visual state changes.</summary>
public sealed class VisualStateGroupListenerTests
{
    /// <summary>The AppBar's open state.</summary>
    private const string OpenState = "Shown";

    /// <summary>The AppBar's closed state.</summary>
    private const string ClosedState = "Hidden";

    /// <summary>A listener follows the current state and stops following a group when replaced or detached.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Listener_TracksTransitionsAndDetachesFromPreviousGroup()
    {
        var detachedState = ClosedState;
        await WinUiThread.Run(async () =>
        {
            var bar = new AppBar();
            await TestWindow.Show(bar, async () =>
            {
                var root = TestWindow.Find<NativeGrid>(bar, "AppBarVisualRoot")!;
                var group = VisualStateManager.GetVisualStateGroups(root)[0];
                var listener = new VisualStateGroupListener();
                var replacement = new VisualStateGroupListener();
                var emptyGroup = new VisualStateGroup();

                await Assert.That(listener.Visibility).IsEqualTo(Visibility.Collapsed);
                await Assert.That(listener.Group).IsNull();
                await Assert.That(listener.CurrentStateName).IsNull();
                await Assert.That(VisualStateGroupListener.GetListener(group)).IsNull();
                await Assert.That(VisualStateManager.GoToState(bar, ClosedState, false)).IsTrue();
                VisualStateGroupListener.SetListener(group, listener);
                await Assert.That(VisualStateGroupListener.GetListener(group)).IsSameReferenceAs(listener);
                await Assert.That(listener.Group).IsSameReferenceAs(group);
                await Assert.That(listener.CurrentStateName).IsEqualTo(ClosedState);

                await Assert.That(VisualStateManager.GoToState(bar, OpenState, false)).IsTrue();
                await Assert.That(await TestWindow.WaitUntil(() => listener.CurrentStateName == OpenState)).IsTrue();
                listener.Group = emptyGroup;
                await Assert.That(listener.CurrentStateName).IsNull();
                await Assert.That(VisualStateManager.GoToState(bar, ClosedState, false)).IsTrue();
                await Assert.That(await TestWindow.WaitUntil(() => group.CurrentState?.Name == ClosedState)).IsTrue();
                await Assert.That(listener.CurrentStateName).IsNull();

                listener.Group = group;
                await Assert.That(listener.CurrentStateName).IsEqualTo(ClosedState);
                VisualStateGroupListener.SetListener(group, replacement);
                await Assert.That(listener.Group).IsNull();
                await Assert.That(listener.CurrentStateName).IsNull();
                await Assert.That(replacement.Group).IsSameReferenceAs(group);
                await Assert.That(replacement.CurrentStateName).IsEqualTo(ClosedState);
                await Assert.That(VisualStateManager.GoToState(bar, OpenState, false)).IsTrue();
                await Assert.That(await TestWindow.WaitUntil(() => replacement.CurrentStateName == OpenState)).IsTrue();
                await Assert.That(listener.CurrentStateName).IsNull();

                VisualStateGroupListener.SetListener(group, null);
                await Assert.That(VisualStateGroupListener.GetListener(group)).IsNull();
                await Assert.That(replacement.Group).IsNull();
                await Assert.That(replacement.CurrentStateName).IsNull();
                await Assert.That(VisualStateManager.GoToState(bar, ClosedState, false)).IsTrue();
                await Assert.That(await TestWindow.WaitUntil(() => group.CurrentState?.Name == ClosedState)).IsTrue();
                detachedState = replacement.CurrentStateName;
            });
        });

        await Assert.That(detachedState).IsNull();
    }

    /// <summary>Attached listener access requires a visual state group.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ListenerAccess_RejectsNullGroup()
    {
        await Assert.That(static () => VisualStateGroupListener.GetListener(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => VisualStateGroupListener.SetListener(null!, null)).Throws<ArgumentNullException>();
    }
}

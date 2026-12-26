// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using WinRT.Interop;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.TaskBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.TaskBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that the <see cref="TaskBarService"/> remembers the state of each window.</summary>
public sealed class TaskBarServiceTests
{
    /// <summary>The progress shown by the tests.</summary>
    private const int Current = 25;

    /// <summary>The progress that fills the taskbar button.</summary>
    private const int Total = 100;

    /// <summary>A state that was set for a window handle can be read back, also after the progress changes.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetState_ForAHandle_IsKeptWhenTheValueChanges()
    {
        var states = await WinUiThread.Run(static () =>
        {
            var window = new Window();
            var handle = WindowNative.GetWindowHandle(window);
            var service = new TaskBarService();
            var before = service.GetState(handle);
            _ = service.SetState(handle, TaskBarProgressState.Paused);
            _ = service.SetValue(handle, Current, Total);
            var after = (service.GetState(handle), service.GetState(window));
            window.Close();
            return (before, after);
        });

        await Assert.That(states.before).IsEqualTo(TaskBarProgressState.None);
        await Assert.That(states.after).IsEqualTo((TaskBarProgressState.Paused, TaskBarProgressState.Paused));
    }

    /// <summary>A value without a state uses the normal state, and a value with a state stores that state.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetValue_StoresTheStateItShows()
    {
        var states = await WinUiThread.Run(static () =>
        {
            var window = new Window();
            var service = new TaskBarService();
            _ = service.SetValue(window, Current, Total);
            var withoutState = service.GetState(window);
            _ = service.SetValue(window, TaskBarProgressState.Error, Current, Total);
            var withState = service.GetState(window);
            window.Close();
            return (withoutState, withState);
        });

        await Assert.That(states).IsEqualTo((TaskBarProgressState.Normal, TaskBarProgressState.Error));
    }

    /// <summary>A missing window or handle is refused and leaves no state behind.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetState_WithoutAWindow_IsRefused()
    {
        const Window? window = null;
        var service = new TaskBarService();

        await Assert.That(service.SetState(window, TaskBarProgressState.Error)).IsFalse();
        await Assert.That(service.SetValue(window, TaskBarProgressState.Error, Current, Total)).IsFalse();
        await Assert.That(service.SetValue(window, Current, Total)).IsFalse();
        await Assert.That(service.SetState(0, TaskBarProgressState.Error)).IsFalse();
        await Assert.That(service.SetValue(0, Current, Total)).IsFalse();
        await Assert.That(service.GetState(0)).IsEqualTo(TaskBarProgressState.None);
        await Assert.That(service.GetState(window)).IsEqualTo(TaskBarProgressState.None);
    }
}

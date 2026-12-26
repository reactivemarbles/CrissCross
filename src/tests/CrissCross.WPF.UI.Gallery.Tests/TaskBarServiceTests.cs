// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Interop;
using CrissCross.WPF.UI.TaskBar;
using WpfWindow = System.Windows.Window;

namespace CrissCross.WPF.UI.Gallery.Tests;

/// <summary>Verifies that the taskbar service remembers the state of each window.</summary>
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
        var states = await WpfTestDispatcher.RunAsync(static () =>
        {
            var window = new WpfWindow();
            var handle = new WindowInteropHelper(window).EnsureHandle();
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
        var states = await WpfTestDispatcher.RunAsync(static () =>
        {
            var window = new WpfWindow();
            var handle = new WindowInteropHelper(window).EnsureHandle();
            var service = new TaskBarService();
            _ = service.SetValue(handle, Current, Total);
            var withoutState = service.GetState(handle);
            _ = service.SetValue(handle, TaskBarProgressState.Error, Current, Total);
            var withState = service.GetState(handle);
            window.Close();
            return (withoutState, withState);
        });

        await Assert.That(states).IsEqualTo((TaskBarProgressState.Normal, TaskBarProgressState.Error));
    }

    /// <summary>A state set before a window loads is applied when it loads, and later progress keeps it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetState_BeforeTheWindowLoads_IsAppliedWhenItLoads()
    {
        var states = await WpfTestDispatcher.RunAsync(static () =>
        {
            var window = new WpfWindow { ShowInTaskbar = true, ShowActivated = false };
            var service = new TaskBarService();
            _ = service.SetState(window, TaskBarProgressState.Paused);
            _ = service.SetValue(window, Current, Total);
            var before = service.GetState(window);
            _ = new WindowInteropHelper(window).EnsureHandle();
            window.RaiseEvent(new(System.Windows.FrameworkElement.LoadedEvent));
            var after = service.GetState(window);
            window.Close();
            return (before, after);
        });

        await Assert.That(states).IsEqualTo((TaskBarProgressState.None, TaskBarProgressState.Paused));
    }

    /// <summary>A missing window or handle is refused and leaves no state behind.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetState_WithoutAWindow_IsRefused()
    {
        var service = new TaskBarService();

        await Assert.That(service.SetState(null, TaskBarProgressState.Error)).IsFalse();
        await Assert.That(service.SetValue(null, TaskBarProgressState.Error, Current, Total)).IsFalse();
        await Assert.That(service.SetValue(null, Current, Total)).IsFalse();
        await Assert.That(service.SetState(IntPtr.Zero, TaskBarProgressState.Error)).IsFalse();
        await Assert.That(service.GetState(IntPtr.Zero)).IsEqualTo(TaskBarProgressState.None);
        await Assert.That(service.GetState((WpfWindow?)null)).IsEqualTo(TaskBarProgressState.None);
    }
}

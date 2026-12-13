// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Runs behavioral checks on the WinUI application thread.</summary>
internal static class WinUiThread
{
    /// <summary>The shared application dispatcher startup.</summary>
    private static readonly Lazy<Task<DispatcherQueue>> Queue = new(Start);

    /// <summary>Keeps the dispatcher alive when a tested window closes.</summary>
    private static Window? _lifetimeWindow;

    /// <summary>Dispatches an asynchronous test to the application thread.</summary>
    /// <param name="action">The test body.</param>
    /// <returns>The completion of the dispatched test.</returns>
    /// <exception cref="InvalidOperationException">The dispatcher rejected the test.</exception>
    internal static async Task Run(Func<Task> action)
    {
        var queue = await Queue.Value;
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!queue.TryEnqueue(() => _ = Execute(action, completed)))
        {
            throw new InvalidOperationException("The WinUI dispatcher rejected the test.");
        }

        await completed.Task;
        GC.KeepAlive(_lifetimeWindow);
    }

    /// <summary>Completes a test while preserving its errors for the caller.</summary>
    /// <param name="action">The test body.</param>
    /// <param name="completed">The caller's completion source.</param>
    /// <returns>The dispatched operation.</returns>
    private static async Task Execute(Func<Task> action, TaskCompletionSource completed)
    {
        try
        {
            await action();
            completed.SetResult();
        }
        catch (Exception exception)
        {
            completed.SetException(exception);
        }
    }

    /// <summary>Starts an STA application thread.</summary>
    /// <returns>The initialized dispatcher.</returns>
    private static Task<DispatcherQueue> Start()
    {
        var ready = new TaskCompletionSource<DispatcherQueue>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                WinRT.ComWrappersSupport.InitializeComWrappers();
                Application.Start(arguments =>
                {
                    _ = new Application();
                    _lifetimeWindow = new();
                    var queue = DispatcherQueue.GetForCurrentThread();
                    SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(queue));
                    ready.SetResult(queue);
                });
            }
            catch (Exception exception)
            {
                _ = ready.TrySetException(exception);
            }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return ready.Task;
    }
}

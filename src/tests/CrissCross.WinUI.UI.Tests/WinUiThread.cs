// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Runs behavioral checks on the WinUI application thread.</summary>
internal static class WinUiThread
{
    /// <summary>The shared application dispatcher startup.</summary>
    private static readonly Lazy<Task<DispatcherQueue>> Queue = new(Start);

    /// <summary>Runs one test at a time, so that an unhandled error belongs to the test that is running.</summary>
    private static readonly SemaphoreSlim Turn = new(1, 1);

    /// <summary>The longest time that a test may use the application thread.</summary>
    private static readonly TimeSpan TestTimeout = TimeSpan.FromMinutes(1);

    /// <summary>Keeps the dispatcher alive when a tested window closes.</summary>
    private static Window? _lifetimeWindow;

    /// <summary>The completion source of the running test.</summary>
    private static TaskCompletionSource? _running;

    /// <summary>An error that came after its test had ended. It fails the next test, so that it is not lost.</summary>
    private static Exception? _lateError;

    /// <summary>Dispatches an asynchronous test to the application thread.</summary>
    /// <param name="action">The test body.</param>
    /// <returns>The completion of the dispatched test.</returns>
    /// <exception cref="InvalidOperationException">The dispatcher rejected the test.</exception>
    internal static async Task Run(Func<Task> action)
    {
        var queue = await Queue.Value;
        await Turn.WaitAsync();
        try
        {
            if (Interlocked.Exchange(ref _lateError, null) is { } lateError)
            {
                throw new InvalidOperationException("An earlier test caused an error after it had ended.", lateError);
            }

            var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            Volatile.Write(ref _running, completed);
            if (!queue.TryEnqueue(() => _ = Execute(action, completed)))
            {
                throw new InvalidOperationException("The WinUI dispatcher rejected the test.");
            }

            await completed.Task.WaitAsync(TestTimeout);
            GC.KeepAlive(_lifetimeWindow);
        }
        finally
        {
            Volatile.Write(ref _running, null);
            _ = Turn.Release();
        }
    }

    /// <summary>Dispatches a test to the application thread and returns what it found.</summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="action">The test body.</param>
    /// <returns>The result of the test body.</returns>
    internal static async Task<T> Run<T>(Func<T> action)
    {
        var result = default(T)!;
        await Run(
            () =>
            {
                result = action();
                return Task.CompletedTask;
            });
        return result;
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
            _ = completed.TrySetResult();
        }
        catch (Exception exception)
        {
            _ = completed.TrySetException(exception);
        }
    }

    /// <summary>Fails the running test with an error that no code caught. Without this, WinUI ends the process and hides the error.</summary>
    /// <param name="sender">The application.</param>
    /// <param name="args">The error.</param>
    private static void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs args)
    {
        args.Handled = true;
        var error = new InvalidOperationException($"Unhandled WinUI error: {args.Message}", args.Exception);
        if (Volatile.Read(ref _running)?.TrySetException(error) != true)
        {
            _ = Interlocked.CompareExchange(ref _lateError, error, null);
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
                    // An error that leaves this callback ends the process without a message.
                    try
                    {
                        var queue = DispatcherQueue.GetForCurrentThread();
                        SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(queue));
                        var application = new TestApplication(error =>
                        {
                            if (error is not null)
                            {
                                _ = ready.TrySetException(error);
                                return;
                            }

                            _lifetimeWindow = new();
                            _ = ready.TrySetResult(queue);
                        });
                        application.UnhandledException += OnUnhandledException;
                    }
                    catch (Exception exception)
                    {
                        _ = ready.TrySetException(exception);
                    }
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

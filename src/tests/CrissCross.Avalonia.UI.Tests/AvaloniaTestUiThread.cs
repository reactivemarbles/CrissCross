// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Themes.Fluent;
using ReactiveUI.Avalonia.Reactive;
#else
using CrissCross.Avalonia.UI.Gallery;
using ReactiveUI.Avalonia;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Runs Avalonia UI tests on the dispatcher thread that owns the test compositor.</summary>
internal static class AvaloniaTestUiThread
{
    /// <summary>Signals completion of Avalonia platform initialization.</summary>
    private static readonly TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Signals termination of the dispatcher loop.</summary>
    private static readonly TaskCompletionSource Stopped = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Starts the dispatcher thread once for the test assembly.</summary>
    private static readonly Lazy<Task> Startup = new(StartThread);

    /// <summary>Initializes Avalonia on the shared test UI thread.</summary>
    /// <returns>The platform initialization task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task EnsureStartedAsync() => Startup.Value;

    /// <summary>Runs a test action on the shared Avalonia UI thread.</summary>
    /// <param name="action">The action to run.</param>
    /// <returns>The dispatched action task.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>ReferenceEquals(completed, Stopped.Task)</c>.</exception>
    internal static async Task RunAsync(Func<Task> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        await EnsureStartedAsync();
        var execution = Dispatcher.UIThread.InvokeAsync(action);
        var completed = await Task.WhenAny(execution, Stopped.Task);
        if (ReferenceEquals(completed, Stopped.Task))
        {
            await Stopped.Task;
            throw new InvalidOperationException("The Avalonia dispatcher stopped before the test action completed.");
        }

        await execution;
    }

    /// <summary>Stops the shared Avalonia UI thread after the test assembly completes.</summary>
    /// <returns>The dispatcher shutdown task.</returns>
    internal static async Task ShutdownAsync()
    {
        if (!Startup.IsValueCreated)
        {
            return;
        }

        await Startup.Value;
        Dispatcher.UIThread.BeginInvokeShutdown(DispatcherPriority.Send);
        await Stopped.Task;
    }

    /// <summary>Creates and starts the dedicated dispatcher thread.</summary>
    /// <returns>The platform initialization task.</returns>
    private static Task StartThread()
    {
        var thread = new Thread(RunMessageLoop) { IsBackground = true, Name = "CrissCross Avalonia test UI thread" };
        thread.Start();
        return Started.Task;
    }

    /// <summary>Creates the builder of an application that uses the control themes.</summary>
    /// <returns>The application builder.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static AppBuilder CreateBuilder() =>
#if REACTIVELIST_REACTIVE
        AppBuilder.Configure<Application>().AfterSetup(static builder =>
        {
            var styles = builder.Instance!.Styles;
            styles.Add(new FluentTheme());
            Uri hosts = new("avares://CrissCross.Avalonia.Reactive/Themes/Index.axaml");
            styles.Add(new StyleInclude(hosts) { Source = hosts });
            Uri controls = new("avares://CrissCross.Avalonia.UI.Reactive/Themes/Index.axaml");
            styles.Add(new StyleInclude(controls) { Source = controls });
        });
#else
        AppBuilder.Configure<App>();
#endif

    /// <summary>Sets up a platform that draws without a screen, and runs its dispatcher loop.</summary>
    private static void RunMessageLoop()
    {
        try
        {
            _ = CreateBuilder()
                .UseHeadless(new() { UseHeadlessDrawing = false })
                .UseSkia()
                .WithInterFont()
                .With(new FontManagerOptions { DefaultFamilyName = "fonts:Inter#Inter" })
                .UseReactiveUI(static _ => { })
                .SetupWithoutStarting();
            Started.SetResult();
            Dispatcher.UIThread.MainLoop(CancellationToken.None);
        }
        catch (Exception exception)
        {
            _ = Started.TrySetException(exception);
            _ = Stopped.TrySetException(exception);
        }
        finally
        {
            _ = Stopped.TrySetResult();
        }
    }
}

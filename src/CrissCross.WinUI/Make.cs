// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.UI.Xaml;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>Creates WinUI application services.</summary>
public static class Make
{
    /// <summary>Serializes instance registration and cleanup.</summary>
    private static readonly Lock InstanceGate = new();

    /// <summary>Keeps the primary instance event alive.</summary>
    private static EventWaitHandle? _activationEvent;

    /// <summary>Retains the primary window activation callback.</summary>
    private static RegisteredWaitHandle? _activationRegistration;

    /// <summary>Ensures that only one instance runs for the current user.</summary>
    /// <param name="appName">The unique application name.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SingleInstance(string appName) => SingleInstance(appName, true);

    /// <summary>Ensures that only one application instance runs.</summary>
    /// <param name="appName">The unique application name.</param>
    /// <param name="uniquePerUser">Whether the instance name includes the current user.</param>
    /// <exception cref="InvalidOperationException">Another application instance is already running.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SingleInstance(string appName, bool uniquePerUser) => RegisterInstance(appName, uniquePerUser, null);

    /// <summary>Ensures one instance runs for the current user and activates its window on subsequent launches.</summary>
    /// <param name="appName">The unique application name.</param>
    /// <param name="window">The primary window.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SingleInstance(string appName, Window window) => SingleInstance(appName, window, true);

    /// <summary>Ensures one instance runs and activates its window when another instance starts.</summary>
    /// <param name="appName">The unique application name.</param>
    /// <param name="window">The window to activate on subsequent launches.</param>
    /// <param name="uniquePerUser">Whether the instance name includes the current user.</param>
    /// <exception cref="InvalidOperationException">Another application instance is already running.</exception>
    public static void SingleInstance(string appName, Window window, bool uniquePerUser)
    {
        ArgumentExceptionHelper.ThrowIfNull(window);
        RegisterInstance(appName, uniquePerUser, window);
    }

    /// <summary>Atomically registers the primary instance or signals the existing instance.</summary>
    /// <param name="appName">The appName.</param>
    /// <param name="uniquePerUser">The uniquePerUser.</param>
    /// <param name="window">The window.</param>
    /// <exception cref="InvalidOperationException">Another application instance is running.</exception>
    private static void RegisterInstance(string appName, bool uniquePerUser, Window? window)
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(appName);
        lock (InstanceGate)
        {
            if (_activationEvent is not null)
            {
                return;
            }

            var eventName = uniquePerUser
                ? $"{appName}-{Environment.MachineName}-{Environment.UserDomainName}-{Environment.UserName}"
                : $"{appName}-{Environment.MachineName}";
            var activationEvent = new EventWaitHandle(false, EventResetMode.AutoReset, eventName, out var createdNew);
            if (!createdNew)
            {
                using (activationEvent)
                {
                    _ = activationEvent.Set();
                }

                throw new InvalidOperationException("Another application instance is already running.");
            }

            _activationEvent = activationEvent;
            if (window is not null)
            {
                _activationRegistration = ThreadPool.RegisterWaitForSingleObject(
                    activationEvent,
                    static (state, timedOut) =>
                    {
                        if (!timedOut && state is Window primaryWindow)
                        {
                            _ = primaryWindow.DispatcherQueue.TryEnqueue(primaryWindow.Activate);
                        }
                    },
                    window,
                    Timeout.Infinite,
                    false);

                // A handler of Closed can still keep the window open.
                window.AppWindow.Destroying += OnWindowDestroying;
            }
        }
    }

    /// <summary>Releases the activation callback when the primary window closes.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="args">The args.</param>
    private static void OnWindowDestroying(Microsoft.UI.Windowing.AppWindow sender, object args)
    {
        lock (InstanceGate)
        {
            sender.Destroying -= OnWindowDestroying;
            _ = _activationRegistration?.Unregister(null);
            _activationRegistration = null;
            _activationEvent?.Dispose();
            _activationEvent = null;
        }
    }
}

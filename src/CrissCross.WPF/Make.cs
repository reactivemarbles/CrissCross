// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Windows;

/// <summary>Creates WPF application services.</summary>
public static class Make
{
    /// <summary>Stores whether the primary instance is running.</summary>
    private static bool _mainInstanceRunning;

    /// <summary>Makes the specified application Single Instance.</summary>
    /// <param name="appName">Name of the application, use a Guid in the Name to ensure unique.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SingleInstance(string appName) => SingleInstance(appName, true);

    /// <summary>Ensures that only one application instance is running.</summary>
    /// <param name="appName">Name of the application.</param>
    /// <param name="uniquePerUser">if set to <c>true</c> [unique per user].</param>
    /// <exception cref="InvalidOperationException">Another application instance is already running.</exception>
    public static void SingleInstance(string appName, bool uniquePerUser)
    {
        if (_mainInstanceRunning)
        {
            return;
        }

        _mainInstanceRunning = true;

        var eventName = uniquePerUser
            ? $"{appName}-{Environment.MachineName}-{Environment.UserDomainName}-{Environment.UserName}"
            : $"{appName}-{Environment.MachineName}";

        var isSecondaryInstance = true;

        EventWaitHandle? eventWaitHandle = null;
        try
        {
            eventWaitHandle = EventWaitHandle.OpenExisting(eventName);
        }
        catch
        {
            // This code only runs on the first instance.
            isSecondaryInstance = false;
        }

        if (isSecondaryInstance)
        {
            ActivateFirstInstanceWindow(eventWaitHandle);
            throw new InvalidOperationException("Another application instance is already running.");
        }

        RegisterFirstInstanceWindowActivation(Application.Current, eventName);
    }

    /// <summary>Signals the first application instance to activate its window.</summary>
    /// <param name="eventWaitHandle">The first-instance event handle.</param>
    private static void ActivateFirstInstanceWindow(EventWaitHandle? eventWaitHandle) => _ = eventWaitHandle?.Set();

    /// <summary>Registers activation for the first application instance.</summary>
    /// <param name="app">The WPF application.</param>
    /// <param name="eventName">The event name.</param>
    private static void RegisterFirstInstanceWindowActivation(Application app, string eventName)
    {
        var eventWaitHandle = new EventWaitHandle(false, EventResetMode.AutoReset, eventName);
        _ = ThreadPool.RegisterWaitForSingleObject(eventWaitHandle, WaitOrTimerCallback, app, Timeout.Infinite, false);
        eventWaitHandle.Close();
    }

    /// <summary>Runs the first-instance activation callback.</summary>
    /// <param name="state">The callback state.</param>
    /// <param name="timedOut">A value indicating whether the wait timed out.</param>
    private static void WaitOrTimerCallback(object? state, bool timedOut)
    {
        if (timedOut)
        {
            return;
        }

        _ = ((Application?)state)?.Dispatcher.BeginInvoke(
            new Action(static () => _ = Application.Current.MainWindow.Activate()));
    }
}

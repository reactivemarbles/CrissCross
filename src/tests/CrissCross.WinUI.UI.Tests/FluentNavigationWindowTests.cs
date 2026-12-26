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

/// <summary>Checks when a <see cref="FluentNavigationWindow"/> releases its resources.</summary>
public sealed class FluentNavigationWindowTests
{
    /// <summary>The longest wait for a window to close.</summary>
    private static readonly TimeSpan CloseTimeout = TimeSpan.FromSeconds(10);

    /// <summary>A window whose close was canceled stays registered, and is forgotten once it does close.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CanceledClose_KeepsTheWindow()
    {
        var staysOpen = true;
        var isKept = false;
        var isForgotten = false;
        await WinUiThread.Run(async () =>
        {
            using var window = new FluentNavigationWindow();
            var destroyed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            window.Closed += (_, args) => args.Handled = staysOpen;
            window.AppWindow.Destroying += (_, _) => _ = destroyed.TrySetResult();
            UiApplication.Current.RegisterWindow(window);
            window.Activate();
            window.Close();
            isKept = !destroyed.Task.IsCompleted && IsRegistered(window);
            staysOpen = false;
            window.Close();
            await destroyed.Task.WaitAsync(CloseTimeout);
            isForgotten = !IsRegistered(window);
        });

        await Assert.That(isKept).IsTrue();
        await Assert.That(isForgotten).IsTrue();
    }

    /// <summary>Checks whether the application still knows a window.</summary>
    /// <param name="window">The window.</param>
    /// <returns>True if the window is registered.</returns>
    private static bool IsRegistered(Microsoft.UI.Xaml.Window window)
    {
        foreach (var candidate in UiApplication.Current.Windows)
        {
            if (ReferenceEquals(candidate, window))
            {
                return true;
            }
        }

        return false;
    }
}

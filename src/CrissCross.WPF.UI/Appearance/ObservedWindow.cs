// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Holds the theme settings and message source for a watched window.</summary>
internal sealed class ObservedWindow
{
    /// <summary>The source that delivers native window messages.</summary>
    private readonly HwndSource _source;

    /// <summary>Initializes a new instance of the <see cref="ObservedWindow"/> class.</summary>
    /// <param name="handle">The native handle of the window to watch.</param>
    /// <param name="backdrop">The background effect requested for this window.</param>
    /// <param name="forceBackgroundReplace"><c>true</c> to record a request to replace the existing background; otherwise, <c>false</c>.</param>
    /// <param name="updateAccents"><c>true</c> to refresh app accent colors on a theme change; otherwise, <c>false</c>.</param>
    /// <exception cref="InvalidOperationException">The handle has no WPF window source.</exception>
    internal ObservedWindow(IntPtr handle, WindowBackdropType backdrop, bool forceBackgroundReplace, bool updateAccents)
    {
        Handle = handle;
        Backdrop = backdrop;
        ForceBackgroundReplace = forceBackgroundReplace;
        UpdateAccents = updateAccents;
        HasHook = false;

        var windowSource = HwndSource.FromHwnd(handle);
        _source = windowSource ?? throw new InvalidOperationException("Unable to determine the window source.");
    }

    /// <summary>Gets the WPF window at the root of the message source, if one is present.</summary>
    internal Window? RootVisual => (Window?)_source.RootVisual;

    /// <summary>Gets the native handle used to identify this window in message callbacks.</summary>
    internal IntPtr Handle { get; }

    /// <summary>Gets the background effect to use when applying the theme.</summary>
    internal WindowBackdropType Backdrop { get; }

    /// <summary>Gets a value indicating whether registration requested background replacement.</summary>
    internal bool ForceBackgroundReplace { get; }

    /// <summary>Gets a value indicating whether a theme change should refresh app accent colors.</summary>
    internal bool UpdateAccents { get; }

    /// <summary>Gets a value indicating whether the source has a registered message callback.</summary>
    internal bool HasHook { get; private set; }

    /// <summary>Registers a callback for messages sent to this window.</summary>
    /// <param name="hook">The callback to register with the native message source.</param>
    internal void AddHook(HwndSourceHook hook)
    {
        _source.AddHook(hook);

        HasHook = true;
    }

    /// <summary>Stops forwarding this window's messages to the callback.</summary>
    /// <param name="hook">The callback to remove from the native message source.</param>
    internal void RemoveHook(HwndSourceHook hook)
    {
        _source.RemoveHook(hook);

        HasHook = false;
    }
}

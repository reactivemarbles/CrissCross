// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Runs an action when a window moves, changes size or is no longer the active window.</summary>
internal sealed class WindowDismissal
{
    /// <summary>The root of the window content.</summary>
    private readonly XamlRoot _root;

    /// <summary>The action to run.</summary>
    private readonly Action _dismiss;

    /// <summary>The window, if it has one of its own.</summary>
    private readonly AppWindow? _window;

    /// <summary>Reports when the window becomes active or inactive.</summary>
    private readonly InputActivationListener? _activation;

    /// <summary>Initializes a new instance of the <see cref="WindowDismissal"/> class.</summary>
    /// <param name="root">The root of the window content.</param>
    /// <param name="dismiss">The action to run.</param>
    internal WindowDismissal(XamlRoot root, Action dismiss)
    {
        _root = root;
        _dismiss = dismiss;
        _root.Changed += OnRootChanged;
        if (root.ContentIslandEnvironment is not { } environment)
        {
            return;
        }

        _window = AppWindow.GetFromWindowId(environment.AppWindowId);
        if (_window is not null)
        {
            _window.Changed += OnWindowChanged;
        }

        _activation = InputActivationListener.GetForWindowId(environment.AppWindowId);
        if (_activation is null)
        {
            return;
        }

        _activation.InputActivationChanged += OnActivationChanged;
    }

    /// <summary>Stops watching the window.</summary>
    internal void Stop()
    {
        _root.Changed -= OnRootChanged;
        if (_window is not null)
        {
            _window.Changed -= OnWindowChanged;
        }

        if (_activation is null)
        {
            return;
        }

        _activation.InputActivationChanged -= OnActivationChanged;
    }

    /// <summary>Runs the action after the content changes size.</summary>
    /// <param name="sender">The root of the window content.</param>
    /// <param name="args">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRootChanged(XamlRoot sender, XamlRootChangedEventArgs args) => _dismiss();

    /// <summary>Runs the action after the window moves.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="args">The event data.</param>
    private void OnWindowChanged(AppWindow sender, AppWindowChangedEventArgs args)
    {
        if (!args.DidPositionChange && !args.DidSizeChange)
        {
            return;
        }

        _dismiss();
    }

    /// <summary>Runs the action after the window is no longer active.</summary>
    /// <param name="sender">The listener.</param>
    /// <param name="args">The event data.</param>
    private void OnActivationChanged(InputActivationListener sender, InputActivationListenerActivationChangedEventArgs args)
    {
        if (sender.State != InputActivationState.Deactivated)
        {
            return;
        }

        _dismiss();
    }
}

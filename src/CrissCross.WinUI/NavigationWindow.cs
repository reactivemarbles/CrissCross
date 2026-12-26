// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>A WinUI window whose content is supplied by a CrissCross routed view host.</summary>
[DebuggerDisplay("NavigationWindow: {HostName}")]
public class NavigationWindow : Window, ISetNavigation, IUseNavigation, IActivatableView, ICanActivate, IDisposable
{
    /// <summary>Publishes when the window becomes active.</summary>
    private readonly Signal<Unit> _activated = new();

    /// <summary>Publishes when the window loses activation.</summary>
    private readonly Signal<Unit> _deactivated = new();

    /// <summary>Tracks the last native window activation state.</summary>
    private bool _isActive;

    /// <summary>Indicates whether the window's navigation lifetime has ended.</summary>
    private bool _closed;

    /// <summary>Indicates whether the activation and navigation resources have been released.</summary>
    private bool _disposed;

    /// <summary>Initializes a new instance of the <see cref="NavigationWindow"/> class.</summary>
    public NavigationWindow()
    {
        NavigationFrame = new() { Name = $"CrissCrossWindow_{Guid.NewGuid():N}" };
        Content = NavigationFrame;
        Activated += OnWindowActivated;

        // A handler of Closed can still keep the window open, so the resources stay until the window is destroyed.
        AppWindow.Destroying += OnWindowDestroying;
    }

    /// <summary>Gets the window's routed content host.</summary>
    public ViewModelRoutedViewHost NavigationFrame { get; }

    /// <summary>Gets or sets the stable route name used by this window.</summary>
    /// <remarks>A unique name is generated on first activation if no name was supplied.</remarks>
    public string HostName
    {
        get => NavigationFrame.HostName;
        set
        {
            ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(value);
            ObjectDisposedExceptionHelper.ThrowIf(_disposed, this);
            if (string.Equals(HostName, value, StringComparison.Ordinal))
            {
                return;
            }

            NavigationFrame.Unregister();
            NavigationFrame.HostName = value;
            this.SetMainNavigationHost(NavigationFrame);
        }
    }

    /// <summary>Gets or sets whether the window permits backwards navigation.</summary>
    public bool? NavigateBackIsEnabled
    {
        get => NavigationFrame.NavigateBackIsEnabled;
        set => NavigationFrame.NavigateBackIsEnabled = value;
    }

    /// <summary>Gets the window's back-navigation availability stream.</summary>
    public IObservable<bool?> CanNavigateBack => NavigationFrame.CanNavigateBackObservable;

    /// <summary>Gets the transitions applied to routed content.</summary>
    public TransitionCollection? NavigationTransitions => NavigationFrame.NavigationTransitions;

    /// <inheritdoc/>
    string ISetNavigation.Name => HostName;

    /// <inheritdoc/>
    string IUseNavigation.Name => HostName;

    /// <inheritdoc/>
    string IUseHostedNavigation.Name => HostName;

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Activated => _activated;

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Deactivated => _deactivated;

    /// <summary>Closes the window and releases the navigation and activation resources.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Runs before ReactiveUI publishes the activation of this window.</summary>
    protected virtual void OnActivated() { }

    /// <summary>Releases the window's managed resources after it closes.</summary>
    /// <param name="disposing">Whether managed resources should be released.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || _disposed)
        {
            return;
        }

        _disposed = true;
        Activated -= OnWindowActivated;
        if (_isActive)
        {
            _deactivated.OnNext(Unit.Default);
        }

        NavigationFrame.Dispose();
        _activated.Dispose();
        _deactivated.Dispose();
        if (_closed)
        {
            return;
        }

        Close();
    }

    /// <summary>Registers the host and forwards changes in the native activation state.</summary>
    /// <param name="sender">The window raising the event.</param>
    /// <param name="args">The native activation state.</param>
    private void OnWindowActivated(object sender, WindowActivatedEventArgs args)
    {
        var isActive = args.WindowActivationState != WindowActivationState.Deactivated;
        if (_isActive == isActive)
        {
            return;
        }

        _isActive = isActive;
        if (!isActive)
        {
            _deactivated.OnNext(Unit.Default);
            return;
        }

        if (string.IsNullOrWhiteSpace(HostName))
        {
            HostName = NavigationFrame.Name;
        }

        OnActivated();
        _activated.OnNext(Unit.Default);
    }

    /// <summary>Releases the navigation host and activation subscriptions when the window is destroyed.</summary>
    /// <param name="sender">The frame of the window.</param>
    /// <param name="args">The event has no data.</param>
    private void OnWindowDestroying(Microsoft.UI.Windowing.AppWindow sender, object args)
    {
        _closed = true;
        Dispose(disposing: true);
    }
}

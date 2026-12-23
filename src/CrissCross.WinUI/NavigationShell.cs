// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>A native WinUI navigation pane with a CrissCross content host and back button.</summary>
[DebuggerDisplay("NavigationShell: {HostName}")]
public partial class NavigationShell : NavigationView, ISetNavigation, IUseNavigation, IDisposable
{
    /// <summary>Identifies the <see cref="HostName"/> dependency property.</summary>
    public static readonly DependencyProperty HostNameProperty = DependencyProperty.Register(
        nameof(HostName),
        typeof(string),
        typeof(NavigationShell),
        new(string.Empty, static (sender, _) => ((NavigationShell)sender).UpdateRegistration()));

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(NavigationShell),
        new(true, static (sender, args) => ((NavigationShell)sender).NavigationFrame.NavigateBackIsEnabled = (bool?)args.NewValue));

    /// <summary>Provides an isolated route name when neither a host name nor a XAML name is supplied.</summary>
    private readonly string _defaultHostName = $"CrissCrossShell_{Guid.NewGuid():N}";

    /// <summary>Keeps the native back button in sync with the route journal.</summary>
    private readonly IDisposable _backAvailability;

    /// <summary>Indicates whether the host is currently registered.</summary>
    private bool _registered;

    /// <summary>Indicates whether the shell has released its resources.</summary>
    private bool _disposed;

    /// <summary>Initializes a new instance of the <see cref="NavigationShell"/> class.</summary>
    public NavigationShell()
    {
        NavigationFrame = new() { Name = _defaultHostName };
        Content = NavigationFrame;
        _backAvailability = NavigationFrame.CanNavigateBackObservable.Subscribe(canGoBack => IsBackEnabled = canGoBack == true);
        IsBackEnabled = false;
        BackRequested += OnBackRequested;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>Gets the routed host that supplies the shell content.</summary>
    public ViewModelRoutedViewHost NavigationFrame { get; }

    /// <summary>Gets or sets the shell's route name. An empty value uses the control name or a generated name.</summary>
    public string HostName
    {
        get => (string)GetValue(HostNameProperty);
        set => SetValue(HostNameProperty, value);
    }

    /// <summary>Gets or sets whether the shell permits backwards navigation.</summary>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <inheritdoc/>
    string ISetNavigation.Name => RouteName;

    /// <inheritdoc/>
    string IUseNavigation.Name => RouteName;

    /// <inheritdoc/>
    string IUseHostedNavigation.Name => RouteName;

    /// <summary>Gets the explicit name, XAML name, or per-instance fallback.</summary>
    private string RouteName
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(HostName))
            {
                return HostName;
            }

            return string.IsNullOrWhiteSpace(Name) ? _defaultHostName : Name;
        }
    }

    /// <summary>Registers the navigation host. Called automatically when the shell loads.</summary>
    public void Setup()
    {
        ObjectDisposedExceptionHelper.ThrowIf(_disposed, this);
        var routeName = RouteName;
        if (_registered && string.Equals(NavigationFrame.HostName, routeName, StringComparison.Ordinal))
        {
            return;
        }

        NavigationFrame.Unregister();
        NavigationFrame.HostName = routeName;
        this.SetMainNavigationHost(NavigationFrame);
        _registered = true;
    }

    /// <summary>Releases the shell's navigation host and back subscription.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Disposes the shell's managed navigation resources.</summary>
    /// <param name="disposing">Whether managed resources should be released.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || _disposed)
        {
            return;
        }

        _disposed = true;
        Loaded -= OnLoaded;
        Unloaded -= OnUnloaded;
        BackRequested -= OnBackRequested;
        _backAvailability.Dispose();
        NavigationFrame.Dispose();
    }

    /// <summary>Handles the native back button.</summary>
    /// <param name="sender">The navigation view that raised the request.</param>
    /// <param name="args">The native event arguments.</param>
    private void OnBackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args) => _ = NavigationFrame.NavigateBack();

    /// <summary>Registers the host when it enters the visual tree.</summary>
    /// <param name="sender">The shell being loaded.</param>
    /// <param name="args">The load event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnLoaded(object sender, RoutedEventArgs args) => Setup();

    /// <summary>Unregisters the host when the shell leaves the visual tree.</summary>
    /// <param name="sender">The shell being unloaded.</param>
    /// <param name="args">The unload event arguments.</param>
    private void OnUnloaded(object sender, RoutedEventArgs args)
    {
        // When this control moves, the event for the old place can arrive after the control has loaded in the new one.
        if (IsLoaded)
        {
            return;
        }

        _registered = false;
        NavigationFrame.Unregister();
    }

    /// <summary>Applies a change in route name to an existing registration.</summary>
    private void UpdateRegistration()
    {
        if (!_registered || _disposed)
        {
            return;
        }

        Setup();
    }
}

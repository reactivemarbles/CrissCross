// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using Windows.UI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>Displays a native WebView2 browser beneath a routed XAML overlay.</summary>
[System.Diagnostics.DebuggerDisplay("NavigationWebView: {Source}")]
public partial class NavigationWebView : ContentControl, IDisposable, IUseNavigation, ISetNavigation, IActivatableView
{
    /// <summary>Identifies the overlay content property.</summary>
    public static new readonly DependencyProperty ContentProperty = DependencyProperty.Register(
        nameof(Content),
        typeof(object),
        typeof(NavigationWebView),
        new(null, OnContentChanged));

    /// <summary>Identifies the browser source property.</summary>
    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        nameof(Source),
        typeof(Uri),
        typeof(NavigationWebView),
        new(null, OnSourceChanged));

    /// <summary>Identifies the navigation host name property.</summary>
    public static readonly DependencyProperty HostNameProperty = DependencyProperty.Register(
        nameof(HostName),
        typeof(string),
        typeof(NavigationWebView),
        new(null, OnHostNameChanged));

    /// <summary>Identifies the backward navigation setting.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(NavigationWebView),
        new(true, OnNavigateBackChanged));

    /// <summary>Identifies the automatic disposal setting.</summary>
    public static readonly DependencyProperty AutoDisposeProperty = DependencyProperty.Register(
        nameof(AutoDispose),
        typeof(bool),
        typeof(NavigationWebView),
        new(true));

    /// <summary>Identifies the default browser background color.</summary>
    public static readonly DependencyProperty DefaultBackgroundColorProperty = DependencyProperty.Register(
        nameof(DefaultBackgroundColor),
        typeof(Color),
        typeof(NavigationWebView),
        new(Colors.White, OnBackgroundColorChanged));

    /// <summary>Stores the native browser beneath the overlay.</summary>
    private readonly WebView2 _webBrowser;

    /// <summary>Stores the transition property subscription token.</summary>
    private readonly long _transitionsToken;

    /// <summary>Records whether cleanup has already started.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the <see cref="NavigationWebView"/> class.</summary>
    public NavigationWebView()
    {
        _webBrowser = new();
        NavigationFrame = new() { Name = $"CrissCrossWebView_{Guid.NewGuid():N}" };
        var layoutRoot = new Grid();
        layoutRoot.Children.Add(_webBrowser);
        layoutRoot.Children.Add(NavigationFrame);
        base.Content = layoutRoot;
        _transitionsToken = RegisterPropertyChangedCallback(ContentTransitionsProperty, OnContentTransitionsChanged);
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>Gets the routed overlay navigation host.</summary>
    public ViewModelRoutedViewHost NavigationFrame { get; }

    /// <summary>Gets the underlying browser for native WebView2 events and settings.</summary>
    public WebView2 WebBrowser => _webBrowser;

    /// <summary>Gets the initialized browser core, or null before initialization.</summary>
    public CoreWebView2? CoreWebView2 => _webBrowser.CoreWebView2;

    /// <summary>Gets an observable reporting whether the routed overlay can navigate back.</summary>
    public IObservable<bool?> CanNavigateBack => NavigationFrame.CanNavigateBackObservable;

    /// <summary>Gets or sets the overlay content.</summary>
    public new object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Gets or sets the browser address.</summary>
    public Uri? Source
    {
        get => (Uri?)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>Gets or sets the logical name of the overlay navigation host.</summary>
    public string? HostName
    {
        get => (string?)GetValue(HostNameProperty);
        set => SetValue(HostNameProperty, value);
    }

    /// <summary>Gets or sets whether routed backward navigation is enabled.</summary>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether unloading disposes the browser and overlay.</summary>
    public bool AutoDispose
    {
        get => (bool)GetValue(AutoDisposeProperty);
        set => SetValue(AutoDisposeProperty, value);
    }

    /// <summary>Gets or sets the native browser background color.</summary>
    public Color DefaultBackgroundColor
    {
        get => (Color)GetValue(DefaultBackgroundColorProperty);
        set => SetValue(DefaultBackgroundColorProperty, value);
    }

    /// <summary>Gets a value indicating whether the browser has a previous history entry.</summary>
    public bool CanGoBack => _webBrowser.CanGoBack;

    /// <summary>Gets a value indicating whether the browser has a subsequent history entry.</summary>
    public bool CanGoForward => _webBrowser.CanGoForward;

    /// <inheritdoc/>
    string? IUseNavigation.Name => NavigationFrame.HostName;

    /// <inheritdoc/>
    string? IUseHostedNavigation.Name => NavigationFrame.HostName;

    /// <inheritdoc/>
    string? ISetNavigation.Name => NavigationFrame.HostName;

    /// <summary>Navigates to the previous browser history entry.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void GoBack() => _webBrowser.GoBack();

    /// <summary>Navigates to the next browser history entry.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void GoForward() => _webBrowser.GoForward();

    /// <summary>Reloads the current browser document.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reload() => _webBrowser.Reload();

    /// <summary>Stops pending browser navigation and resource loading.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Stop() => _webBrowser.CoreWebView2?.Stop();

    /// <summary>Displays HTML in the browser.</summary>
    /// <param name="htmlContent">The HTML document.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateToString(string htmlContent) => _webBrowser.NavigateToString(htmlContent);

    /// <summary>Executes JavaScript in the current document.</summary>
    /// <param name="javaScript">The script to execute.</param>
    /// <returns>The JSON encoded script result.</returns>
    public async Task<string> ExecuteScriptAsync(string javaScript) => await _webBrowser.ExecuteScriptAsync(javaScript);

    /// <summary>Initializes the native browser core.</summary>
    /// <returns>A task representing initialization.</returns>
    public async Task EnsureCoreWebView2Async() => await _webBrowser.EnsureCoreWebView2Async();

    /// <summary>Initializes the native browser core using an environment.</summary>
    /// <param name="environment">The browser environment.</param>
    /// <returns>A task representing initialization.</returns>
    public async Task EnsureCoreWebView2Async(CoreWebView2Environment environment) => await _webBrowser.EnsureCoreWebView2Async(environment);

    /// <summary>Initializes the native browser core using environment and controller options.</summary>
    /// <param name="environment">The browser environment.</param>
    /// <param name="controllerOptions">The controller options.</param>
    /// <returns>A task representing initialization.</returns>
    public async Task EnsureCoreWebView2Async(CoreWebView2Environment environment, CoreWebView2ControllerOptions controllerOptions) =>
        await _webBrowser.EnsureCoreWebView2Async(environment, controllerOptions);

    /// <summary>Closes the browser and disposes the routed overlay.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases browser and navigation resources.</summary>
    /// <param name="disposing">Whether managed resources should be released.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        Loaded -= OnLoaded;
        Unloaded -= OnUnloaded;
        UnregisterPropertyChangedCallback(ContentTransitionsProperty, _transitionsToken);
        NavigationFrame.Dispose();
        _webBrowser.Close();
    }

    /// <summary>Updates the routed overlay content.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="args">The args.</param>
    private static void OnContentChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        ((NavigationWebView)sender).NavigationFrame.Content = args.NewValue;

    /// <summary>Navigates the native browser to the new address.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="args">The args.</param>
    private static void OnSourceChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        ((NavigationWebView)sender)._webBrowser.Source = (Uri)args.NewValue;

    /// <summary>Updates the routed overlay host name.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="args">The args.</param>
    private static void OnHostNameChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        var browser = (NavigationWebView)sender;
        if (browser.IsLoaded)
        {
            browser.RegisterNavigationFrame();
        }
    }

    /// <summary>Updates the routed overlay backward navigation setting.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="args">The args.</param>
    private static void OnNavigateBackChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        ((NavigationWebView)sender).NavigationFrame.NavigateBackIsEnabled = (bool?)args.NewValue;

    /// <summary>Updates the native browser background color.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="args">The args.</param>
    private static void OnBackgroundColorChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        ((NavigationWebView)sender)._webBrowser.DefaultBackgroundColor = (Color)args.NewValue;

    /// <summary>Updates the routed overlay transitions.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="property">The property.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnContentTransitionsChanged(DependencyObject sender, DependencyProperty property) =>
        NavigationFrame.SetValue(ViewModelRoutedViewHost.NavigationTransitionsProperty, ContentTransitions);

    /// <summary>Registers the overlay when the control enters the visual tree.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="args">The args.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnLoaded(object sender, RoutedEventArgs args) => RegisterNavigationFrame();

    /// <summary>Disposes the browser and overlay when automatic disposal is enabled.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="args">The args.</param>
    private void OnUnloaded(object sender, RoutedEventArgs args)
    {
        // When this control moves, the event for the old place can arrive after the control has loaded in the new one.
        if (IsLoaded)
        {
            return;
        }

        if (!AutoDispose)
        {
            NavigationFrame.Unregister();
            return;
        }

        // The event for the old place can also arrive first. A control that has a parent may be about to load in the new place.
        if (Parent is not null && DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, DisposeIfUnloaded))
        {
            return;
        }

        Dispose();
    }

    /// <summary>Disposes the browser if it did not load again after it left its old place.</summary>
    private void DisposeIfUnloaded()
    {
        if (IsLoaded)
        {
            return;
        }

        Dispose();
    }

    /// <summary>Registers or renames the overlay without replacing the browser or its history.</summary>
    private void RegisterNavigationFrame()
    {
        if (Volatile.Read(ref _disposed) != 0)
        {
            return;
        }

        NavigationFrame.Unregister();
        var requestedName = string.IsNullOrWhiteSpace(HostName) ? Name : HostName;
        NavigationFrame.HostName = string.IsNullOrWhiteSpace(requestedName) ? NavigationFrame.Name : requestedName;
        this.SetMainNavigationHost(NavigationFrame);
    }
}

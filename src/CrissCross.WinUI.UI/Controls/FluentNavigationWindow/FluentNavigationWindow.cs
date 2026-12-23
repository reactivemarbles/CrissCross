// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Animation;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Hosts view model navigation in a window with a title bar and optional content around the frame.</summary>
/// <seealso cref="FluentWindow" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[DebuggerDisplay("{GetType().Name,nq}: {Name}")]
public class FluentNavigationWindow : FluentWindow, ISetNavigation, IUseNavigation, IActivatableView, ICanActivate, IDisposable
{
    /// <summary>Publishes when the window becomes active.</summary>
    private readonly Signal<Unit> _activated = new();

    /// <summary>Publishes when the window loses activation.</summary>
    private readonly Signal<Unit> _deactivated = new();

    /// <summary>Whether the window is active.</summary>
    private bool _isActive;

    /// <summary>Whether the window is closed.</summary>
    private bool _closed;

    /// <summary>Whether the frame and the streams are released.</summary>
    private bool _disposed;

    /// <summary>Whether the frame is registered under the name of the window.</summary>
    private bool _isRegistered;

    /// <summary>Initializes a new instance of the <see cref="FluentNavigationWindow"/> class.</summary>
    public FluentNavigationWindow()
        : base(new FluentNavigationWindowChrome())
    {
        Root = (FluentNavigationWindowChrome)Chrome;
        NavigationFrame = new();
        Root.NavigationFrame = NavigationFrame;
        Activated += OnWindowActivated;

        // A handler of Closed can still keep the window open.
        AppWindow.Destroying += OnWindowDestroying;
    }

    /// <summary>Gets the host that shows the current view.</summary>
    /// <remarks>It is registered under <see cref="Window.Name"/> when the window is first activated.</remarks>
    public ViewModelRoutedViewHost NavigationFrame { get; }

    /// <summary>Gets the stream that tells whether the frame can navigate back.</summary>
    public IObservable<bool?> CanNavigateBack => NavigationFrame.CanNavigateBackObservable;

    /// <summary>Gets or sets a value indicating whether the frame may navigate back. It may by default.</summary>
    public bool? NavigateBackIsEnabled
    {
        get => NavigationFrame.NavigateBackIsEnabled;
        set => NavigationFrame.NavigateBackIsEnabled = value;
    }

    /// <summary>Gets the animations that run when the frame shows another view. The default is an entrance.</summary>
    public TransitionCollection? NavigationTransitions => NavigationFrame.NavigationTransitions;

    /// <summary>Gets or sets the icon shown in the title bar.</summary>
    public ImageSource? TitleIcon
    {
        get => Root.TitleIcon;
        set => Root.TitleIcon = value;
    }

    /// <summary>Gets or sets the content between the icon and the title.</summary>
    public object? TitleContent
    {
        get => Root.TitleContent;
        set => Root.TitleContent = value;
    }

    /// <summary>Gets or sets the content next to the window buttons.</summary>
    public object? TitleHeader
    {
        get => Root.TitleHeader;
        set => Root.TitleHeader = value;
    }

    /// <summary>Gets or sets the content above the navigation frame.</summary>
    public object? TopContent
    {
        get => Root.TopContent;
        set => Root.TopContent = value;
    }

    /// <summary>Gets or sets the content to the left of the navigation frame.</summary>
    public object? LeftContent
    {
        get => Root.LeftContent;
        set => Root.LeftContent = value;
    }

    /// <summary>Gets or sets the content to the right of the navigation frame.</summary>
    public object? RightContent
    {
        get => Root.RightContent;
        set => Root.RightContent = value;
    }

    /// <summary>Gets or sets the content below the navigation frame.</summary>
    public object? BottomContent
    {
        get => Root.BottomContent;
        set => Root.BottomContent = value;
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the maximize button. It does by default.</summary>
    public bool ShowMaximize
    {
        get => Root.ShowMaximize;
        set => Root.ShowMaximize = value;
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the minimize button. It does by default.</summary>
    public bool ShowMinimize
    {
        get => Root.ShowMinimize;
        set => Root.ShowMinimize = value;
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the help button. It does not by default.</summary>
    public bool ShowHelp
    {
        get => Root.ShowHelp;
        set => Root.ShowHelp = value;
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the close button. It does by default.</summary>
    public bool ShowClose
    {
        get => Root.ShowClose;
        set => Root.ShowClose = value;
    }

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Activated => _activated;

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Deactivated => _deactivated;

    /// <summary>Gets the control at the root of the window.</summary>
    private FluentNavigationWindowChrome Root { get; }

    /// <summary>Closes the window and releases the frame and the activation streams.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Runs before ReactiveUI publishes the activation of this window.</summary>
    protected virtual void OnActivated()
    {
    }

    /// <summary>Releases the frame and the activation streams after the window closes.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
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

    /// <summary>Registers the frame and publishes changes in the activation of the window.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="args">The new activation state.</param>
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

        if (!_isRegistered)
        {
            _isRegistered = true;
            NavigationFrame.HostName = Name;
            this.SetMainNavigationHost(NavigationFrame);
        }

        OnActivated();
        _activated.OnNext(Unit.Default);
    }

    /// <summary>Releases the frame and the activation streams.</summary>
    /// <param name="sender">The frame of the window.</param>
    /// <param name="args">The event has no data.</param>
    private void OnWindowDestroying(Microsoft.UI.Windowing.AppWindow sender, object args)
    {
        _closed = true;
        Dispose(disposing: true);
    }
}

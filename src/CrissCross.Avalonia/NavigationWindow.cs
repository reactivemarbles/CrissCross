// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>Hosts Avalonia navigation content in a window.</summary>
/// <remarks>
/// The window creates a <see cref="ViewModelRoutedViewHost"/>, called the navigation frame, when it finishes initialization.
/// The frame appears in the template content presenter named <c>PART_ContentPresenter</c> if that presenter has no content.
/// The window disposes the frame when the window closes.
/// </remarks>
/// <seealso cref="TemplatedControl" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[System.Diagnostics.DebuggerDisplay("NavigationWindow: {CanNavigateBack}")]
public class NavigationWindow : Window, ISetNavigation, IUseNavigation, IActivatableView
{
    /// <summary>Identifies the XAML-addressable view-model property shared by all navigation window types.</summary>
    public static readonly StyledProperty<object?> ViewModelProperty =
        AvaloniaProperty.Register<NavigationWindow, object?>(nameof(ViewModel));

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> styled property. The default is <see langword="true"/>.</summary>
    public static readonly StyledProperty<bool?> NavigateBackIsEnabledProperty = AvaloniaProperty.Register<
        NavigationWindow,
        bool?
    >(nameof(NavigateBackIsEnabled), defaultValue: true);

    /// <summary>Identifies the <see cref="NavigationFrame"/> styled property.</summary>
    public static readonly StyledProperty<ViewModelRoutedViewHost?> NavigationFrameProperty = AvaloniaProperty.Register<
        NavigationWindow,
        ViewModelRoutedViewHost?
    >(nameof(NavigationFrame));

    /// <summary>The chosen or resolved navigation host name, or <see langword="null"/> when there is none yet.</summary>
    private string? _navigationHostName;

    /// <summary>Whether the host name was generated, so that a window name may replace it.</summary>
    private bool _isHostNameGenerated;

    /// <summary>Initializes static members of the <see cref="NavigationWindow"/> class.</summary>
    static NavigationWindow() => _ = NavigationFrameProperty.Changed.Subscribe(
            static (e) =>
            {
                if (
                    e.Sender is not NavigationWindow navigationWindow
                    || e.NewValue.Value is not ViewModelRoutedViewHost host)
                {
                    return;
                }

                navigationWindow.ConfigureNavigationHost(host, nameof(NavigationWindow));
            });

    /// <summary>Gets a stream that reports whether the navigation frame can go back.</summary>
    /// <value>
    /// The stream from the navigation frame, or <see langword="null"/> before the frame is created.
    /// </value>
    public IObservable<bool?>? CanNavigateBack => NavigationFrame?.CanNavigateBackObservable;

    /// <summary>Gets or sets the stable routed navigation host name. A host name identifies the navigation frame for navigation.</summary>
    /// <remarks>
    /// The getter returns the window name when no host name is stored. Setting a blank value clears the stored name.
    /// If the frame exists, the setter configures and registers it again under the resolved name.
    /// </remarks>
    public string? HostName
    {
        get
        {
            UseWindowName();
            return _navigationHostName ?? Name;
        }

        set
        {
            _navigationHostName = string.IsNullOrWhiteSpace(value) ? null : value;
            _isHostNameGenerated = false;
            if (NavigationFrame is not { } host)
            {
                return;
            }

            ConfigureNavigationHost(host, nameof(NavigationWindow));
        }
    }

    /// <summary>Gets or sets a value indicating whether back navigation is enabled.</summary>
    /// <value>
    ///   <c>true</c> if back navigation is enabled; otherwise, <c>false</c> or <see langword="null"/>. The default is <c>true</c>.
    /// </value>
    /// <remarks>The navigation frame follows this value.</remarks>
    public bool? NavigateBackIsEnabled
    {
        get => GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets or sets the view model exposed to XAML and strongly typed navigation windows.</summary>
    public object? ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <summary>Gets the navigation frame, which is the host that shows the routed views.</summary>
    /// <value>
    /// The navigation frame, or <see langword="null"/> before the window finishes initialization.
    /// </value>
    public ViewModelRoutedViewHost? NavigationFrame
    {
        get => GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }

    /// <inheritdoc/>
    string? ISetNavigation.Name => HostName;

    /// <inheritdoc/>
    string? IUseNavigation.Name => HostName;

    /// <summary>Creates the navigation frame when the window finishes initialization, and registers it as the main navigation host.</summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        var hostName = ResolveNavigationHostName(nameof(NavigationWindow));
        var navigateBackIsEnabled = NavigateBackIsEnabled;
        _navigationHostName = hostName;
        NavigationFrame = new()
        {
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            HostName = hostName,
            NavigateBackIsEnabled = navigateBackIsEnabled,
        };
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        // Avalonia initializes a window in its constructor, so the frame exists before the window's properties are set.
        if (change.Property != NavigateBackIsEnabledProperty || NavigationFrame is not { } frame)
        {
            return;
        }

        frame.NavigateBackIsEnabled = NavigateBackIsEnabled;
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UseWindowName();
    }

    /// <summary>Puts the navigation frame into the empty <c>PART_ContentPresenter</c> presenter, then registers the presenter.</summary>
    /// <param name="presenter">The content presenter to register.</param>
    /// <returns><c>false</c> if <paramref name="presenter"/> is <see langword="null"/>; otherwise, the result of the base registration.</returns>
    protected override bool RegisterContentPresenter(ContentPresenter presenter)
    {
        if (presenter is null)
        {
            return false;
        }

        if (presenter.Name == "PART_ContentPresenter" && presenter.Content is null)
        {
            presenter.Content = NavigationFrame;
        }

        return base.RegisterContentPresenter(presenter);
    }

    /// <inheritdoc/>
    protected override void OnClosed(EventArgs e)
    {
        NavigationFrame?.Dispose();
        base.OnClosed(e);
    }

    /// <summary>Replaces a generated host name with the window name, once the window has one.</summary>
    /// <remarks>Avalonia does not report a change of <see cref="StyledElement.Name"/>, so this runs when the name is needed.</remarks>
    private void UseWindowName()
    {
        if (!_isHostNameGenerated || string.IsNullOrWhiteSpace(Name))
        {
            return;
        }

        HostName = Name;
    }

    /// <summary>Gives the host its name and registers it as the main navigation host of this window.</summary>
    /// <param name="host">The navigation host.</param>
    /// <param name="fallbackPrefix">The fallback host-name prefix.</param>
    private void ConfigureNavigationHost(ViewModelRoutedViewHost host, string fallbackPrefix)
    {
        var hostName = ResolveNavigationHostName(fallbackPrefix);
        _navigationHostName = hostName;
        host.HostName = hostName;

        if (string.IsNullOrWhiteSpace(host.Name))
        {
            host.Name = hostName;
        }

        this.SetMainNavigationHost(host);
    }

    /// <summary>Returns the stored host name, else the window name, else a generated name that is unique to this instance.</summary>
    /// <param name="fallbackPrefix">The fallback host-name prefix.</param>
    /// <returns>The resolved host name.</returns>
    private string ResolveNavigationHostName(string fallbackPrefix)
    {
        if (!string.IsNullOrWhiteSpace(_navigationHostName))
        {
            return _navigationHostName!;
        }

        _isHostNameGenerated = string.IsNullOrWhiteSpace(Name);
        return _isHostNameGenerated
            ? $"__crisscross_navhost_{fallbackPrefix}_{RuntimeHelpers.GetHashCode(this):X8}"
            : Name!;
    }
}

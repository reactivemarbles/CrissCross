// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Layout;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>Hosts Avalonia navigation content in a user control.</summary>
/// <remarks>
/// The control creates a <see cref="ViewModelRoutedViewHost"/>, called the navigation frame, when it finishes initialization.
/// The frame appears in the template content presenter named <c>PART_ContentPresenter</c> if that presenter has no content.
/// A host name identifies the frame for navigation. It comes from the control name, or is generated when the control has no name.
/// </remarks>
/// <seealso cref="UserControl" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[System.Diagnostics.DebuggerDisplay("NavigationUserControl: {CanNavigateBack}")]
public class NavigationUserControl : UserControl, ISetNavigation, IUseNavigation, IActivatableView
{
    /// <summary>Identifies the XAML-addressable view-model property shared by all navigation control types.</summary>
    public static readonly StyledProperty<object?> ViewModelProperty =
        AvaloniaProperty.Register<NavigationUserControl, object?>(nameof(ViewModel));

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> styled property. The default is <see langword="true"/>.</summary>
    public static readonly StyledProperty<bool?> NavigateBackIsEnabledProperty = AvaloniaProperty.Register<
        NavigationUserControl,
        bool?
    >(nameof(NavigateBackIsEnabled), defaultValue: true);

    /// <summary>Identifies the <see cref="NavigationFrame"/> styled property.</summary>
    public static readonly StyledProperty<ViewModelRoutedViewHost?> NavigationFrameProperty = AvaloniaProperty.Register<
        NavigationUserControl,
        ViewModelRoutedViewHost?
    >(nameof(NavigationFrame));

    /// <summary>The resolved navigation host name, or <see langword="null"/> before it is resolved.</summary>
    private string? _navigationHostName;

    /// <summary>Initializes static members of the <see cref="NavigationUserControl"/> class.</summary>
    static NavigationUserControl() =>
        _ = NavigationFrameProperty.Changed.Subscribe(
            static (e) =>
            {
                if (
                    e.Sender is not NavigationUserControl navigationWindow
                    || e.NewValue.Value is not ViewModelRoutedViewHost host)
                {
                    return;
                }

                navigationWindow.ConfigureNavigationHost(host, nameof(NavigationUserControl));
            });

    /// <summary>Gets a stream that reports whether the navigation frame can go back.</summary>
    /// <value>
    /// The stream from the navigation frame, or <see langword="null"/> before the frame is created.
    /// </value>
    public IObservable<bool?>? CanNavigateBack => NavigationFrame?.CanNavigateBackObservable;

    /// <summary>Gets or sets a value indicating whether back navigation is enabled.</summary>
    /// <remarks>The navigation frame copies this value when it is created. Later changes here are not passed to the frame by this control.</remarks>
    /// <value>
    ///   <c>true</c> if back navigation is enabled; otherwise, <c>false</c> or <see langword="null"/>. The default is <c>true</c>.
    /// </value>
    public bool? NavigateBackIsEnabled
    {
        get => GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets or sets the view model exposed to XAML and strongly typed navigation controls.</summary>
    public object? ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <summary>Gets the navigation frame, which is the host that shows the routed views.</summary>
    /// <value>
    /// The navigation frame, or <see langword="null"/> before the control finishes initialization.
    /// </value>
    public ViewModelRoutedViewHost? NavigationFrame
    {
        get => GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }

    /// <inheritdoc/>
    string? ISetNavigation.Name => _navigationHostName ?? Name;

    /// <inheritdoc/>
    string? IUseNavigation.Name => _navigationHostName ?? Name;

    /// <summary>Creates the navigation frame when the control finishes initialization, and registers it as the main navigation host.</summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        var hostName = ResolveNavigationHostName(nameof(NavigationUserControl));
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

    /// <summary>Gives the host its name and registers it as the main navigation host of this control.</summary>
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

    /// <summary>Returns the stored host name, else the control name, else a generated name that is unique to this instance.</summary>
    /// <param name="fallbackPrefix">The fallback host-name prefix.</param>
    /// <returns>The resolved host name.</returns>
    private string ResolveNavigationHostName(string fallbackPrefix)
    {
        if (!string.IsNullOrWhiteSpace(_navigationHostName))
        {
            return _navigationHostName!;
        }

        return !string.IsNullOrWhiteSpace(Name)
            ? Name!
            : $"__crisscross_navhost_{fallbackPrefix}_{RuntimeHelpers.GetHashCode(this):X8}";
    }
}

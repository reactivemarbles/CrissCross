// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Windows;
using ReactiveUI;

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>Displays views selected through a routed navigation host.</summary>
/// <seealso cref="Window" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[System.Diagnostics.DebuggerDisplay("NavigationWindow: {CanNavigateBack}")]
public class NavigationWindow : Window, ISetNavigation, IUseNavigation, IActivatableView
{
    /// <summary>The navigate back is enabled property.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(NavigationWindow),
        new(true));

    /// <summary>The navigation frame property.</summary>
    public static readonly DependencyProperty NavigationFrameProperty = DependencyProperty.Register(
        nameof(NavigationFrame),
        typeof(ViewModelRoutedViewHost),
        typeof(NavigationWindow));

    /// <summary>The transition property.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(TransitionType),
        typeof(NavigationWindow),
        new(TransitionType.Fade));

    /// <summary>Holds the explicit or generated name of the routed navigation host.</summary>
    private string? _navigationHostName;

    /// <summary>Initializes a new instance of the <see cref="NavigationWindow"/> class.</summary>
    public NavigationWindow() => DefaultStyleKey = typeof(NavigationWindow);

    /// <summary>Gets an observable that reports whether the route history has a previous view.</summary>
    /// <remarks>Access this property after the window template has created the navigation host.</remarks>
    public IObservable<bool?> CanNavigateBack => NavigationFrame.CanNavigateBackObservable;

    /// <summary>Gets or sets the stable name used to route requests to this window's navigation host.</summary>
    /// <remarks>If no name is set, the host uses the window's name or generates one when the template is applied.</remarks>
    public string? HostName
    {
        get => _navigationHostName ?? Name;
        set
        {
            _navigationHostName = string.IsNullOrWhiteSpace(value) ? null : value;
            if (NavigationFrame is null)
            {
                return;
            }

            ConfigureNavigationHost(NavigationFrame);
        }
    }

    /// <summary>Gets or sets a value indicating whether the window permits backward navigation.</summary>
    /// <value>
    /// The desired setting. The default is true.
    /// </value>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets the routed view host supplied by the window template.</summary>
    public ViewModelRoutedViewHost NavigationFrame
    {
        get => (ViewModelRoutedViewHost)GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }

    /// <summary>Gets or sets the view transition, which defaults to a fade.</summary>
    public TransitionType Transition
    {
        get => (TransitionType)GetValue(TransitionProperty);
        set => SetValue(TransitionProperty, value);
    }

    /// <inheritdoc/>
    string? ISetNavigation.Name => HostName;

    /// <inheritdoc/>
    string? IUseNavigation.Name => HostName;

    /// <summary>Finds and registers the routed view host when WPF applies the window template.</summary>
    /// <exception cref="InvalidOperationException">The template does not define a <see cref="ViewModelRoutedViewHost"/> named NavigationFrame.</exception>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        NavigationFrame =
            (Template.FindName(nameof(NavigationFrame), this) as ViewModelRoutedViewHost)
            ?? throw new InvalidOperationException(
                $"{$"{nameof(NavigationFrame)} as a {nameof(ViewModelRoutedViewHost)} "}is missing from the Style template.");

        ConfigureNavigationHost(NavigationFrame);
    }

    /// <inheritdoc/>
    protected override void OnClosed(EventArgs e)
    {
        NavigationFrame?.Dispose();
        base.OnClosed(e);
    }

    /// <summary>Assigns a stable route name to the host and registers it as this window's main navigation host.</summary>
    /// <param name="host">The routed view host to configure.</param>
    private void ConfigureNavigationHost(ViewModelRoutedViewHost host)
    {
        var hostName = ResolveNavigationHostName();
        _navigationHostName = hostName;
        host.HostName = hostName;

        if (string.IsNullOrWhiteSpace(host.Name))
        {
            host.Name = hostName;
        }

        this.SetMainNavigationHost(host);
    }

    /// <summary>Chooses the name for routing requests to this window.</summary>
    /// <returns>The configured host name, the window name, or a generated fallback, in that order.</returns>
    private string ResolveNavigationHostName()
    {
        if (!string.IsNullOrWhiteSpace(_navigationHostName))
        {
            return _navigationHostName!;
        }

        return !string.IsNullOrWhiteSpace(Name)
            ? Name
            : $"__crisscross_navhost_{nameof(NavigationWindow)}_{RuntimeHelpers.GetHashCode(this):X8}";
    }
}

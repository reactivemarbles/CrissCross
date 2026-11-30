// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using ReactiveUI;

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Hosts a navigation region that selects views by view model.</summary>
/// <seealso cref="UserControl" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#if NET6_0_OR_GREATER
[System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763.0")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public class NavigationUserControl : UserControl, ISetNavigation, IUseNavigation, IActivatableView
{
    /// <summary>Property for <see cref="NavigateBackIsEnabled"/>.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(NavigationUserControl),
        new(true, OnNavigateBackIsEnabledChanged));

    /// <summary>Property for <see cref="NavigationFrame"/>.</summary>
    public static readonly DependencyProperty NavigationFrameProperty = DependencyProperty.Register(
        nameof(NavigationFrame),
        typeof(ViewModelRoutedViewHost),
        typeof(NavigationUserControl));

    /// <summary>Property for <see cref="Transition"/>.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(TransitionType),
        typeof(NavigationUserControl),
        new(TransitionType.Fade, OnTransitionChanged));

    /// <summary>Initializes a new instance of the <see cref="NavigationUserControl"/> class.</summary>
    public NavigationUserControl() => Loaded += (_, _) => EnsureHost();

    /// <summary>Gets the stream that reports whether the host can navigate back. Read this property after the control loads.</summary>
    public IObservable<bool?> CanNavigateBack => NavigationFrame.CanNavigateBackObservable;

    /// <summary>Gets or sets the host's back navigation setting. The default is true.</summary>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets the host created when the control loads.</summary>
    public ViewModelRoutedViewHost NavigationFrame
    {
        get => (ViewModelRoutedViewHost)GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }

    /// <summary>Gets or sets the transition used when switching views. The default is a fade.</summary>
    public TransitionType Transition
    {
        get => (TransitionType)GetValue(TransitionProperty);
        set => SetValue(TransitionProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Passes a change to the back navigation setting to the host once it exists.</summary>
    /// <param name="d">The control whose setting changed.</param>
    /// <param name="e">The property change containing the new setting, which may be null.</param>
    private static void OnNavigateBackIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationUserControl nuc || nuc.NavigationFrame is null)
        {
            return;
        }

        nuc.NavigationFrame.NavigateBackIsEnabled = (bool?)e.NewValue;
    }

    /// <summary>Passes a change to the transition to the host once it exists.</summary>
    /// <param name="d">The control whose transition changed.</param>
    /// <param name="e">The property change containing the new transition.</param>
    private static void OnTransitionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationUserControl nuc || nuc.NavigationFrame is null)
        {
            return;
        }

        nuc.NavigationFrame.Transition = (TransitionType)e.NewValue;
    }

    /// <summary>Creates the host if needed, uses it as content if the slot is empty, and registers it as the main host.</summary>
    private void EnsureHost()
    {
        var navigateBackIsEnabled = NavigateBackIsEnabled;
        var transition = Transition;

        NavigationFrame ??= new ViewModelRoutedViewHost
        {
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch,
            HostName = Name,
            NavigateBackIsEnabled = navigateBackIsEnabled,
            Transition = transition,
        };

        // Adopt as content if none set by the consumer
        Content ??= NavigationFrame;

        this.SetMainNavigationHost(NavigationFrame);
    }
}

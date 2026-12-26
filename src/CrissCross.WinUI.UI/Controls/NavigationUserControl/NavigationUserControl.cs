// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Animations;
#else
using CrissCross.WinUI.UI.Animations;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Hosts a navigation region that selects views by view model.</summary>
/// <seealso cref="UserControl" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[DebuggerDisplay("NavigationUserControl: {CanNavigateBack}")]
public partial class NavigationUserControl : UserControl, ISetNavigation, IUseNavigation, IActivatableView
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
        typeof(NavigationUserControl),
        new(null));

    /// <summary>Property for <see cref="Transition"/>.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(TransitionType),
        typeof(NavigationUserControl),
        new(TransitionType.Fade));

    /// <summary>The length of the animation that shows a view, in milliseconds.</summary>
    private const double TransitionMilliseconds = 300D;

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

    /// <summary>Gets or sets the transition used when switching views. The default is a fade. A view with <see cref="DisableAnimationAttribute"/> appears at once.</summary>
    public TransitionType Transition
    {
        get => (TransitionType)GetValue(TransitionProperty);
        set => SetValue(TransitionProperty, value);
    }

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

    /// <summary>Animates the view that the host has just shown.</summary>
    /// <param name="host">The host whose content changed.</param>
    private void AnimateView(ViewModelRoutedViewHost host)
    {
        if (host.Content is not UIElement view || Attribute.IsDefined(view.GetType(), typeof(DisableAnimationAttribute)))
        {
            return;
        }

        var entrance = ViewEntrance.Create(Transition, host.ActualWidth, host.ActualHeight);
        EntranceStoryboard.Begin(
            view,
            entrance.OffsetX,
            entrance.OffsetY,
            entrance.Fades,
            TimeSpan.FromMilliseconds(TransitionMilliseconds),
            entrance.Bounces ? new BounceEase { EasingMode = EasingMode.EaseOut } : new CubicEase { EasingMode = EasingMode.EaseOut });
    }

    /// <summary>Creates the host if needed, uses it as content if the slot is empty, and registers it as the main host.</summary>
    private void EnsureHost()
    {
        NavigationFrame ??= CreateHost();

        // Use the host as content if the consumer set none.
        Content ??= NavigationFrame;

        this.SetMainNavigationHost(NavigationFrame);
    }

    /// <summary>Creates the host with the settings of this control.</summary>
    /// <returns>The host.</returns>
    private ViewModelRoutedViewHost CreateHost()
    {
        var host = new ViewModelRoutedViewHost
        {
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch,
            HostName = Name,
            NavigateBackIsEnabled = NavigateBackIsEnabled,
        };

        // The control animates each view itself, so the transitions of the host would play twice.
        host.NavigationTransitions?.Clear();
        _ = host.RegisterPropertyChangedCallback(ContentControl.ContentProperty, (_, _) => AnimateView(host));
        return host;
    }
}

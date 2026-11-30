// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Animations;
#else
using CrissCross.WPF.UI.Animations;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays the active page and manages transitions and navigation notifications.</summary>
/// <seealso cref="Frame" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class NavigationViewContentPresenter : Frame
{
    /// <summary>Property for <see cref="TransitionDuration"/>.</summary>
    public static readonly DependencyProperty TransitionDurationProperty = DependencyProperty.Register(
        nameof(TransitionDuration),
        typeof(int),
        typeof(NavigationViewContentPresenter),
        new FrameworkPropertyMetadata(200));

    /// <summary>Property for <see cref="Transition"/>.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(Transition),
        typeof(NavigationViewContentPresenter),
        new FrameworkPropertyMetadata(Transition.FadeInWithSlide));

    /// <summary>Property for <see cref="IsDynamicScrollViewerEnabled"/>.</summary>
    public static readonly DependencyProperty IsDynamicScrollViewerEnabledProperty = DependencyProperty.Register(
        nameof(IsDynamicScrollViewerEnabled),
        typeof(bool),
        typeof(NavigationViewContentPresenter),
        new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure));

    /// <summary>Initializes static members of the <see cref="NavigationViewContentPresenter"/> class.</summary>
    /// <remarks>Hides the frame's built-in navigation controls, uses the parent's journal and sandboxes external content.</remarks>
    static NavigationViewContentPresenter()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(NavigationViewContentPresenter),
            new FrameworkPropertyMetadata(typeof(NavigationViewContentPresenter)));

        NavigationUIVisibilityProperty.OverrideMetadata(
            typeof(NavigationViewContentPresenter),
            new FrameworkPropertyMetadata(NavigationUIVisibility.Hidden));

        SandboxExternalContentProperty.OverrideMetadata(
            typeof(NavigationViewContentPresenter),
            new FrameworkPropertyMetadata(true));

        JournalOwnershipProperty.OverrideMetadata(
            typeof(NavigationViewContentPresenter),
            new FrameworkPropertyMetadata(JournalOwnership.UsesParentJournal));

        ScrollViewer.CanContentScrollProperty.OverrideMetadata(typeof(Page), new FrameworkPropertyMetadata(true));
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationViewContentPresenter"/> class.</summary>
    public NavigationViewContentPresenter()
    {
        Navigating += static (sender, eventArgs) =>
        {
            if (eventArgs?.Content is null)
            {
                return;
            }

            ((NavigationViewContentPresenter)sender).OnNavigating(eventArgs);
        };

        Navigated += static (sender, eventArgs) =>
        {
            var self = (NavigationViewContentPresenter)sender;

            if (eventArgs.Content is null)
            {
                return;
            }

            self.OnNavigated(eventArgs);
        };
    }

    /// <summary>Gets or sets the transition duration in milliseconds.</summary>
    /// <value>The duration. The default is 200. Values below 1 skip the transition.</value>
    [Bindable(true)]
    [Category("Appearance")]
    public int TransitionDuration
    {
        get => (int)GetValue(TransitionDurationProperty);
        set => SetValue(TransitionDurationProperty, value);
    }

    /// <summary>Gets or sets the animation applied to the new page. The default fades in and slides.</summary>
    public Transition Transition
    {
        get => (Transition)GetValue(TransitionProperty);
        set => SetValue(TransitionProperty, value);
    }

    /// <summary>Gets a value indicating whether the current page allows content scrolling.</summary>
    public bool IsDynamicScrollViewerEnabled
    {
        get => (bool)GetValue(IsDynamicScrollViewerEnabledProperty);
        protected set => SetValue(IsDynamicScrollViewerEnabledProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Registers a handler that notifies the current page when the presenter unloads.</summary>
    /// <param name="e">The initialization event data.</param>
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        // I didn't understand something, but why is it necessary?
        Unloaded += static (sender, _) =>
        {
            if (sender is not NavigationViewContentPresenter navigator)
            {
                return;
            }

            NotifyContentAboutNavigatingFrom(navigator.Content);
        };
    }

    /// <summary>Marks either side mouse button as handled before calling the frame's mouse handler.</summary>
    /// <param name="e">The mouse event identifying the pressed button.</param>
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        if (e?.ChangedButton is MouseButton.XButton1 or MouseButton.XButton2)
        {
            e.Handled = true;
        }

        base.OnMouseDown(e);
    }

    /// <summary>Notifies the incoming page, then the current page, when the frame begins navigating.</summary>
    /// <param name="eventArgs">The new content and the navigator handling the request.</param>
    protected virtual void OnNavigating(System.Windows.Navigation.NavigatingCancelEventArgs eventArgs)
    {
        NotifyContentAboutNavigatingTo(eventArgs?.Content);

        if (eventArgs?.Navigator is not NavigationViewContentPresenter navigator)
        {
            return;
        }

        NotifyContentAboutNavigatingFrom(navigator.Content);
    }

    /// <summary>Applies the page transition and reads the new page's content scrolling setting.</summary>
    /// <param name="eventArgs">The navigation data containing the new page.</param>
    protected virtual void OnNavigated(NavigationEventArgs eventArgs)
    {
        ApplyTransitionEffectToNavigatedPage(eventArgs?.Content);

        if (eventArgs?.Content is not DependencyObject dependencyObject)
        {
            return;
        }

        IsDynamicScrollViewerEnabled = ScrollViewer.GetCanContentScroll(dependencyObject);
    }

    /// <summary>Notifies the incoming content, view model and data context when each supports navigation events.</summary>
    /// <param name="content">The page being opened. Null sends no notification.</param>
    private static void NotifyContentAboutNavigatingTo(object? content)
    {
        if (content is INavigationAware navigationAwareNavigationContent)
        {
            navigationAwareNavigationContent.OnNavigatedTo();
        }

        if (content is INavigableView<object> { ViewModel: INavigationAware navigationAwareNavigableViewViewModel })
        {
            navigationAwareNavigableViewViewModel.OnNavigatedTo();
        }

        if (content is not FrameworkElement { DataContext: INavigationAware navigationAwareCurrentContent })
        {
            return;
        }

        navigationAwareCurrentContent.OnNavigatedTo();
    }

    /// <summary>Notifies the outgoing content, view model and data context when each supports navigation events.</summary>
    /// <param name="content">The page being left.</param>
    private static void NotifyContentAboutNavigatingFrom(object content)
    {
        if (content is INavigationAware navigationAwareNavigationContent)
        {
            navigationAwareNavigationContent.OnNavigatedFrom();
        }

        if (content is INavigableView<object> { ViewModel: INavigationAware navigationAwareNavigableViewViewModel })
        {
            navigationAwareNavigableViewViewModel.OnNavigatedFrom();
        }

        if (content is not FrameworkElement { DataContext: INavigationAware navigationAwareCurrentContent })
        {
            return;
        }

        navigationAwareCurrentContent.OnNavigatedFrom();
    }

    /// <summary>Starts the configured transition if the new page exists and the duration is at least one millisecond.</summary>
    /// <param name="content">The page to animate, or null to skip the transition.</param>
    private void ApplyTransitionEffectToNavigatedPage(object? content)
    {
        if (content is null || TransitionDuration < 1)
        {
            return;
        }

        _ = TransitionAnimationProvider.ApplyTransition(content, Transition, TransitionDuration);
    }
}

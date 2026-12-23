// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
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

/// <summary>Displays the active page and manages transitions and navigation notifications.</summary>
/// <seealso cref="Microsoft.UI.Xaml.Controls.Frame" />
[DebuggerDisplay("NavigationViewContentPresenter: {Content}")]
[TemplateVisualState(GroupName = "ScrollStates", Name = ScrollEnabledState)]
[TemplateVisualState(GroupName = "ScrollStates", Name = ScrollDisabledState)]
public partial class NavigationViewContentPresenter : Frame
{
    /// <summary>Property for <see cref="TransitionDuration"/>.</summary>
    public static readonly DependencyProperty TransitionDurationProperty = DependencyProperty.Register(
        nameof(TransitionDuration),
        typeof(int),
        typeof(NavigationViewContentPresenter),
        new(200));

    /// <summary>Property for <see cref="Transition"/>.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(Transition),
        typeof(NavigationViewContentPresenter),
        new(Transition.FadeInWithSlide));

    /// <summary>Property for <see cref="IsDynamicScrollViewerEnabled"/>.</summary>
    public static readonly DependencyProperty IsDynamicScrollViewerEnabledProperty = DependencyProperty.Register(
        nameof(IsDynamicScrollViewerEnabled),
        typeof(bool),
        typeof(NavigationViewContentPresenter),
        new(true, static (d, _) => ((NavigationViewContentPresenter)d).UpdateScrollState()));

    /// <summary>The state in which the page scrolls when it is larger than the frame.</summary>
    private const string ScrollEnabledState = "ScrollEnabled";

    /// <summary>The state in which the page gets the size of the frame.</summary>
    private const string ScrollDisabledState = "ScrollDisabled";

    /// <summary>The page that a native navigation replaces.</summary>
    private object? _previousContent;

    /// <summary>Initializes a new instance of the <see cref="NavigationViewContentPresenter"/> class.</summary>
    public NavigationViewContentPresenter()
    {
        DefaultStyleKey = typeof(NavigationViewContentPresenter);

        // The parent view keeps the journal, so the frame only reports what a direct call to it opened.
        Navigating += static (sender, _) =>
        {
            var self = (NavigationViewContentPresenter)sender;
            self._previousContent = self.Content;
        };
        Navigated += static (sender, e) => ((NavigationViewContentPresenter)sender).OnFrameNavigated(e.Content);

        Unloaded += UnloadedEvents.Create<NavigationViewContentPresenter>(static presenter => Notify(presenter.Content, static target => target.OnNavigatedFrom()));
    }

    /// <summary>Occurs before the frame shows another page. Handlers can cancel the change.</summary>
    public event EventHandler<NavigatingCancelEventArgs>? PageNavigating;

    /// <summary>Occurs after the frame shows another page.</summary>
    public event EventHandler<NavigatedEventArgs>? PageNavigated;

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

    /// <summary>Shows a page or another element.</summary>
    /// <param name="content">The page, or null to clear the frame.</param>
    /// <returns>True if the frame shows the page; false if a handler cancelled the change.</returns>
    public bool ShowPage(object? content)
    {
        if (content is null)
        {
            Content = null;
            return true;
        }

        var eventArgs = new NavigatingCancelEventArgs { Page = content };
        OnNavigating(eventArgs);
        if (eventArgs.Cancel)
        {
            return false;
        }

        Content = content;
        OnNavigated(new() { Page = content });
        return true;
    }

    /// <summary>Shows a page that another template released, without a transition or notifications.</summary>
    /// <param name="content">The page.</param>
    internal void Restore(object content)
    {
        IsDynamicScrollViewerEnabled = CanScroll(content);
        Content = content;
    }

    /// <summary>Removes the page without notifying it.</summary>
    /// <returns>The page, or null if the frame is empty.</returns>
    internal object? Release()
    {
        var content = Content;
        Content = null;
        return content;
    }

    /// <summary>Selects the scroll state of a new template.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateScrollState();
    }

    /// <summary>Raises <see cref="PageNavigating"/>, then notifies the incoming page and the current page.</summary>
    /// <param name="eventArgs">The new page. A handler can cancel the change.</param>
    protected virtual void OnNavigating(NavigatingCancelEventArgs eventArgs)
    {
        ArgumentExceptionHelper.ThrowIfNull(eventArgs);
        PageNavigating?.Invoke(this, eventArgs);
        if (eventArgs.Cancel)
        {
            return;
        }

        Notify(eventArgs.Page, static target => target.OnNavigatedTo());
        Notify(Content, static target => target.OnNavigatedFrom());
    }

    /// <summary>Applies the page transition, reads the page's scroll setting and raises <see cref="PageNavigated"/>.</summary>
    /// <param name="eventArgs">The new page.</param>
    protected virtual void OnNavigated(NavigatedEventArgs eventArgs)
    {
        ArgumentExceptionHelper.ThrowIfNull(eventArgs);
        ApplyTransitionEffectToNavigatedPage(eventArgs.Page);
        IsDynamicScrollViewerEnabled = CanScroll(eventArgs.Page);
        PageNavigated?.Invoke(this, eventArgs);
    }

    /// <summary>Checks whether the frame scrolls a page.</summary>
    /// <param name="content">The page.</param>
    /// <returns>
    /// The page's own <c>ScrollViewer.VerticalScrollMode</c> setting. Without one, pages scroll and other elements do not.
    /// </returns>
    private static bool CanScroll(object content)
    {
        if (content is not FrameworkElement element)
        {
            return false;
        }

        return element.ReadLocalValue(ScrollViewer.VerticalScrollModeProperty) == DependencyProperty.UnsetValue
            ? element is Microsoft.UI.Xaml.Controls.Page
            : ScrollViewer.GetVerticalScrollMode(element) != ScrollMode.Disabled;
    }

    /// <summary>Notifies a page, its view model and its data context once each, when they follow navigation.</summary>
    /// <param name="content">The page being opened or left. Null sends no notification.</param>
    /// <param name="notify">The notification.</param>
    private static void Notify(object? content, Action<INavigationAware> notify)
    {
        var viewModel = (content as INavigableView<object>)?.ViewModel;
        var dataContext = (content as FrameworkElement)?.DataContext;
        if (content is INavigationAware page)
        {
            notify(page);
        }

        if (viewModel is INavigationAware awareViewModel && !ReferenceEquals(viewModel, content))
        {
            notify(awareViewModel);
        }

        if (dataContext is INavigationAware awareContext
            && !ReferenceEquals(dataContext, content)
            && !ReferenceEquals(dataContext, viewModel))
        {
            notify(awareContext);
        }
    }

    /// <summary>Handles a page that was opened by its type on the frame itself.</summary>
    /// <param name="content">The new page.</param>
    private void OnFrameNavigated(object? content)
    {
        var previousContent = _previousContent;
        _previousContent = null;
        BackStack.Clear();
        if (content is null)
        {
            return;
        }

        Notify(content, static target => target.OnNavigatedTo());
        Notify(previousContent, static target => target.OnNavigatedFrom());
        OnNavigated(new() { Page = content });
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

    /// <summary>Lets the page scroll or gives it the size of the frame.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateScrollState() =>
        _ = VisualStateManager.GoToState(this, IsDynamicScrollViewerEnabled ? ScrollEnabledState : ScrollDisabledState, false);
}

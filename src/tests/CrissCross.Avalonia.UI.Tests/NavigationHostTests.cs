// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Splat;
using TextBlock = Avalonia.Controls.TextBlock;
using Window = Avalonia.Controls.Window;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using CrissCross.Reactive.Avalonia.UI.Controls;
using ReactiveUI.Binding.Reactive;
using NavigationType = CrissCross.Reactive.NavigationType;
#else
using CrissCross.Avalonia;
using CrissCross.Avalonia.UI.Controls;
using ReactiveUI;
using ReactiveUI.Binding;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks navigation windows, routed hosts and content transitions.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class NavigationHostTests
{
    /// <summary>The name given to a host.</summary>
    private const string HostName = "window-host";

    /// <summary>The number of views shown by two requests.</summary>
    private const int TwoViews = 2;

    /// <summary>The longest time to wait for a transition to finish.</summary>
    private static readonly TimeSpan TransitionTimeout = TimeSpan.FromSeconds(10);

    /// <summary>Checks the newest content is the one left showing when content changes quickly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QuickContentChanges_ShowTheNewestContent()
    {
        var initial = new TextBlock { Text = "Initial content" };
        var latest = new TextBlock { Text = "Latest content" };
        var control = new ReactiveTransitioningContentControl { Content = initial };
        var window = new Window { Content = control };
        try
        {
            window.Show();
            window.UpdateLayout();
            await Assert.That(TopLevel.GetTopLevel(initial)).IsSameReferenceAs(window);
            control.Content = new TextBlock { Text = "Intermediate content" };
            control.Content = latest;
            await Assert.That(() => TopLevel.GetTopLevel(initial)).WaitsFor(static level => level.IsNull(), TransitionTimeout);
            window.UpdateLayout();
            await Assert.That(TopLevel.GetTopLevel(latest)).IsSameReferenceAs(window);
            await Assert.That(latest.IsEffectivelyVisible).IsTrue();
            control.Content = new TextBlock { Text = "Replaced while closing" };
        }
        finally
        {
            control.Dispose();
            window.Close();
        }

        await Assert.That(control.IsDisposed).IsTrue();
    }

    /// <summary>Checks a control that is not in a window still takes new content until it is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentOutsideAWindow_CanBeChanged()
    {
        var control = new ReactiveTransitioningContentControl { Content = "before" };
        control.Content = "after";
        await Assert.That(control.Content).IsEqualTo("after");
        await Assert.That(control.IsDisposed).IsFalse();
        control.Dispose();
        await Assert.That(control.IsDisposed).IsTrue();
    }

    /// <summary>Checks a window gives its frame the host name and settings it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamedWindow_ConfiguresItsFrame()
    {
        var window = new TestNavigationWindow { HostName = HostName, NavigateBackIsEnabled = false };
        window.InitializeForTest();
        await Assert.That(window.NavigationFrame?.HostName).IsEqualTo(HostName);
        await Assert.That(window.NavigationFrame?.Name).IsEqualTo(HostName);
        await Assert.That(window.NavigationFrame!.NavigateBackIsEnabled).IsFalse();
    }

    /// <summary>Checks a window without a name gets one of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnnamedWindow_GetsAHostName()
    {
        var window = new TestNavigationWindow();
        window.InitializeForTest();
        var hostName = ((IUseNavigation)window).Name;
        await Assert.That(hostName!).StartsWith("__crisscross_navhost_NavigationWindow_", StringComparison.Ordinal);
        await Assert.That(window.NavigationFrame?.HostName).IsEqualTo(hostName);
    }

    /// <summary>Checks closing one of two windows whose frames share a visual name leaves the other registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClosingOneWindow_LeavesTheOtherHostRegistered()
    {
        const string VisualName = "mainNavHost";
        const string FirstHost = "mainNavHost-first";
        const string SecondHost = "mainNavHost-second";
        var first = CreateWindow(FirstHost, VisualName);
        var second = CreateWindow(SecondHost, VisualName);
        var previousScheduler = RxSchedulers.MainThreadScheduler;
        RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
        try
        {
            AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
            AppLocator.CurrentMutable.RegisterConstant(new PageViewModel());
            first.SetMainNavigationHost(first.NavigationFrame!);
            second.SetMainNavigationHost(second.NavigationFrame!);
            first.NavigateToView(new NavigationKeyRequest<PageViewModel>());
            second.CloseForTest();
            first.NavigateToView(new NavigationKeyRequest<PageViewModel>());
            first.CloseForTest();
            await Assert.That(first.NavigationFrame!.HostName).IsEqualTo(FirstHost);
            await Assert.That(second.NavigationFrame!.HostName).IsEqualTo(SecondHost);
            await Assert.That(first.NavigationFrame!.NavigationStack.Count).IsEqualTo(TwoViews);
            await Assert.That(second.NavigationFrame!.NavigationStack).IsEmpty();
        }
        finally
        {
            RxSchedulers.MainThreadScheduler = previousScheduler;
            AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
        }
    }

    /// <summary>Checks breadcrumbs follow the host: each view adds one, and going back or to an earlier view removes the later ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Breadcrumbs_FollowTheHost()
    {
        const string BreadcrumbHost = "breadcrumb-host";
        const string Title = "Details";
        var window = CreateWindow(BreadcrumbHost, BreadcrumbHost);
        var bar = new BreadcrumbBar();
        var previousScheduler = RxSchedulers.MainThreadScheduler;
        RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
        try
        {
            AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
            AppLocator.CurrentMutable.RegisterConstant(new PageViewModel());
            AppLocator.CurrentMutable.RegisterConstant(new DetailsViewModel());
            AppLocator.CurrentMutable.Register<IViewFor<PageViewModel>>(static () => new PageView());
            AppLocator.CurrentMutable.Register<IViewFor<DetailsViewModel>>(static () => new DetailsView());
            window.NavigationFrame!.ViewLocator = new DefaultViewLocator();
            window.SetMainNavigationHost(window.NavigationFrame!);
            await Assert.That(() => bar.NavigateTo(typeof(PageViewModel))).Throws<InvalidOperationException>();
            bar.SetupNavigation(BreadcrumbHost);

            bar.NavigateTo(typeof(PageViewModel));
            bar.NavigateTo(typeof(DetailsViewModel), null, null, Title);
            await Assert.That(GetTitles(bar)).IsEqualTo($"{nameof(PageViewModel)}/{Title}");
            await Assert.That(window.NavigationFrame!.NavigationStack.Count).IsEqualTo(TwoViews);
            await Assert.That(window.NavigationFrame!.Content).IsTypeOf<DetailsView>();

            await Assert.That(bar.NavigateBack()).IsTypeOf<PageViewModel>();
            await Assert.That(window.NavigationFrame!.Content).IsTypeOf<PageView>();
            await Assert.That(GetTitles(bar)).IsEqualTo(nameof(PageViewModel));

            bar.NavigateTo(typeof(DetailsViewModel), null, "parameter");
            bar.NavigateTo(typeof(PageViewModel), null);
            await Assert.That(GetTitles(bar)).IsEqualTo(nameof(PageViewModel));
        }
        finally
        {
            window.CloseForTest();
            RxSchedulers.MainThreadScheduler = previousScheduler;
            AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
            AppLocator.CurrentMutable.UnregisterAll<DetailsViewModel>();
            AppLocator.CurrentMutable.UnregisterAll<IViewFor<PageViewModel>>();
            AppLocator.CurrentMutable.UnregisterAll<IViewFor<DetailsViewModel>>();
        }
    }

    /// <summary>Checks a host that cannot go back keeps only the newest view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostWithoutBackNavigation_KeepsOnlyTheNewestView()
    {
        using var host = new ViewModelRoutedViewHost { HostName = HostName, NavigateBackIsEnabled = false };
        host.NavigationStack.Add(typeof(PageView));
        host.NavigationStack.Add(typeof(PageViewModel));
        host.Refresh();
        await Assert.That(host.NavigateBack()).IsNull();
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(host.CanNavigateBack).IsFalse();
        host.ClearHistory();
        await Assert.That(host.NavigationStack).IsEmpty();
    }

    /// <summary>Checks every way to ask for a view shows it, reports it, and starts a new history when asked to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Requests_ShowTheirView()
    {
        var previousScheduler = RxSchedulers.MainThreadScheduler;
        RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
        try
        {
            const string requestHost = "request-host";
            var window = CreateWindow(requestHost, requestHost);
            var host = window.NavigationFrame!;
            await Assert.That(host.RequiresSetup).IsTrue();
            window.SetMainNavigationHost(host);
            await Assert.That(host.HostName).IsEqualTo(requestHost);
            var first = new PageViewModel();
            var second = new PageViewModel();
            var view = new PageView();
            List<object?> shown = [];
            List<bool?> back = [];
            using var models = host.CurrentViewModel.Subscribe(shown.Add);
            using var changes = host.CanNavigateBackObservable.Subscribe(back.Add);

            host.Navigate(first, null, null);
            host.Navigate(new(second, view, null, null, NavigationType.New));
            await Assert.That(host.Content).IsSameReferenceAs(view);
            await Assert.That(host.NavigationStack.Count).IsEqualTo(TwoViews);
            await Assert.That(shown[^1]).IsSameReferenceAs(second);
            await Assert.That(back[^1]).IsTrue();

            host.NavigateAndReset(first, null, null);
            await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
            host.NavigateAndReset((IRxObject)second, null, null);
            await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
            host.NavigateAndReset(new(first, view, null, null, NavigationType.New));
            await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
            await Assert.That(shown[^1]).IsSameReferenceAs(first);
            await Assert.That(back[^1]).IsFalse();

            host.Dispose();
            host.Dispose();
            await Assert.That(host.IsDisposed).IsTrue();
        }
        finally
        {
            RxSchedulers.MainThreadScheduler = previousScheduler;
        }
    }

    /// <summary>Checks a host without any name cannot be used.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnnamedHost_IsRefused()
    {
        using var host = new ViewModelRoutedViewHost();
        await Assert.That(host.Setup).Throws<ArgumentException>();
        await Assert.That(() => host.Navigate(new PageViewModel(), null, null)).Throws<ArgumentException>();
    }

    /// <summary>Checks a host refuses a missing request without changing its history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingRequest_IsRefused()
    {
        using var host = new ViewModelRoutedViewHost { HostName = HostName };
        await Assert.That(() => host.Navigate((NavigationResolution)null!)).Throws<ArgumentNullException>();
        await Assert.That(() => host.NavigateAndReset((NavigationResolution)null!)).Throws<ArgumentNullException>();
        await Assert.That(host.NavigationStack).IsEmpty();
    }

    /// <summary>Joins the titles of the breadcrumbs.</summary>
    /// <param name="bar">The breadcrumb bar.</param>
    /// <returns>The titles, separated by slashes.</returns>
    private static string GetTitles(BreadcrumbBar bar)
    {
        var titles = new List<object?>();
        foreach (var item in bar.Items)
        {
            titles.Add(((BreadcrumbBarItem)item!).Content);
        }

        return string.Join('/', titles);
    }

    /// <summary>Creates a window whose frame has a visual name of its own.</summary>
    /// <param name="hostName">The host name.</param>
    /// <param name="visualName">The name of the frame.</param>
    /// <returns>The window.</returns>
    private static TestNavigationWindow CreateWindow(string hostName, string visualName)
    {
        var window = new TestNavigationWindow { HostName = hostName };
        window.InitializeForTest();
        var frame = window.NavigationFrame!;
        frame.Name = visualName;
        frame.HostName = visualName;
        frame.ViewLocator = new PageViewLocator();
        return window;
    }

    /// <summary>The view model navigated to.</summary>
    private sealed class PageViewModel : RxObject;

    /// <summary>A second view model to navigate to.</summary>
    private sealed class DetailsViewModel : RxObject;

    /// <summary>The view of <see cref="PageViewModel"/>.</summary>
    private sealed class PageView : Control, IViewFor<PageViewModel>
    {
        /// <summary>Gets or sets the view model.</summary>
        public PageViewModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (PageViewModel?)value;
        }
    }

    /// <summary>The view of <see cref="DetailsViewModel"/>.</summary>
    private sealed class DetailsView : Control, IViewFor<DetailsViewModel>
    {
        /// <summary>Gets or sets the view model.</summary>
        public DetailsViewModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (DetailsViewModel?)value;
        }
    }

    /// <summary>Finds a <see cref="PageView"/> for every view model.</summary>
    private sealed class PageViewLocator : IViewLocator
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IViewFor ResolveView<TViewModel>(TViewModel viewModel, string? contract)
            where TViewModel : class => (IViewFor<TViewModel>)(object)new PageView();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IViewFor? ResolveView(object? viewModel, string? contract) => new PageView();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IViewFor? ResolveViewUnsafe(object? viewModel, string? contract) => ResolveView(viewModel, contract);
    }

    /// <summary>Exposes the protected parts of a navigation window.</summary>
    private sealed class TestNavigationWindow : NavigationWindow
    {
        /// <summary>Initializes the window.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void InitializeForTest() => OnInitialized();

        /// <summary>Closes the window.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void CloseForTest() => OnClosed(EventArgs.Empty);
    }
}

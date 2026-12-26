// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Exercises navigation against real WinUI controls.</summary>
public sealed class NavigationHostTests
{
    /// <summary>The history size before a reset.</summary>
    private const int TwoEntries = 2;

    /// <summary>The bounded wait for native visual-tree loading.</summary>
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(10);

    /// <summary>Checks a loaded browser registers the routed overlay contained in its visual tree.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task WebView_LoadedOverlayRoutesAndRenames() => WinUiThread.Run(static async () =>
    {
        using var browser = new NavigationWebView { HostName = Guid.NewGuid().ToString() };
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        browser.Loaded += (sender, args) => loaded.TrySetResult();
        var window = new Window { Content = browser };
        try
        {
            window.Activate();
            window.AppWindow.Hide();
            await loaded.Task.WaitAsync(LoadTimeout);
            var visualRoot = (Grid)((ContentControl)browser).Content;
            await Assert.That(visualRoot.Children).Contains(browser.WebBrowser);
            await Assert.That(visualRoot.Children).Contains(browser.NavigationFrame);
            using var first = new TestViewModel();
            using var second = new TestViewModel();
            browser.NavigationFrame.Navigate(Resolve(first, new()));
            browser.NavigationFrame.Navigate(Resolve(second, new()));
            var oldName = browser.HostName;
            browser.HostName = Guid.NewGuid().ToString();
            var caller = new Registration(browser.HostName);
            await Assert.That(() => caller.NavigateBack(oldName)).Throws<KeyNotFoundException>();
            await Assert.That(caller.NavigateBack(browser.HostName)).IsSameReferenceAs(first);
        }
        finally
        {
            window.Close();
        }
    });

    /// <summary>Checks a browser that moves to another place in its window is not disposed.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task WebView_MovedInItsWindowKeepsItsRoute() => WinUiThread.Run(static async () =>
    {
        var routeName = Guid.NewGuid().ToString();
        using var browser = new NavigationWebView { HostName = routeName, AutoDispose = true };
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var unloaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        browser.Loaded += (_, _) => _ = loaded.TrySetResult();
        browser.Unloaded += (_, _) => _ = unloaded.TrySetResult();
        var panel = new Grid { Children = { browser } };
        var window = new Window { Content = panel };
        try
        {
            window.Activate();
            window.AppWindow.Hide();
            await loaded.Task.WaitAsync(LoadTimeout);
            using var first = new TestViewModel();
            using var second = new TestViewModel();
            browser.NavigationFrame.Navigate(Resolve(first, new()));
            browser.NavigationFrame.Navigate(Resolve(second, new()));

            // WinUI can raise the two events of a move in either order.
            var loadedAgain = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            browser.Loaded += (_, _) => _ = loadedAgain.TrySetResult();
            _ = panel.Children.Remove(browser);
            panel.Children.Add(browser);
            panel.UpdateLayout();
            await Task.WhenAll(loadedAgain.Task, unloaded.Task).WaitAsync(LoadTimeout);
            await WaitForQueue(panel);
            await Assert.That(new Registration(routeName).NavigateBack(routeName)).IsSameReferenceAs(first);
        }
        finally
        {
            window.Close();
        }
    });

    /// <summary>Checks a browser is disposed when it leaves the window together with its parent.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task WebView_RemovedWithItsParentIsDisposed() => WinUiThread.Run(static async () =>
    {
        var routeName = Guid.NewGuid().ToString();
        using var browser = new NavigationWebView { HostName = routeName, AutoDispose = true };
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var unloaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        browser.Loaded += (_, _) => _ = loaded.TrySetResult();
        browser.Unloaded += (_, _) => _ = unloaded.TrySetResult();
        var parent = new Grid { Children = { browser } };
        var panel = new Grid { Children = { parent } };
        var window = new Window { Content = panel };
        try
        {
            window.Activate();
            window.AppWindow.Hide();
            await loaded.Task.WaitAsync(LoadTimeout);
            using var model = new TestViewModel();
            browser.NavigationFrame.Navigate(Resolve(model, new()));
            _ = panel.Children.Remove(parent);
            await unloaded.Task.WaitAsync(LoadTimeout);
            await WaitForQueue(panel);
            await Assert.That(browser.NavigationFrame.Content).IsNull();
        }
        finally
        {
            window.Close();
        }
    });

    /// <summary>Checks a native window owns and unregisters its navigation host.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Window_DisposalUnregistersOwnedHost() => WinUiThread.Run(static async () =>
    {
        var routeName = Guid.NewGuid().ToString();
        var window = new NavigationWindow { HostName = routeName };
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        window.NavigationFrame.Navigate(Resolve(first, new()));
        window.NavigationFrame.Navigate(Resolve(second, new()));
        var caller = new Registration(routeName);
        await Assert.That(window.Content).IsSameReferenceAs(window.NavigationFrame);
        await Assert.That(caller.NavigateBack(routeName)).IsSameReferenceAs(first);
        window.Dispose();
        await Assert.That(window.NavigationFrame.Content).IsNull();
        await Assert.That(() => caller.NavigateBack(routeName)).Throws<InvalidOperationException>();
    });

    /// <summary>Checks a window whose close was canceled keeps navigating, and releases its host once it does close.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Window_CanceledCloseKeepsOwnedHost() => WinUiThread.Run(static async () =>
    {
        var routeName = Guid.NewGuid().ToString();
        using var window = new NavigationWindow { HostName = routeName };
        var staysOpen = true;
        window.Closed += (_, args) => args.Handled = staysOpen;
        var destroyed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        window.AppWindow.Destroying += (_, _) => _ = destroyed.TrySetResult();
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        window.NavigationFrame.Navigate(Resolve(first, new()));
        window.NavigationFrame.Navigate(Resolve(second, new()));
        var caller = new Registration(routeName);
        window.Activate();
        window.Close();
        await Assert.That(destroyed.Task.IsCompleted).IsFalse();
        await Assert.That(caller.NavigateBack(routeName)).IsSameReferenceAs(first);
        staysOpen = false;
        window.Close();
        await destroyed.Task.WaitAsync(LoadTimeout);
        await Assert.That(window.NavigationFrame.Content).IsNull();
        await Assert.That(() => caller.NavigateBack(routeName)).Throws<InvalidOperationException>();
    });

    /// <summary>Checks the native navigation pane tracks history, names, and enablement.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Shell_RegistersAndTracksBackAvailability() => WinUiThread.Run(static async () =>
    {
        using var shell = new NavigationShell { HostName = Guid.NewGuid().ToString() };
        shell.Setup();
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        shell.NavigationFrame.Navigate(Resolve(first, new()));
        shell.NavigationFrame.Navigate(Resolve(second, new()));

        await Assert.That(shell.Content).IsSameReferenceAs(shell.NavigationFrame);
        await Assert.That(shell.IsBackEnabled).IsTrue();
        shell.NavigateBackIsEnabled = false;
        await Assert.That(shell.IsBackEnabled).IsFalse();
        shell.NavigateBackIsEnabled = true;
        var originalName = shell.HostName;
        shell.HostName = Guid.NewGuid().ToString();
        var caller = new Registration(shell.HostName);
        await Assert.That(() => caller.NavigateBack(originalName)).Throws<KeyNotFoundException>();
        await Assert.That(caller.NavigateBack(shell.HostName)).IsSameReferenceAs(first);
        await Assert.That(shell.IsBackEnabled).IsFalse();
    });

    /// <summary>Checks all registration aliases address the same route journal.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task RegistrationAliases_RouteToTheSameHost() => WinUiThread.Run(static async () =>
    {
        var alias = Guid.NewGuid().ToString();
        var owner = new Registration(Guid.NewGuid().ToString());
        var host = new ViewModelRoutedViewHost { HostName = alias };
        owner.SetMainNavigationHost(host);
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        host.Navigate(Resolve(first, new()));
        host.Navigate(Resolve(second, new()));

        await Assert.That(host.HostName).IsEqualTo(owner.Name);
        await Assert.That(owner.NavigateBack(alias, "back-parameter")).IsSameReferenceAs(first);
        await Assert.That(first.ArrivalParameter).IsEqualTo("back-parameter");
        host.Dispose();
        await Assert.That(() => owner.NavigateBack(alias)).Throws<InvalidOperationException>();
    });

    /// <summary>Checks typed lookup retains its contract and assigns the selected model.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task TypedNavigation_UsesLocatorContract() => WinUiThread.Run(static async () =>
    {
        using var host = CreateHost();
        using var model = new TestViewModel();
        var locator = new TestLocator();
        host.ViewLocator = locator;

        host.Navigate(model, "detail", "payload");

        await Assert.That(locator.Contract).IsEqualTo("detail");
        await Assert.That(host.Content).IsSameReferenceAs(locator.View);
        await Assert.That(locator.View.ViewModel).IsSameReferenceAs(model);
        await Assert.That(model.ArrivalParameter).IsEqualTo("payload");
    });

    /// <summary>Checks that repeated back navigation restores the exact resolved instances.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ResolvedNavigation_PreservesJournalIdentity() => WinUiThread.Run(static async () =>
    {
        using var host = CreateHost();
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        using var third = new TestViewModel();
        var firstView = new TestView();
        var secondView = new TestView();
        host.Navigate(Resolve(first, firstView));
        host.Navigate(Resolve(second, secondView));
        host.Navigate(Resolve(third, new()));

        await Assert.That(host.CanNavigateBack).IsTrue();
        await Assert.That(host.NavigateBack()).IsSameReferenceAs(second);
        await Assert.That(host.Content).IsSameReferenceAs(secondView);
        await Assert.That(host.NavigateBack()).IsSameReferenceAs(first);
        await Assert.That(host.Content).IsSameReferenceAs(firstView);
        await Assert.That(firstView.ViewModel).IsSameReferenceAs(first);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(host.CanNavigateBack).IsFalse();
    });

    /// <summary>Checks canceled resets preserve display, history, and the supplied parameter.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CanceledReset_PreservesHistoryAndParameter() => WinUiThread.Run(static async () =>
    {
        using var host = CreateHost();
        using var first = new TestViewModel();
        using var second = new TestViewModel { CancelNavigation = true };
        using var rejected = new TestViewModel();
        var secondView = new TestView();
        host.Navigate(Resolve(first, new()));
        host.Navigate(Resolve(second, secondView));
        var parameter = new object();

        host.NavigateAndReset(Resolve(rejected, new(), parameter));

        await Assert.That(second.PendingParameter).IsSameReferenceAs(parameter);
        await Assert.That(host.Content).IsSameReferenceAs(secondView);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(TwoEntries);
        await Assert.That(host.CanNavigateBack).IsTrue();
        second.CancelNavigation = false;
        host.NavigateAndReset(Resolve(rejected, new(), parameter));
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(rejected.ArrivalParameter).IsSameReferenceAs(parameter);
        await Assert.That(host.CanNavigateBack).IsFalse();
    });

    /// <summary>Checks back enablement, clearing history, refresh, and disposal.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task HistoryAndLifetime_KeepConsistentState() => WinUiThread.Run(static async () =>
    {
        var host = CreateHost();
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        var secondView = new TestView();
        host.Navigate(Resolve(first, new()));
        host.Navigate(Resolve(second, secondView));
        host.NavigateBackIsEnabled = false;
        await Assert.That(host.CanNavigateBack).IsFalse();
        await Assert.That(host.NavigateBack()).IsNull();
        host.NavigateBackIsEnabled = true;
        await Assert.That(host.CanNavigateBack).IsTrue();
        host.NavigateBackIsEnabled = false;
        host.Refresh();
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(host.Content).IsSameReferenceAs(secondView);
        host.ClearHistory();
        await Assert.That(host.Content).IsSameReferenceAs(secondView);
        await Assert.That(host.NavigationStack).IsEmpty();
        await Assert.That(host.CanNavigateBack).IsFalse();
        host.Content = null;
        host.Refresh();
        await Assert.That(host.Content).IsSameReferenceAs(secondView);
        host.Dispose();
        await Assert.That(host.Content).IsNull();
        await Assert.That(host.RequiresSetup).IsFalse();
        await Assert.That(() => host.Setup()).Throws<ObjectDisposedException>();
    });

    /// <summary>Waits until the application thread has done all the work that is in its queue now.</summary>
    /// <param name="element">An element of the thread.</param>
    /// <returns>The completion of the work.</returns>
    /// <exception cref="InvalidOperationException">The queue has shut down.</exception>
    private static Task WaitForQueue(FrameworkElement element)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        return element.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, done.SetResult)
            ? done.Task.WaitAsync(LoadTimeout)
            : throw new InvalidOperationException("The queue has shut down.");
    }

    /// <summary>Creates and registers a fresh host.</summary>
    /// <returns>The registered host.</returns>
    private static ViewModelRoutedViewHost CreateHost()
    {
        var host = new ViewModelRoutedViewHost { HostName = Guid.NewGuid().ToString() };
        new Registration(host.HostName).SetMainNavigationHost(host);
        return host;
    }

    /// <summary>Creates an already resolved request.</summary>
    /// <param name="model">The selected model.</param>
    /// <param name="view">The selected view.</param>
    /// <param name="parameter">The route parameter.</param>
    /// <returns>The resolved request.</returns>
    private static NavigationResolution Resolve(TestViewModel model, TestView view, object? parameter = null) =>
        new(model, view, null, parameter, NavigationType.New);

    /// <summary>Records lifecycle information for navigation checks.</summary>
    private sealed class TestViewModel : RxObject
    {
        /// <summary>Gets or sets whether the next request is rejected.</summary>
        public bool CancelNavigation { get; set; }

        /// <summary>Gets the parameter supplied to a pending request.</summary>
        public object? PendingParameter { get; private set; }

        /// <summary>Gets the parameter supplied to an accepted route.</summary>
        public object? ArrivalParameter { get; private set; }

        /// <inheritdoc/>
        public override void WhenNavigating(IViewModelNavigatingEventArgs e)
        {
            PendingParameter = e.NavigationParameter;
            e.Cancel = CancelNavigation;
        }

        /// <inheritdoc/>
        public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) => ArrivalParameter = e.NavigationParameter;
    }

    /// <summary>Provides a resolved native view.</summary>
    private sealed class TestView : UserControl, IViewFor<TestViewModel>
    {
        /// <inheritdoc/>
        public TestViewModel? ViewModel { get; set; }

        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (TestViewModel?)value;
        }
    }

    /// <summary>Records generic lookup requests.</summary>
    private sealed class TestLocator : IViewLocator
    {
        /// <summary>Gets the selected view.</summary>
        public TestView View { get; } = new();

        /// <summary>Gets the supplied contract.</summary>
        public string? Contract { get; private set; }

        /// <inheritdoc/>
        public IViewFor? ResolveView<TViewModel>(TViewModel viewModel, string? contract = null)
            where TViewModel : class
        {
            Contract = contract;
            return View;
        }

        /// <inheritdoc/>
        public IViewFor? ResolveView(object? viewModel, string? contract = null)
        {
            Contract = contract;
            return View;
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IViewFor? ResolveViewUnsafe(object? viewModel, string? contract = null) => ResolveView(viewModel, contract);
    }

    /// <summary>Supplies a registration identity without UI inheritance.</summary>
    /// <param name="Name">The route name.</param>
    private sealed record Registration(string Name) : ISetNavigation, IUseHostedNavigation;
}

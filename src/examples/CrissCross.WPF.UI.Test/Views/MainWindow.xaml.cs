// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.WPF.UI.Test.ViewModels;

namespace CrissCross.WPF.UI.Test.Views;

/// <summary>Hosts the example app's pages and breadcrumb navigation.</summary>
[System.Diagnostics.DebuggerDisplay("MainWindow: {Tracker}")]
public partial class MainWindow : INavigationWindow
{
    /// <summary>Identifies the dependency property for the tracker that observes the window.</summary>
    public static readonly DependencyProperty TrackerProperty = DependencyProperty.Register(
        nameof(Tracker),
        typeof(Tracker),
        typeof(MainWindow),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="MainWindow" /> class.</summary>
    /// <param name="viewModel">The view model exposed to the window's bindings.</param>
    /// <param name="pageService">The service that supplies pages to the navigation control.</param>
    /// <param name="navigationService">The service that receives the navigation control, if supplied.</param>
    /// <param name="tracker">The tracker that starts observing the window when it loads.</param>
    public MainWindow(
        MainWindowViewModel viewModel,
        IPageService pageService,
        INavigationService navigationService,
        Tracker tracker)
    {
        ViewModel = viewModel;
        DataContext = this;

        InitializeComponent();

        Breadcrumb.SetupNavigation(nameof(mainWindow));
        Navigation = Breadcrumb;

        SetPageService(pageService);
        Loaded += OnLoaded;
        SetCurrentValue(TrackerProperty, tracker);

        navigationService?.SetNavigationControl(RootNavigation);
    }

    /// <summary>Gets the breadcrumb bar for the most recently constructed main window.</summary>
    /// <value>The registered breadcrumb bar, or <see langword="null"/> before a window is constructed.</value>
    public static BreadcrumbBar? Navigation { get; private set; }

    /// <summary>Gets or sets the tracker used when the window first loads.</summary>
    public Tracker Tracker
    {
        get => (Tracker)GetValue(TrackerProperty);
        set => SetValue(TrackerProperty, value);
    }

    /// <summary>Gets the view model exposed to the window's bindings.</summary>
    public MainWindowViewModel ViewModel { get; }

    /// <summary>Returns the control that hosts the window's pages.</summary>
    /// <returns>The root navigation control.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public INavigationView GetNavigation() => RootNavigation;

    /// <summary>Asks the navigation control to show a page. Use <see cref="IPageService"/> to supply the page instance.</summary>
    /// <param name="pageType">The type of page to show.</param>
    /// <returns><c>true</c> if navigation succeeds; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Navigate(Type pageType) => RootNavigation.Navigate(pageType);

    /// <summary>Sets the service that supplies page instances to the navigation control.</summary>
    /// <param name="pageService">The page service with its service provider configured.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetPageService(IPageService pageService) => RootNavigation.SetPageService(pageService);

    /// <summary>Shows the main window.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ShowWindow() => Show();

    /// <summary>Closes the main window, which begins shutting down the app.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CloseWindow() => Close();

    /// <summary>Accepts a service provider without changing the window's page service.</summary>
    /// <param name="serviceProvider">The provider required by the navigation window interface. This window ignores it.</param>
    public void SetServiceProvider(IServiceProvider serviceProvider)
    {
        // Not used
    }

    /// <summary>Shuts down the app after the window raises its closed event.</summary>
    /// <param name="e">The data for the window's closed event.</param>
    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);

        // Make sure that closing this window will begin the process of closing the application.
        Application.Current.Shutdown();
    }

    /// <summary>Starts watching the Windows theme and tracking the window at its first load.</summary>
    /// <param name="sender">The window that loaded.</param>
    /// <param name="e">The routed load event data.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        Appearance.SystemThemeWatcher.Watch(this);
        Tracker.Track(this);
    }
}

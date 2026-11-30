// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.WPF.UI.Test.ViewModels;

namespace CrissCross.WPF.UI.Test.Views;

/// <summary>Interaction logic for MainWindow.xaml.</summary>
[System.Diagnostics.DebuggerDisplay("MainWindow: {Tracker}")]
public partial class MainWindow : INavigationWindow
{
    /// <summary>The tracker property.</summary>
    public static readonly DependencyProperty TrackerProperty = DependencyProperty.Register(
        nameof(Tracker),
        typeof(Tracker),
        typeof(MainWindow),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="MainWindow" /> class.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <param name="pageService">The page service.</param>
    /// <param name="navigationService">The navigation service.</param>
    /// <param name="tracker">The tracker.</param>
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

    /// <summary>Gets the navigation.</summary>
    /// <value>
    /// The navigation.
    /// </value>
    public static BreadcrumbBar? Navigation { get; private set; }

    /// <summary>Gets or sets the tracker.</summary>
    /// <value>
    /// The tracker.
    /// </value>
    public Tracker Tracker
    {
        get => (Tracker)GetValue(TrackerProperty);
        set => SetValue(TrackerProperty, value);
    }

    /// <summary>Gets the view model.</summary>
    /// <value>
    /// The view model.
    /// </value>
    public MainWindowViewModel ViewModel { get; }

    /// <summary>Provides direct access to the control responsible for navigation.</summary>
    /// <returns>
    /// Instance of the <see cref="T:CrissCross.WPF.UI.Controls.INavigationView" /> control.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public INavigationView GetNavigation() => RootNavigation;

    /// <summary>Lets you navigate to the selected page based on it's type. Should be used with <see cref="T:CrissCross.WPF.UI.IPageService" />.</summary>
    /// <param name="pageType"><see langword="Type" /> of the page.</param>
    /// <returns>
    ///   <see langword="true" /> if the operation succeeds. <see langword="false" /> otherwise.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Navigate(Type pageType) => RootNavigation.Navigate(pageType);

    /// <summary>Lets you attach the service that delivers page instances to <see cref="T:CrissCross.WPF.UI.Controls.INavigationView" />.</summary>
    /// <param name="pageService">Instance of the <see cref="T:CrissCross.WPF.UI.IPageService" /> with attached service
    /// provider.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetPageService(IPageService pageService) => RootNavigation.SetPageService(pageService);

    /// <summary>Triggers the command to open a window.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ShowWindow() => Show();

    /// <summary>Triggers the command to close a window.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CloseWindow() => Close();

    /// <summary>Lets you attach the service provider that delivers page instances to <see cref="T:CrissCross.WPF.UI.Controls.INavigationView" />.</summary>
    /// <param name="serviceProvider">Instance of the <see cref="T:System.IServiceProvider" />.</param>
    public void SetServiceProvider(IServiceProvider serviceProvider)
    {
        // Not used
    }

    /// <summary>Raises the closed event.</summary>
    /// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);

        // Make sure that closing this window will begin the process of closing the application.
        Application.Current.Shutdown();
    }

    /// <summary>Initializes window services after construction.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event data.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        Appearance.SystemThemeWatcher.Watch(this);
        Tracker.Track(this);
    }
}

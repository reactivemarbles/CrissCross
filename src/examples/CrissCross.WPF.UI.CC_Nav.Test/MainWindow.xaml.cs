// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.Controls;
using ReactiveUI;

namespace CrissCross.WPF.UI.CC_Nav.Test;

/// <summary>The main test window, which uses a breadcrumb bar for navigation.</summary>
[System.Diagnostics.DebuggerDisplay("MainWindow: {Title,nq}")]
public partial class MainWindow
{
    /// <summary>Initializes a new instance of the <see cref="MainWindow"/> class.</summary>
    public MainWindow()
    {
        InitializeComponent();

        Breadcrumb.SetupNavigation(nameof(mainWindow));
        Navigation = Breadcrumb;

        Loaded += OnLoaded;
    }

    /// <summary>Gets the breadcrumb bar that other types use to navigate.</summary>
    /// <value>
    /// The breadcrumb bar, or <see langword="null"/> before a main window has been created.
    /// </value>
    public static BreadcrumbBar? Navigation { get; private set; }

    /// <summary>Starts to follow the system theme and sets up activation when the window first loads.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event data.</param>
    private void OnLoaded(object sender, System.Windows.RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        Appearance.SystemThemeWatcher.Watch(this);
        _ = this.WhenActivated(Activate);
    }

    /// <summary>Sets up the back button and opens the main view.</summary>
    /// <param name="disposables">The collection that disposes the bindings when the window deactivates.</param>
    /// <exception cref="InvalidOperationException"><see cref="Navigation"/> is <see langword="null"/>.</exception>
    private void Activate(CompositeDisposable disposables)
    {
        var navigation =
            Navigation
            ?? throw new InvalidOperationException("The navigation control must be initialized before activation.");
        var navigateBack = ReactiveCommand.Create(() => navigation.NavigateBack(), this.CanNavigateBack());
        NavBack.Command = navigateBack;
        _ = navigateBack.DisposeWith(disposables);
        navigation.NavigateTo(new NavigationKeyRequest<MainViewModel>(), "Main View");
    }
}

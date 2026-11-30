// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Gallery.ViewModels;
using ReactiveUI;
using Splat;
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.UI.Gallery;

/// <summary>
/// Represents the main window of the CrissCross UI Gallery.
/// It shows a searchable page list on the left and a breadcrumb bar at the top.
/// </summary>
[System.Diagnostics.DebuggerDisplay("MainWindow: {Title,nq}")]
public partial class MainWindow : IAmBuilt
{
    /// <summary>
    /// Identifies the <c>Tracker</c> dependency property, which holds the service that saves and restores window settings.
    /// The default is <see langword="null"/>. The window sets the value when it is activated.
    /// </summary>
    public static readonly DependencyProperty TrackerProperty = DependencyProperty.Register(
        nameof(Tracker),
        typeof(Tracker),
        typeof(MainWindow),
        new(null));

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindow"/> class.
    /// It sets <see cref="Navigation"/>, creates the view model, uses it as the data context and sets up activation.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        Navigation = NavBreadcrumb;

        // Set the data context
        ViewModel = new();
        DataContext = ViewModel;
        ConfigureActivation();
    }

    /// <summary>Gets the breadcrumb bar that the gallery uses to move between pages.</summary>
    /// <value>The breadcrumb bar of the most recently created main window, or <see langword="null"/> if no main window has been created.</value>
    public static BreadcrumbBar? Navigation { get; private set; }

    /// <inheritdoc/>
    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);
        SystemThemeWatcher.Watch(this);
    }

    /// <inheritdoc/>
    protected override void OnClosed(EventArgs e)
    {
        ViewModel?.Dispose();
        base.OnClosed(e);
    }

    /// <summary>
    /// Sets up the work that runs when the window is activated.
    /// That work starts tracking the window settings, if a tracker is registered, and binds the title and page list to the view model.
    /// It then sets up the breadcrumb navigation and opens the main page.
    /// </summary>
    private void ConfigureActivation() =>
        _ = this.WhenActivated(d =>
        {
            // Set the tracker
            var tracker = AppLocator.Current.GetService<Tracker>();
            tracker?.Track(this);
            SetCurrentValue(TrackerProperty, tracker);

            // Bind the view model
            _ = this.OneWayBind(ViewModel, static vm => vm.ApplicationTitle, static v => v.Title).DisposeWith(d);
            _ = this.OneWayBind(ViewModel, static vm => vm.NavigationModels, static v => v.NavigationLeft.ItemsSource).DisposeWith(d);

            NavBreadcrumb.SetupNavigation(nameof(mainWindow));

            // Navigate to the main view
            NavBreadcrumb.NavigateTo(new NavigationKeyRequest<MainViewModel>(), "Main");
        });
}

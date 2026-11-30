// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using ReactiveUI;
using Splat;

using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.UI.CC_Nav.Test.Views;

/// <summary>
/// Represents a page with a web address box above a web view.
/// The web view loads the entered address after typing pauses.
/// </summary>
public partial class BrowserView : IUseHostedNavigation
{
    /// <summary>The time, in seconds, that the web address must stay unchanged before the web view loads it.</summary>
    private const double WebUrlThrottleSeconds = 0.8;

    /// <summary>Initializes a new instance of the <see cref="BrowserView"/> class. It sets up activation when the view first loads.</summary>
    public BrowserView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    /// <summary>
    /// Sets up activation the first time the view loads, then stops listening for the load event.
    /// On activation, the view gets its view model from the service locator if it has none.
    /// It binds the address box to the web address and loads each new, non-blank address in the web view.
    /// It also asks the navigation host named after the web view to show the main page.
    /// </summary>
    /// <param name="sender">The object that raised the load event. This method does not use it.</param>
    /// <param name="e">The data for the load event. This method does not use it.</param>
    /// <exception cref="InvalidOperationException">The view has no view model at activation, and none is registered.</exception>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        _ = this.WhenActivated(d =>
        {
            ViewModel ??= AppLocator.Current.GetService<BrowserViewModel>();
            var viewModel = ViewModel ?? throw new InvalidOperationException("The browser view model must be registered before activation.");
            _ = this.Bind(ViewModel, static vm => vm.WebUrl, static v => v.WebUri.Text).DisposeWith(d);
            _ = viewModel.WhenAnyValue(static x => x.WebUrl)
                .Throttle(TimeSpan.FromSeconds(WebUrlThrottleSeconds), RxSchedulers.TaskpoolScheduler)
                .DistinctUntilChanged()
                .Where(static query => !string.IsNullOrWhiteSpace(query))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .BindTo(this, static vm => vm.browserView.Source)
                .DisposeWith(d);
            this.NavigateToView(new NavigationKeyRequest<MainViewModel> { Options = new() { HostName = browserView.Name } });
        });
    }
}

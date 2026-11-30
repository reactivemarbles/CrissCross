// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System;
using System.Windows;
using ReactiveUI;
using Splat;

using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.Test.Views;

/// <summary>A test view with a web address box, a web browser and a hosted navigation area.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class BrowserView : IUseHostedNavigation
{
    /// <summary>Gets the text shown by the debugger.</summary>
    private string DebuggerDisplay => nameof(BrowserView);

    /// <summary>The quiet time, in seconds, before the browser opens the entered web address.</summary>
    private const double WebUrlThrottleSeconds = 0.8;

    /// <summary>Initializes a new instance of the <see cref="BrowserView"/> class.</summary>
    public BrowserView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    /// <summary>Binds the web address to the browser and opens the main view in the browser's navigation host when the view first loads.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event data.</param>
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

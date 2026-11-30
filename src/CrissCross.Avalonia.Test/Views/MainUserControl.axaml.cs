// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using ReactiveUI;

namespace CrissCross.Avalonia.Test.Views;

/// <summary>The navigation host of the test application on platforms that show a single view. It adds a back button beside the navigation frame.</summary>
[System.Diagnostics.DebuggerDisplay("MainUserControl: {_navBack}")]
public partial class MainUserControl : NavigationUserControl<MainWindowViewModel>
{
    /// <summary>The height of the back button, in device-independent pixels.</summary>
    private const double NavigationButtonHeight = 30;

    /// <summary>The button that goes back one page, or null before the content presenter is set up.</summary>
    private Button? _navBack;

    /// <summary>Initializes a new instance of the <see cref="MainUserControl"/> class.</summary>
    public MainUserControl() => InitializeComponent();

    /// <summary>Creates a navigation host and registers activation after construction.</summary>
    /// <returns>The initialized navigation host.</returns>
    internal static MainUserControl Create()
    {
        var view = new MainUserControl();
        view.InitializeActivation();
        return view;
    }

    /// <summary>Registers the content presenter. If the main presenter is empty, it first fills it with a back button and the navigation frame.</summary>
    /// <param name="presenter">The content presenter to register. A null value is rejected.</param>
    /// <returns>
    /// <see langword="false"/> if <paramref name="presenter"/> is null; otherwise, the result of the base registration.
    /// </returns>
    protected override bool RegisterContentPresenter(ContentPresenter presenter)
    {
        if (presenter is null)
        {
            return false;
        }

        // Override the default content presenter with a grid containing a back button and the navigation frame
        if (presenter.Name == "PART_ContentPresenter" && presenter.Content is null)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new(GridLength.Star));
            grid.ColumnDefinitions.Add(new(GridLength.Star));
            _navBack = new Button { Content = "Back", Name = "NavBack", Height = NavigationButtonHeight };
            grid.Children.Add(_navBack);
            Grid.SetColumn(_navBack, 0);
            grid.Children.Add(NavigationFrame!);
            Grid.SetColumn(NavigationFrame!, 1);
            presenter.Content = grid;
        }

        return base.RegisterContentPresenter(presenter);
    }

    /// <summary>Sets up activation so that the host shows the main page and connects the back button each time it becomes active.</summary>
    private void InitializeActivation()
    {
        _ = this.WhenActivated(Activate);

        void Activate(CompositeDisposable disposables)
        {
            this.NavigateToView(new NavigationKeyRequest<MainViewModel>());
            if (_navBack is null)
            {
                return;
            }

            var navigateBack = ReactiveCommand.Create(() => this.NavigateBack(), this.CanNavigateBack());
            _navBack.Command = navigateBack;
            _ = navigateBack.DisposeWith(disposables);
        }
    }
}

// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.Test.ViewModels;

namespace CrissCross.WPF.UI.Test.Views.Pages;

/// <summary>Shows the example dashboard and opens a message box when the page loads.</summary>
[System.Diagnostics.DebuggerDisplay("DashboardPage: {ViewModel}")]
public partial class DashboardPage : INavigableView<DashboardViewModel>, ICanShowMessages
{
    /// <summary>Initializes a new instance of the <see cref="DashboardPage"/> class.</summary>
    /// <param name="viewModel">The dashboard view model exposed to the page's bindings.</param>
    public DashboardPage(DashboardViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;

        InitializeComponent();
        Loaded += async (_, _) => await this.MessageBoxShow("I am a message box", "Message Box");
    }

    /// <summary>Gets the dashboard view model exposed to the page's bindings.</summary>
    public DashboardViewModel ViewModel { get; }

    /// <summary>Gets the main window's navigation name for message box ownership.</summary>
    string ICanShowMessages.Owner => "mainWindow";
}

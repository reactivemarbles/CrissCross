// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.Test.ViewModels;

namespace CrissCross.WPF.UI.Test.Views.Pages;

/// <summary>Shows the settings page in the WPF navigation example.</summary>
[System.Diagnostics.DebuggerDisplay("SettingsPage: {ViewModel}")]
public partial class SettingsPage : INavigableView<SettingsViewModel>
{
    /// <summary>Initializes a new instance of the <see cref="SettingsPage"/> class.</summary>
    /// <param name="viewModel">The settings view model exposed to the page's bindings.</param>
    public SettingsPage(SettingsViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;

        InitializeComponent();
    }

    /// <summary>Gets the settings view model used for binding and navigation callbacks.</summary>
    public SettingsViewModel ViewModel { get; }
}

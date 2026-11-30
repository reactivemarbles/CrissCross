// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.Test.ViewModels;

namespace CrissCross.WPF.UI.Test.Views.Pages;

/// <summary>Shows the example data page and opens a custom message box when the page loads.</summary>
[System.Diagnostics.DebuggerDisplay("DataPage: {ViewModel}")]
public partial class DataPage : INavigableView<DataViewModel>, ICanShowMessages
{
    /// <summary>Initializes a new instance of the <see cref="DataPage"/> class.</summary>
    /// <param name="viewModel">The data view model exposed to the page's bindings.</param>
    public DataPage(DataViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;

        InitializeComponent();
        Loaded += async (_, _) =>
            await this.MessageBoxShow(
                new CustomMessageBoxRequest { BBCode = "I am a Custom message box", Title = "Custom Message Box", Buttons = ["Custom Button"] });
    }

    /// <summary>Gets the data view model used for binding and navigation callbacks.</summary>
    public DataViewModel ViewModel { get; }

    /// <summary>Gets the main window's navigation name for message box ownership.</summary>
    string ICanShowMessages.Owner => "mainWindow";
}

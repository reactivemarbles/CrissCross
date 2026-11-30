// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using ReactiveUI;

namespace CrissCross.WPF.UI.Test.ViewModels;

/// <summary>Supplies the demo window's title and navigation items.</summary>
/// <seealso cref="RxObject" />
[System.Diagnostics.DebuggerDisplay("MainWindowViewModel: {ApplicationTitle}")]
public class MainWindowViewModel : RxObject
{
    /// <summary>Initializes a new instance of the <see cref="MainWindowViewModel"/> class.</summary>
    /// <remarks>The view model starts with Home, Data, and Login in its main menu and Settings in its footer.</remarks>
    public MainWindowViewModel()
    {
        ApplicationTitle = "CrissCross.WPF.UI Demo";

        NavigationItems =
        [
            new NavigationViewItem { Content = "Home", Icon = new SymbolIcon { Symbol = SymbolRegular.Home24 }, TargetPageType = typeof(Views.Pages.DashboardPage) },
            new NavigationViewItem { Content = "Data", Icon = new SymbolIcon { Symbol = SymbolRegular.DataHistogram24 }, TargetPageType = typeof(Views.Pages.DataPage) },
            new NavigationViewItem { Content = "Login", Icon = new SymbolIcon { Symbol = SymbolRegular.LockClosed24 }, TargetPageType = typeof(Views.Pages.LoginPage) },
        ];

        NavigationFooter =
        [
            new NavigationViewItem { Content = "Settings", Icon = new SymbolIcon { Symbol = SymbolRegular.Settings24 }, TargetPageType = typeof(Views.Pages.SettingsPage) },
        ];

        TrayMenuItems = [new MenuItem { Header = "Home", Tag = "tray_home" }];
    }

    /// <summary>Gets or sets the title shown in the demo window and its title bar.</summary>
    /// <value>The display title. It starts as <c>CrissCross.WPF.UI Demo</c>.</value>
    public string ApplicationTitle
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = string.Empty;

    /// <summary>Gets the live collection of items in the main navigation menu.</summary>
    /// <value>The menu starts with items for the Home, Data, and Login pages.</value>
    public ObservableCollection<object> NavigationItems { get; }

    /// <summary>Gets the live collection of items at the bottom of the navigation menu.</summary>
    /// <value>The footer starts with a link to the Settings page.</value>
    public ObservableCollection<object> NavigationFooter { get; }

    /// <summary>Gets the menu items available for the system tray.</summary>
    /// <value>The collection starts with a Home entry tagged <c>tray_home</c>.</value>
    public ObservableCollection<MenuItem> TrayMenuItems { get; }
}

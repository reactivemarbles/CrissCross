// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the busy status of a <see cref="ModernWindow"/>.</summary>
public sealed class ModernWindowTests
{
    /// <summary>The status is the text of the latest work that still runs, also after other work has ended.</summary>
    /// <param name="steps">The names of work that starts, or that ends when a minus sign precedes them.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("", "")]
    [Arguments("load", "load...")]
    [Arguments("load save", "save...")]
    [Arguments("load save -save", "load...")]
    [Arguments("load save -load", "save...")]
    [Arguments("load save -load print", "print...")]
    [Arguments("load -load", "")]
    [Arguments("-load", "")]
    public async Task GetBusyStatus_IsTheLatestRunningWork(string steps, string expected)
    {
        var calls = new OrderedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var step in steps.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var name = step.TrimStart('-');
            ModernWindow.UpdateBusyCalls(calls, name, !step.StartsWith('-'), $"{name}...");
        }

        await Assert.That(ModernWindow.GetBusyStatus(calls)).IsEqualTo(expected);
    }

    /// <summary>Work that reports again changes its text and is still counted once.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task UpdateBusyCalls_ForRunningWork_ChangesTheText()
    {
        var calls = new OrderedDictionary<string, string>(StringComparer.Ordinal);
        ModernWindow.UpdateBusyCalls(calls, "load", true, "starting");
        ModernWindow.UpdateBusyCalls(calls, "load", true, "finishing");

        await Assert.That(ModernWindow.GetBusyStatus(calls)).IsEqualTo("finishing");

        ModernWindow.UpdateBusyCalls(calls, "load", false, string.Empty);
        await Assert.That(calls).IsEmpty();
    }

    /// <summary>Window properties and control collections remain connected to the real chrome.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Properties_UpdateTheWindowChromeAndNavigationFrame()
    {
        const string windowName = "ModernMappingWindow";
        const string title = "Document editor";
        const double width = 900D;
        const double height = 650D;
        const double minimumWidth = 500D;
        const double minimumHeight = 350D;
        const double sizeTolerance = 1D;
        const double titleMargin = 12D;
        var mapped = false;
        var collectionsMapped = false;
        var disposed = false;
        await WinUiThread.Run(() =>
        {
            var window = new ModernWindow();
            var background = new NativeTextBlock { Text = "Background" };
            var logo = new Microsoft.UI.Xaml.Media.Imaging.BitmapImage();
            var geometry = new RectangleGeometry();
            var font = new FontFamily("Consolas");
            var margin = new Thickness(titleMargin);
            ConfigureDimensions(window, windowName, title, width, height, minimumWidth, minimumHeight);
            window.BackgroundContent = background;
            window.Logo = logo;
            window.LogoData = geometry;
            window.TitleLogo = logo;
            window.TitleLogoData = geometry;
            window.MainTitle = title;
            window.MainTitleFont = font;
            window.TitleMargin = margin;
            ConfigureChromeVisibility(window);
            var chrome = window.Chrome;
            mapped = window.Name == windowName && window.NavigationFrame.Name == windowName
                && ((ICanShowMessages)window).Owner == windowName
                && window.Title == title && chrome.Title == title
                && Math.Abs(window.Width - width) <= sizeTolerance && Math.Abs(window.Height - height) <= sizeTolerance
                && Math.Abs(window.MinWidth - minimumWidth) <= sizeTolerance && Math.Abs(window.MinHeight - minimumHeight) <= sizeTolerance
                && ReferenceEquals(window.BackgroundContent, background) && ReferenceEquals(chrome.BackgroundContent, background)
                && ReferenceEquals(window.Logo, logo) && ReferenceEquals(chrome.Logo, logo)
                && ReferenceEquals(window.LogoData, geometry) && ReferenceEquals(chrome.LogoData, geometry)
                && ReferenceEquals(window.TitleLogo, logo) && ReferenceEquals(chrome.TitleLogo, logo)
                && ReferenceEquals(window.TitleLogoData, geometry) && ReferenceEquals(chrome.TitleLogoData, geometry)
                && window.MainTitle == title && chrome.MainTitle == title
                && ReferenceEquals(window.MainTitleFont, font) && ReferenceEquals(chrome.MainTitleFont, font)
                && window.TitleMargin == margin && chrome.TitleMargin == margin
                && HasMappedVisibility(window)
                && ReferenceEquals(chrome.NavigationFrame, window.NavigationFrame)
                && ReferenceEquals(window.BrowseBack, chrome.BrowseBack)
                && window.BrowseBack is { } browseBack && !browseBack.CanExecute(null);
            collectionsMapped = PopulateAndCheckCollections(window);
            window.ThemeChanged("Light");
            window.Dispose();
            disposed = window.IsDisposed;
            return Task.CompletedTask;
        });

        await Assert.That(mapped).IsTrue();
        await Assert.That(collectionsMapped).IsTrue();
        await Assert.That(disposed).IsTrue();
    }

    /// <summary>App bar and busy requests use the first window until it closes, then move to the remaining window.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Listeners_MoveToTheRemainingWindowAfterTheFirstCloses()
    {
        const string operation = "load";
        const string message = "Loading document";
        var firstReceived = false;
        var secondReceived = false;
        var busyCleared = false;
        await WinUiThread.Run(() =>
        {
            var first = new ModernWindow();
            using var second = new ModernWindow();
            IControlAppBar appBar = first;
            ICanShowMessages requester = first;
            appBar.AppBarIsSticky(true);
            appBar.ShowAppBar(true);
            requester.IsBusy(operation, true, message);
            firstReceived = first.AppBarIsSticky && !second.AppBarIsSticky
                && appBar.AppBarIsSticky() == true
                && ReferenceEquals(appBar.AppBarLeft(), first.AppBarLeft)
                && ReferenceEquals(appBar.AppBarRight(), first.AppBarRight)
                && ReferenceEquals(appBar.NavBar(), first.NavBar)
                && ReferenceEquals(appBar.NavBarLeft(), first.NavBarLeft)
                && ReferenceEquals(appBar.MainMenu(), first.MainMenu)
                && first.BusyCalls.TryGetValue(operation, out var text) && text == message
                && second.BusyCalls.Count == 0;
            appBar.HideAppBar();
            requester.IsBusy(operation, false, string.Empty);
            busyCleared = first.BusyCalls.Count == 0;
            first.Dispose();
            appBar.AppBarIsSticky(true);
            appBar.ShowAppBar(true);
            requester.IsBusy(operation, true, message);
            secondReceived = second.AppBarIsSticky
                && ReferenceEquals(appBar.AppBarLeft(), second.AppBarLeft)
                && second.BusyCalls.TryGetValue(operation, out var remainingText) && remainingText == message;
            appBar.HideAppBar();
            requester.IsBusy(operation, false, string.Empty);
            busyCleared &= second.BusyCalls.Count == 0;
            return Task.CompletedTask;
        });

        await Assert.That(firstReceived).IsTrue();
        await Assert.That(secondReceived).IsTrue();
        await Assert.That(busyCleared).IsTrue();
    }

    /// <summary>Activation loads the native chrome and closing releases the window resources.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Activation_LoadsChromeAndClosingDisposesTheWindow()
    {
        var loaded = false;
        var disposed = false;
        await WinUiThread.Run(async () =>
        {
            var window = new ModernWindow();
            window.Activate();
            try
            {
                loaded = await TestWindow.WaitUntil(() => window.Chrome.IsLoaded && window.Chrome.ActualWidth > 0D);
            }
            finally
            {
                window.Close();
            }

            disposed = await TestWindow.WaitUntil(() => window.IsDisposed);
        });

        await Assert.That(loaded).IsTrue();
        await Assert.That(disposed).IsTrue();
    }

    /// <summary>Configures the visible regions of the window chrome.</summary>
    /// <param name="window">The window to configure.</param>
    private static void ConfigureChromeVisibility(ModernWindow window)
    {
        window.IsTitleVisible = true;
        window.MainMenuVisible = Visibility.Collapsed;
        window.NavBarBackButtonVisible = Visibility.Collapsed;
        window.NavBarLogoVisible = Visibility.Collapsed;
        window.NavBarVisible = Visibility.Collapsed;
        window.AppBarEnabled = false;
    }

    /// <summary>Populates the window collections and checks their chrome mappings.</summary>
    /// <param name="window">The window whose collections are checked.</param>
    /// <returns>Whether every collection maps to the chrome.</returns>
    private static bool PopulateAndCheckCollections(ModernWindow window)
    {
        var chrome = window.Chrome;
        window.AppBarLeft.Add(new NativeButton());
        window.AppBarRight.Add(new NativeButton());
        window.ForegroundContent.Add(new NativeTextBlock());
        window.MainMenu.Add(new NativeButton());
        window.NavBar.Add(new NativeButton());
        window.NavBarLeft.Add(new NativeButton());
        window.StatusBar.Add(new NativeTextBlock());
        return ReferenceEquals(window.AppBarLeft, chrome.AppBarLeft)
            && ReferenceEquals(window.AppBarRight, chrome.AppBarRight)
            && ReferenceEquals(window.ForegroundContent, chrome.ForegroundContent)
            && ReferenceEquals(window.MainMenu, chrome.MainMenu)
            && ReferenceEquals(window.NavBar, chrome.NavBar)
            && ReferenceEquals(window.NavBarLeft, chrome.NavBarLeft)
            && ReferenceEquals(window.StatusBar, chrome.StatusBar)
            && HasOneItemInEachCollection(chrome);
    }

    /// <summary>Checks that each chrome collection received the added control.</summary>
    /// <param name="chrome">The chrome with populated collections.</param>
    /// <returns>Whether all collections contain their single item.</returns>
    private static bool HasOneItemInEachCollection(ModernWindowChrome chrome) =>
        chrome.AppBarLeft.Count == 1 && chrome.AppBarRight.Count == 1
        && chrome.ForegroundContent.Count == 1 && chrome.MainMenu.Count == 1
        && chrome.NavBar.Count == 1 && chrome.NavBarLeft.Count == 1 && chrome.StatusBar.Count == 1;

    /// <summary>Checks that visibility settings are forwarded to the chrome.</summary>
    /// <param name="window">The configured window.</param>
    /// <returns>Whether the settings match.</returns>
    private static bool HasMappedVisibility(ModernWindow window)
    {
        var chrome = window.Chrome;
        return window.IsTitleVisible && chrome.IsTitleVisible
            && window.MainMenuVisible == chrome.MainMenuVisible
            && window.NavBarVisible == chrome.NavBarVisible
            && window.NavBarBackButtonVisible == chrome.NavBarBackButtonVisible
            && window.NavBarLogoVisible == chrome.NavBarLogoVisible
            && !window.AppBarEnabled && !chrome.AppBarEnabled
            && HasCollapsedNavigation(chrome);
    }

    /// <summary>Checks the configured navigation visibility on the chrome.</summary>
    /// <param name="chrome">The window chrome.</param>
    /// <returns>Whether the menu, navigation bar and navigation affordances are collapsed.</returns>
    private static bool HasCollapsedNavigation(ModernWindowChrome chrome) =>
        chrome.MainMenuVisible == Visibility.Collapsed
        && chrome.NavBarVisible == Visibility.Collapsed
        && chrome.NavBarBackButtonVisible == Visibility.Collapsed
        && chrome.NavBarLogoVisible == Visibility.Collapsed;

    /// <summary>Configures the native window dimensions and identity.</summary>
    /// <param name="window">The window to configure.</param>
    /// <param name="windowName">The navigation owner name.</param>
    /// <param name="title">The window title.</param>
    /// <param name="width">The window width.</param>
    /// <param name="height">The window height.</param>
    /// <param name="minimumWidth">The minimum width.</param>
    /// <param name="minimumHeight">The minimum height.</param>
    private static void ConfigureDimensions(ModernWindow window, string windowName, string title, double width, double height, double minimumWidth, double minimumHeight)
    {
        window.Name = windowName;
        window.Title = title;
        window.Width = width;
        window.Height = height;
        window.MinWidth = minimumWidth;
        window.MinHeight = minimumHeight;
    }
}

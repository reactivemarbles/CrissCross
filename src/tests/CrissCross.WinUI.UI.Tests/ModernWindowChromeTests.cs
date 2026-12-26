// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how clicks open and close the app bar of a <see cref="ModernWindowChrome"/>.</summary>
public sealed class ModernWindowChromeTests
{
    /// <summary>The ActiveStates template state identifier.</summary>
    private const string ActiveStates = "ActiveStates";

    /// <summary>The TitleStates template state identifier.</summary>
    private const string TitleStates = "TitleStates";

    /// <summary>The LogoStates template state identifier.</summary>
    private const string LogoStates = "LogoStates";

    /// <summary>The AppBarStates template state identifier.</summary>
    private const string AppBarStates = "AppBarStates";

    /// <summary>The AppBarClosed template state identifier.</summary>
    private const string AppBarClosed = "AppBarClosed";

    /// <summary>An element of 100 by 50 includes its edges.</summary>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <param name="expected">Whether the point is inside.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 0D, true)]
    [Arguments(100D, 50D, true)]
    [Arguments(40D, 20D, true)]
    [Arguments(-1D, 20D, false)]
    [Arguments(40D, -1D, false)]
    [Arguments(101D, 20D, false)]
    [Arguments(40D, 51D, false)]
    public async Task IsInside_IncludesTheEdges(double x, double y, bool expected)
    {
        const double width = 100D;
        const double height = 50D;

        await Assert.That(ModernWindowChrome.IsInside(new(x, y), width, height)).IsEqualTo(expected);
    }

    /// <summary>A right click opens a closed app bar. A left click closes an open one, unless it is sticky.</summary>
    /// <param name="isOpen">Whether the app bar is open.</param>
    /// <param name="isSticky">Whether the app bar stays open.</param>
    /// <param name="isRightClick">Whether the right button is pressed.</param>
    /// <param name="expected">The new state, or null when nothing changes.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, false, true, true)]
    [Arguments(false, true, true, true)]
    [Arguments(true, false, true, null)]
    [Arguments(true, false, false, false)]
    [Arguments(true, true, false, null)]
    [Arguments(false, false, false, null)]
    public async Task GetClickAction_DependsOnTheButton(bool isOpen, bool isSticky, bool isRightClick, bool? expected) =>
        await Assert.That(ModernWindowChrome.GetClickAction(isOpen, isSticky, isRightClick)).IsEqualTo(expected);

    /// <summary>The real template responds to activation, title and both logo representations.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Template_UpdatesActivationTitleAndLogoStates()
    {
        var initial = false;
        var visible = false;
        var geometryVisible = false;
        var hidden = false;
        await WinUiThread.Run(async () =>
        {
            var chrome = new ModernWindowChrome();
            await TestWindow.Show(chrome, async () =>
            {
                initial = HasState(chrome, ActiveStates, "WindowInactive")
                    && HasState(chrome, TitleStates, "TitleCollapsed")
                    && HasState(chrome, LogoStates, "LogoCollapsed");
                chrome.SetActive(true);
                chrome.IsTitleVisible = true;
                chrome.Logo = new Microsoft.UI.Xaml.Media.Imaging.BitmapImage();
                visible = await TestWindow.WaitUntil(() =>
                    HasState(chrome, ActiveStates, "WindowActive")
                    && HasState(chrome, TitleStates, "TitleVisible")
                    && HasState(chrome, LogoStates, "LogoVisible"));
                chrome.LogoData = new RectangleGeometry();
                chrome.Logo = null;
                geometryVisible = HasState(chrome, LogoStates, "LogoVisible");
                chrome.LogoData = null;
                chrome.IsTitleVisible = false;
                chrome.SetActive(false);
                hidden = await TestWindow.WaitUntil(() =>
                    HasState(chrome, ActiveStates, "WindowInactive")
                    && HasState(chrome, TitleStates, "TitleCollapsed")
                    && HasState(chrome, LogoStates, "LogoCollapsed"));
                chrome.RequestedTheme = ElementTheme.Dark;
                chrome.UpdateLayout();
                chrome.RequestedTheme = ElementTheme.Light;
                chrome.UpdateLayout();
            });
        });

        await Assert.That(initial).IsTrue();
        await Assert.That(visible).IsTrue();
        await Assert.That(geometryVisible).IsTrue();
        await Assert.That(hidden).IsTrue();
    }

    /// <summary>An app bar opened before loading is restored by the template, and disabling it closes it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AppBar_PreservesPreloadStateAndHonorsTheEnabledSetting()
    {
        var initiallyOpen = false;
        var closed = false;
        var blocked = false;
        var reopened = false;
        var unstuck = false;
        await WinUiThread.Run(async () =>
        {
            var chrome = new ModernWindowChrome();
            chrome.ShowAppBar(true);
            await TestWindow.Show(chrome, async () =>
            {
                initiallyOpen = chrome.AppBarIsSticky && HasState(chrome, AppBarStates, "AppBarOpen");
                chrome.ShowAppBar(true);
                chrome.AppBarEnabled = false;
                closed = await TestWindow.WaitUntil(() => HasState(chrome, AppBarStates, AppBarClosed));
                chrome.ShowAppBar(false);
                blocked = HasState(chrome, AppBarStates, AppBarClosed);
                chrome.AppBarEnabled = true;
                chrome.ShowAppBar(false);
                reopened = await TestWindow.WaitUntil(() => HasState(chrome, AppBarStates, "AppBarOpen"));
                unstuck = !chrome.AppBarIsSticky;
                chrome.HideAppBar();
                chrome.HideAppBar();
                closed &= await TestWindow.WaitUntil(() => HasState(chrome, AppBarStates, AppBarClosed));
            });
        });

        await Assert.That(initiallyOpen).IsTrue();
        await Assert.That(closed).IsTrue();
        await Assert.That(blocked).IsTrue();
        await Assert.That(reopened).IsTrue();
        await Assert.That(unstuck).IsTrue();
    }

    /// <summary>Each chrome owns separate collections for menu, navigation and overlay controls.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Collections_AreIndependentAcrossChromeInstances()
    {
        var independent = await WinUiThread.Run(static () =>
        {
            var first = new ModernWindowChrome();
            var second = new ModernWindowChrome();
            first.AppBarLeft.Add(new Microsoft.UI.Xaml.Controls.Button());
            first.AppBarRight.Add(new Microsoft.UI.Xaml.Controls.Button());
            first.MainMenu.Add(new Microsoft.UI.Xaml.Controls.Button());
            first.NavBar.Add(new Microsoft.UI.Xaml.Controls.Button());
            first.NavBarLeft.Add(new Microsoft.UI.Xaml.Controls.Button());
            first.StatusBar.Add(new Microsoft.UI.Xaml.Controls.TextBlock());
            first.ForegroundContent.Add(new Microsoft.UI.Xaml.Controls.TextBlock());
            return second.AppBarLeft.Count == 0 && second.AppBarRight.Count == 0
                && second.MainMenu.Count == 0 && second.NavBar.Count == 0
                && second.NavBarLeft.Count == 0 && second.StatusBar.Count == 0
                && second.ForegroundContent.Count == 0;
        });

        await Assert.That(independent).IsTrue();
    }

    /// <summary>Reads the active state of a group from the actual control template.</summary>
    /// <param name="chrome">The control whose template is inspected.</param>
    /// <param name="groupName">The visual state group name.</param>
    /// <param name="stateName">The expected active state name.</param>
    /// <returns>Whether the expected state is active.</returns>
    private static bool HasState(ModernWindowChrome chrome, string groupName, string stateName)
    {
        var root = TestWindow.Find<Microsoft.UI.Xaml.Controls.Border>(chrome, "WindowBorder");
        if (root is null)
        {
            return false;
        }

        foreach (var group in VisualStateManager.GetVisualStateGroups(root))
        {
            if (string.Equals(group.Name, groupName, StringComparison.Ordinal))
            {
                return string.Equals(group.CurrentState?.Name, stateName, StringComparison.Ordinal);
            }
        }

        return false;
    }
}

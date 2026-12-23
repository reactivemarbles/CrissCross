// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the filter of <see cref="NavigationVMBase"/>.</summary>
public sealed class NavigationVMBaseTests
{
    /// <summary>The filter is a case-sensitive part of the name. An item without a name always stays.</summary>
    /// <param name="name">The item name.</param>
    /// <param name="filter">The filter text.</param>
    /// <param name="expected">Whether the item stays visible.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("Home page", "page", true)]
    [Arguments("Home page", "Page", false)]
    [Arguments("Home page", "", true)]
    [Arguments("Home", "Settings", false)]
    [Arguments("", "Settings", true)]
    [Arguments(null, "Settings", true)]
    public async Task IsMatch_LooksForThePartOfTheName(string? name, string filter, bool expected) =>
        await Assert.That(NavigationVMBase.IsMatch(name, filter)).IsEqualTo(expected);

    /// <summary>A new filter hides the other items, and an empty filter shows them again.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Filter_HidesTheOtherItems()
    {
        var (filtered, cleared) = await WinUiThread.Run(static () =>
        {
            var item = new NavigationModel(null, []) { Name = "Home" };
            List<NavigationModel> items = [item];
            var control = new NavigationVMLeft { ItemsSource = items, Filter = "Settings" };
            var whileFiltered = item.Visibility;
            control.Filter = string.Empty;
            return (whileFiltered, item.Visibility);
        });

        await Assert.That(filtered).IsEqualTo(Visibility.Collapsed);
        await Assert.That(cleared).IsEqualTo(Visibility.Visible);
    }
}

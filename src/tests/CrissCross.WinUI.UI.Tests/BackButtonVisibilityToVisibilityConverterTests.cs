// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="BackButtonVisibilityToVisibilityConverter"/>.</summary>
public sealed class BackButtonVisibilityToVisibilityConverterTests
{
    /// <summary>Only a collapsed setting or another type hides the button.</summary>
    /// <param name="value">The setting.</param>
    /// <param name="expected">The expected visibility.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(NavigationViewBackButtonVisible.Visible, Visibility.Visible)]
    [Arguments(NavigationViewBackButtonVisible.Auto, Visibility.Visible)]
    [Arguments(NavigationViewBackButtonVisible.Collapsed, Visibility.Collapsed)]
    [Arguments("Visible", Visibility.Collapsed)]
    public async Task Convert_ShowsTheButton(object value, Visibility expected) =>
        await Assert.That(new BackButtonVisibilityToVisibilityConverter().Convert(value, typeof(Visibility), string.Empty, string.Empty))
            .IsEqualTo(expected);
}

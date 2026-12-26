// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="NavigationServiceExtensions"/>.</summary>
public sealed class NavigationServiceExtensionsTests
{
    /// <summary>Without a service there is nothing to change.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetPaneDisplayMode_WithoutAService_IsNull() =>
        await Assert.That(((INavigationService)null!).SetPaneDisplayMode(NavigationViewPaneDisplayMode.Top)).IsNull();
}

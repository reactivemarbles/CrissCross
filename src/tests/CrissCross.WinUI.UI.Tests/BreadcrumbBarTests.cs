// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the template of <see cref="BreadcrumbBar"/>.</summary>
public sealed class BreadcrumbBarTests
{
    /// <summary>An arrow separates the items.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Separator_ShowsTheIcon()
    {
        object? parent = null;
        await WinUiThread.Run(async () =>
        {
            var bar = new BreadcrumbBar();
            bar.Items.Add("First");
            bar.Items.Add("Second");
            await TestWindow.Show(bar, () =>
            {
                var item = (BreadcrumbBarItem)bar.ContainerFromIndex(0);
                parent = item.Icon is { } icon ? Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(icon) : null;
            });
        });

        await Assert.That(parent).IsNotNull();
    }
}

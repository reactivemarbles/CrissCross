// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how the <see cref="PageService"/> finds pages.</summary>
public sealed class PageServiceTests
{
    /// <summary>The page comes from the application's services.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetPage_ReturnsTheRegisteredPage()
    {
        var found = await WinUiThread.Run(static () =>
        {
            var page = new Page();
            var service = new PageService(new TestPageProvider(page));
            return ReferenceEquals(service.GetPage(typeof(Page)), page)
                && ReferenceEquals(service.GetPage(new PageNavigationRequest<Page>()), page);
        });

        await Assert.That(found).IsTrue();
    }

    /// <summary>A page that is not registered is not found, after the provider was asked for its type.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetPage_OfAnUnregisteredPage_IsNull()
    {
        var provider = new TestPageProvider(null);
        var service = new PageService(provider);

        await Assert.That(service.GetPage(typeof(Page))).IsNull();
        await Assert.That(provider.RequestedType).IsEqualTo(typeof(Page));
        await Assert.That(service.GetPage(new PageNavigationRequest<UserControl>())).IsNull();
        await Assert.That(provider.RequestedType).IsEqualTo(typeof(UserControl));
    }

    /// <summary>A type that cannot be shown is refused before the provider is asked.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetPage_OfAnotherType_Throws()
    {
        var provider = new TestPageProvider("page");
        var service = new PageService(provider);

        await Assert.That(() => service.GetPage(typeof(string))).Throws<InvalidOperationException>();
        await Assert.That(() => service.GetPage(new PageNavigationRequest<string>())).Throws<InvalidOperationException>();
        await Assert.That(provider.RequestedType).IsNull();
    }
}

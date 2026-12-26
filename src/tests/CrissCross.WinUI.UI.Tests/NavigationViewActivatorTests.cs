// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using NativePage = Microsoft.UI.Xaml.Controls.Page;
using NativePanel = Microsoft.UI.Xaml.Controls.Panel;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks page construction and context assignment during navigation.</summary>
public sealed class NavigationViewActivatorTests
{
    /// <summary>The context assigned to pages without a matching constructor.</summary>
    private const string PageContext = "Navigation context";

    /// <summary>Default page constructors work with optional services and contexts.</summary>
    /// <param name="useServices">Whether the shared provider is configured.</param>
    /// <param name="useContext">Whether to supply a data context.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, false)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments(true, true)]
    public async Task CreateInstance_DefaultPage_AssignsTheSuppliedContext(bool useServices, bool useContext)
    {
        var result = await WinUiThread.Run(() =>
        {
            var provider = new TestPageProvider(null);
            var page = NavigationViewActivator.CreateInstance(typeof(NativePage), useContext ? PageContext : null, useServices ? provider : null);
            return (IsPage: page is NativePage, Context: page?.DataContext, provider.RequestedType);
        });

        await Assert.That(result.IsPage).IsTrue();
        await Assert.That(result.Context).IsEqualTo(useContext ? PageContext : null);
        await Assert.That(result.RequestedType).IsNull();
    }

    /// <summary>A matching context constructor receives the navigation target directly.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CreateInstance_MatchingContextConstructor_SetsTheNavigationTarget()
    {
        var result = await WinUiThread.Run(static () =>
        {
            using var item = NavigationViewActivator.CreateInstance(typeof(NavigationViewItem), typeof(NativePage), null) as NavigationViewItem;
            return (Target: item?.TargetPageType, Context: item?.DataContext);
        });

        await Assert.That(result.Target).IsEqualTo(typeof(NativePage));
        await Assert.That(result.Context).IsNull();
    }

    /// <summary>A native abstract panel has no public constructor for page activation.</summary>
    /// <param name="useServices">Whether the shared provider is configured.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task CreateInstance_WithoutAPublicConstructor_Throws(bool useServices) =>
        await Assert.That(() => NavigationViewActivator.CreateInstance(typeof(NativePanel), null, useServices ? new TestPageProvider(null) : null))
            .Throws<InvalidOperationException>();

    /// <summary>A control with a required constructor argument can be created by resolving that argument as a service.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CreateInstance_ResolvesRequiredConstructorParameters()
    {
        var result = await WinUiThread.Run(static () =>
        {
            using var owner = new NumericPushButton();
            var provider = new TestPageProvider(owner);
            using var keypad = NavigationViewActivator.CreateInstance(typeof(NumberPad), PageContext, provider) as NumberPad;
            return (IsKeypad: keypad is not null, Context: keypad?.DataContext, provider.RequestedType);
        });

        await Assert.That(result.IsKeypad).IsTrue();
        await Assert.That(result.Context).IsEqualTo(PageContext);
        await Assert.That(result.RequestedType).IsEqualTo(typeof(INumberPadButton));
    }

    /// <summary>A control whose constructor arguments cannot be resolved fails before it is constructed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CreateInstance_WithAnUnresolvedConstructorParameter_Throws() =>
        await Assert.That(static () => NavigationViewActivator.CreateInstance(typeof(NumberPad), null, new TestPageProvider(null)))
            .Throws<InvalidOperationException>();

    /// <summary>Types outside the visual tree are refused before construction.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CreateInstance_NonElementType_Throws() =>
        await Assert.That(static () => NavigationViewActivator.CreateInstance(typeof(string))).Throws<InvalidCastException>();

    /// <summary>A null page type is refused before construction.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CreateInstance_NullType_Throws() =>
        await Assert.That(static () => NavigationViewActivator.CreateInstance(null!)).Throws<InvalidCastException>();
}

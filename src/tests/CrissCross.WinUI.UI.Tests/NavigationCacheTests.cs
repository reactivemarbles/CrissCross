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

/// <summary>Checks page reuse in <see cref="NavigationCache"/>.</summary>
public sealed class NavigationCacheTests
{
    /// <summary>A cached page is created once, and a page without caching is created on each visit.</summary>
    /// <param name="mode">The caching policy.</param>
    /// <param name="isReused">Whether the second visit gets the first page.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(NavigationCacheMode.Disabled, false)]
    [Arguments(NavigationCacheMode.Enabled, true)]
    [Arguments(NavigationCacheMode.Required, true)]
    public async Task Remember_FollowsTheMode(NavigationCacheMode mode, bool isReused)
    {
        var cache = new NavigationCache();

        var first = cache.Remember(typeof(string), mode, static () => new());
        var second = cache.Remember(typeof(string), mode, static () => new());

        await Assert.That(first).IsNotNull();
        await Assert.That(ReferenceEquals(first, second)).IsEqualTo(isReused);
    }

    /// <summary>Each page type has its own entry.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Remember_SeparatesTheTypes()
    {
        var cache = new NavigationCache();

        var first = cache.Remember(typeof(string), NavigationCacheMode.Enabled, static () => new());
        var second = cache.Remember(typeof(int), NavigationCacheMode.Enabled, static () => new());

        await Assert.That(ReferenceEquals(first, second)).IsFalse();
    }

    /// <summary>A missing type does not create a page.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Remember_WithoutAType_SkipsTheFactory()
    {
        var isCalled = false;

        var page = new NavigationCache().Remember(
            null,
            NavigationCacheMode.Enabled,
            () =>
            {
                isCalled = true;
                return new();
            });

        await Assert.That(page).IsNull();
        await Assert.That(isCalled).IsFalse();
    }

    /// <summary>A factory without a result runs again on the next visit.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Remember_DoesNotKeepAMissingPage()
    {
        var cache = new NavigationCache();

        var missing = cache.Remember(typeof(string), NavigationCacheMode.Enabled, static () => null);
        var page = cache.Remember(typeof(string), NavigationCacheMode.Enabled, static () => new());

        await Assert.That(missing).IsNull();
        await Assert.That(page).IsNotNull();
    }

    /// <summary>A factory can fill the cache itself.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Remember_AcceptsANestedVisit()
    {
        var cache = new NavigationCache();
        object? nested = null;

        var outer = cache.Remember(
            typeof(string),
            NavigationCacheMode.Enabled,
            () =>
            {
                nested = cache.Remember(typeof(int), NavigationCacheMode.Enabled, static () => new());
                return new();
            });

        await Assert.That(cache.Remember(typeof(string), NavigationCacheMode.Enabled, static () => new())).IsSameReferenceAs(outer);
        await Assert.That(cache.Remember(typeof(int), NavigationCacheMode.Enabled, static () => new())).IsSameReferenceAs(nested);
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which handler a <see cref="HandlerList{T}"/> returns while hosts open and close.</summary>
public sealed class HandlerListTests
{
    /// <summary>The handler that registers first.</summary>
    private const string FirstHandler = "first";

    /// <summary>The handler that registers second.</summary>
    private const string SecondHandler = "second";

    /// <summary>The first host stays current until it closes. Then the next one takes over.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Current_IsTheHandlerOfTheOldestHost()
    {
        var handlers = new HandlerList<string>();
        var first = new object();
        var second = new object();
        await Assert.That(handlers.Current).IsNull();

        await Assert.That(handlers.Set(first, FirstHandler)).IsTrue();
        await Assert.That(handlers.Set(second, SecondHandler)).IsTrue();
        await Assert.That(handlers.Current).IsEqualTo(FirstHandler);

        handlers.Remove(first);
        await Assert.That(handlers.Current).IsEqualTo(SecondHandler);

        handlers.Remove(second);
        await Assert.That(handlers.Current).IsNull();
    }

    /// <summary>A host that registers again replaces its handler and keeps its place.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Set_ForAKnownHost_ReplacesTheHandler()
    {
        var handlers = new HandlerList<string>();
        var first = new object();
        _ = handlers.Set(first, "old");
        _ = handlers.Set(new(), SecondHandler);

        await Assert.That(handlers.Set(first, "new")).IsFalse();
        await Assert.That(handlers.Current).IsEqualTo("new");
    }

    /// <summary>Hosts are told apart by reference, even if they are equal.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Set_ForEqualHosts_KeepsBoth()
    {
        var handlers = new HandlerList<string>();
        var first = new string('a', 1);
        var second = new string('a', 1);

        await Assert.That(handlers.Set(first, FirstHandler)).IsTrue();
        await Assert.That(handlers.Set(second, SecondHandler)).IsTrue();
        handlers.Remove(first);

        await Assert.That(handlers.Current).IsEqualTo(SecondHandler);
    }

    /// <summary>A missing handler is refused.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Set_WithoutAHandler_Throws() =>
        await Assert.That(static () => new HandlerList<string>().Set(new(), null!)).Throws<ArgumentNullException>();

    /// <summary>A host that never registered can be removed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Remove_OfAnUnknownHost_ChangesNothing()
    {
        var handlers = new HandlerList<string>();
        _ = handlers.Set(new(), FirstHandler);

        handlers.Remove(new());

        await Assert.That(handlers.Current).IsEqualTo(FirstHandler);
    }

    /// <summary>The oldest host that matches is found.</summary>
    /// <param name="prefix">The start of the host.</param>
    /// <param name="expected">The expected handler.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("b", SecondHandler)]
    [Arguments("a", FirstHandler)]
    [Arguments("c", null)]
    public async Task Find_ReturnsTheFirstMatch(string prefix, string? expected)
    {
        var handlers = new HandlerList<string>();
        _ = handlers.Set("a1", FirstHandler);
        _ = handlers.Set("b1", SecondHandler);
        _ = handlers.Set("b2", "third");

        var found = handlers.Find(prefix, static (host, state) => ((string)host).StartsWith(state, StringComparison.Ordinal));

        await Assert.That(found).IsEqualTo(expected);
    }
}

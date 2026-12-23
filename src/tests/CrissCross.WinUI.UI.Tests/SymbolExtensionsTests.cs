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

/// <summary>Checks the icons and characters of <see cref="SymbolExtensions"/>.</summary>
public sealed class SymbolExtensionsTests
{
    /// <summary>Every icon has the one character that its number names, also beyond the first 65536 characters.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetString_IsTheNumberedCharacter()
    {
        await Assert.That(Array.TrueForAll(
            Enum.GetValues<SymbolRegular>(),
            static icon => icon == SymbolRegular.Empty || icon.GetString() == char.ConvertFromUtf32((int)icon))).IsTrue();
        await Assert.That(Array.TrueForAll(
            Enum.GetValues<SymbolFilled>(),
            static icon => icon == SymbolFilled.Empty || icon.GetString() == char.ConvertFromUtf32((int)icon))).IsTrue();
    }

    /// <summary>The empty icon has no character.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetString_OfTheEmptyIcon_IsEmpty()
    {
        await Assert.That(SymbolRegular.Empty.GetString()).IsEmpty();
        await Assert.That(SymbolFilled.Empty.GetString()).IsEmpty();
    }

    /// <summary>An icon has the same name in both styles.</summary>
    /// <param name="regular">The regular icon.</param>
    /// <param name="filled">The filled icon.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(SymbolRegular.Home24, SymbolFilled.Home24)]
    [Arguments(SymbolRegular.DocumentDataLink20, SymbolFilled.DocumentDataLink20)]
    public async Task Swap_KeepsTheName(SymbolRegular regular, SymbolFilled filled)
    {
        await Assert.That(regular.Swap()).IsEqualTo(filled);
        await Assert.That(filled.Swap()).IsEqualTo(regular);
    }
}

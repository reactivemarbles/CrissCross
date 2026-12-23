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

/// <summary>Checks the initials from <see cref="InitialsGeneratorExtensions"/>.</summary>
public sealed class InitialsGeneratorExtensionsTests
{
    /// <summary>The initials come from the first and the last word.</summary>
    /// <param name="name">The display name.</param>
    /// <param name="expected">The expected initials.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("John Smith", "JS")]
    [Arguments("john smith", "JS")]
    [Arguments("John Middle Smith", "JS")]
    [Arguments("John", "J")]
    [Arguments("  John   Smith  ", "JS")]
    [Arguments("John Smith (OSG)", "JS")]
    [Arguments("John Smith [Team]", "JS")]
    [Arguments("John Smith {1}", "JS")]
    [Arguments("John Smith OSG)", "JO")]
    [Arguments("John -Smith", "JS")]
    [Arguments("\"John\" @Smith", "JS")]
    [Arguments("--- Smith", "-S")]
    [Arguments("Iva\u0301n E\u0301lan", "IE\u0301")]
    [Arguments("Иван Петров", "ИП")]
    public async Task InitialsFromDisplayName_UsesTheFirstAndLastWord(string name, string expected) =>
        await Assert.That(name.InitialsFromDisplayName()).IsEqualTo(expected);

    /// <summary>A name without usable letters has no initials.</summary>
    /// <param name="name">The display name.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("(OSG)")]
    [Arguments("山田 太郎")]
    [Arguments("محمد علي")]
    [Arguments("\u2603\u2603\u2603")]
    public async Task InitialsFromDisplayName_IsEmptyForOtherNames(string name) =>
        await Assert.That(name.InitialsFromDisplayName()).IsEqualTo(string.Empty);

    /// <summary>Each character belongs to one character set.</summary>
    /// <param name="character">The character.</param>
    /// <param name="expected">The number of the expected character set.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments('A', (int)CharacterType.Standard)]
    [Arguments('é', (int)CharacterType.Standard)]
    [Arguments('Ж', (int)CharacterType.Standard)]
    [Arguments('Ω', (int)CharacterType.Symbolic)]
    [Arguments('山', (int)CharacterType.Symbolic)]
    [Arguments('ا', (int)CharacterType.Glyph)]
    [Arguments('ก', (int)CharacterType.Glyph)]
    [Arguments('\u2603', (int)CharacterType.Other)]
    [Arguments('\0', (int)CharacterType.Other)]
    public async Task GetCharacterType_FindsTheSetOfACharacter(char character, int expected) =>
        await Assert.That((int)character.GetCharacterType()).IsEqualTo(expected);

    /// <summary>The first three characters decide, up to an end marker, and glyphs go first.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The number of the expected character set.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("", (int)CharacterType.Other)]
    [Arguments("abc", (int)CharacterType.Standard)]
    [Arguments("ab山", (int)CharacterType.Symbolic)]
    [Arguments("山aا", (int)CharacterType.Glyph)]
    [Arguments("abcا", (int)CharacterType.Standard)]
    [Arguments("a\0ا", (int)CharacterType.Standard)]
    [Arguments("a\uFEFFا", (int)CharacterType.Standard)]
    public async Task GetCharacterType_ReadsTheStartOfText(string text, int expected) =>
        await Assert.That((int)text.GetCharacterType()).IsEqualTo(expected);

    /// <summary>A range past the end returns the text that is there.</summary>
    /// <param name="start">The start.</param>
    /// <param name="length">The length.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 2, "ab")]
    [Arguments(1, 9, "bcd")]
    [Arguments(4, 1, "")]
    [Arguments(5, 1, "")]
    public async Task SafeSubstring_StopsAtTheEnd(int start, int length, string expected) =>
        await Assert.That("abcd".SafeSubstring(start, length)).IsEqualTo(expected);

    /// <summary>Without a length, the text runs to the end.</summary>
    /// <param name="start">The start.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(2, "cd")]
    [Arguments(5, "")]
    public async Task SafeSubstring_ReadsToTheEnd(int start, string expected) =>
        await Assert.That("abcd".SafeSubstring(start)).IsEqualTo(expected);
}

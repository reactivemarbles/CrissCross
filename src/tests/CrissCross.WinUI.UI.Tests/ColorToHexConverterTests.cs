// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the hexadecimal text of <see cref="ColorToHexConverter"/>.</summary>
public sealed class ColorToHexConverterTests
{
    /// <summary>Only hexadecimal digits stay, in upper case.</summary>
    /// <param name="text">The typed text.</param>
    /// <param name="expected">The expected digits.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("#ff00Aa", "FF00AA")]
    [Arguments("0x12 g9", "0129")]
    [Arguments("/:@G`", "")]
    [Arguments("", "")]
    public async Task KeepHexDigits_RemovesOtherCharacters(string text, string expected) =>
        await Assert.That(ColorToHexConverter.KeepHexDigits(text)).IsEqualTo(expected);

    /// <summary>The text has two digits for each of red, green and blue.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertNoAlpha_LeavesOutTheOpacity() =>
        await Assert.That(ColorToHexConverter.ConvertNoAlpha(Color.FromArgb(0x80, 1, 0xAB, 0))).IsEqualTo("#01AB00");

    /// <summary>A missing value is an error.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NoAlpha_WithoutAValue_Throws()
    {
        await Assert.That(static () => ColorToHexConverter.ConvertNoAlpha(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ColorToHexConverter.ConvertBackNoAlpha(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Short and full forms are colors. Opacity needs the option, and text without digits is no color.</summary>
    /// <param name="text">The typed text.</param>
    /// <param name="showAlpha">Whether the text can include the opacity.</param>
    /// <param name="expected">The expected color as text, or null for no color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("#1a2", true, "#FF11AA22")]
    [Arguments("#81a2", true, "#8811AA22")]
    [Arguments("#010203", true, "#FF010203")]
    [Arguments("80010203", true, "#80010203")]
    [Arguments("#zz", true, null)]
    [Arguments("#1a2", false, "#FF11AA22")]
    [Arguments("#010203", false, "#FF010203")]
    [Arguments("#81a2", false, null)]
    [Arguments("80010203", false, null)]
    public async Task ConvertBack_ReadsTheColor(string text, bool showAlpha, string? expected)
    {
        var color = await WinUiThread.Run(() =>
            new ColorToHexConverter { ShowAlpha = showAlpha }.ConvertBack(text, typeof(Color), string.Empty, string.Empty) as Color?);

        await Assert.That(color?.ToString()).IsEqualTo(expected);
    }
}

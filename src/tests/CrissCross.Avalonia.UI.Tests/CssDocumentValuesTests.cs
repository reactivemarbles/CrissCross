// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks lengths and colors written in CSS are read.</summary>
public sealed class CssDocumentValuesTests
{
    /// <summary>The largest difference allowed between two lengths.</summary>
    private const double Tolerance = 1E-9;

    /// <summary>Checks a length is turned into pixels.</summary>
    /// <param name="text">The CSS length.</param>
    /// <param name="inherited">The font size of the parent, or -1 without one.</param>
    /// <param name="expected">The length in pixels.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("12", -1, 12)]
    [Arguments(" 12PX ", -1, 12)]
    [Arguments("72pt", -1, 96)]
    [Arguments("2pc", -1, 32)]
    [Arguments("1in", -1, 96)]
    [Arguments("2.54cm", -1, 96)]
    [Arguments("25.4mm", -1, 96)]
    [Arguments("150%", 20, 30)]
    [Arguments("150%", -1, 21)]
    [Arguments("2em", 20, 40)]
    [Arguments("2em", -1, 28)]
    [Arguments("2rem", 20, 28)]
    public async Task Length_IsReadInPixels(string text, double inherited, double expected)
    {
        var length = CssDocumentValues.ParseLength(text, inherited < 0 ? null : inherited);
        await Assert.That(length!.Value).IsEqualTo(expected).Within(Tolerance);
    }

    /// <summary>Checks text that is not a usable length is refused.</summary>
    /// <param name="text">The text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("auto")]
    [Arguments("0")]
    [Arguments("-3px")]
    [Arguments("px")]
    [Arguments("NaN")]
    [Arguments("1e400px")]
    [Arguments("1e308in")]
    public async Task UnusableLength_IsRefused(string text) => await Assert.That(CssDocumentValues.ParseLength(text, null)).IsNull();

    /// <summary>Checks the ways to write a color all work.</summary>
    /// <param name="text">The CSS color.</param>
    /// <param name="expected">The color as a hex number.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("red", "#FFFF0000")]
    [Arguments("#102030", "#FF102030")]
    [Arguments("rgb(16, 32, 48)", "#FF102030")]
    [Arguments("RGB(16,32,48)", "#FF102030")]
    [Arguments("rgba(16, 32, 48, 0)", "#00102030")]
    [Arguments("rgba(16, 32, 48, 100%)", "#FF102030")]
    [Arguments("rgb(100%, 0%, 20%)", "#FFFF0033")]
    [Arguments("rgb(300, -5, 48)", "#FFFF0030")]
    [Arguments("rgb(15.6, 32, 48)", "#FF102030")]
    public async Task Color_IsRead(string text, string expected)
    {
        await Assert.That(CssDocumentValues.TryParseColor(text, out var color)).IsTrue();
        await Assert.That(color).IsEqualTo(Color.Parse(expected));
    }

    /// <summary>Checks text that is not a color is refused.</summary>
    /// <param name="text">The text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("nothing")]
    [Arguments("rgb(1, 2, 3")]
    [Arguments("url(1, 2, 3)")]
    [Arguments("rgb(1, 2)")]
    [Arguments("rgb(1, 2, 3, 4, 5)")]
    [Arguments("rgb(1, two, 3)")]
    [Arguments("rgb(1, NaN, 3)")]
    public async Task OtherText_IsNotAColor(string text) => await Assert.That(CssDocumentValues.TryParseColor(text, out _)).IsFalse();
}

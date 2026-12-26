// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Windows.Foundation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="NumberPadEntry"/>.</summary>
public sealed class NumberPadEntryTests
{
    /// <summary>The height of the owner of the pad.</summary>
    private const double OwnerHeight = 20D;

    /// <summary>The size of the window.</summary>
    private static readonly Size Window = new(800D, 600D);

    /// <summary>The size of the pad.</summary>
    private static readonly Size Pad = new(200D, 300D);

    /// <summary>A digit goes to the end and replaces a lone zero.</summary>
    /// <param name="text">The text so far.</param>
    /// <param name="digit">The digit.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("", "5", "5")]
    [Arguments("0", "5", "5")]
    [Arguments("0", "0", "0")]
    [Arguments("-0", "5", "-5")]
    [Arguments("-", "5", "-5")]
    [Arguments("0.", "0", "0.0")]
    [Arguments("12", "0", "120")]
    public async Task AppendDigit_ReplacesALoneZero(string text, string digit, string expected) =>
        await Assert.That(NumberPadEntry.AppendDigit(text, digit)).IsEqualTo(expected);

    /// <summary>The text gets one separator, with a zero before it when there is no digit.</summary>
    /// <param name="text">The text so far.</param>
    /// <param name="separator">The separator.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("12", ".", "12.")]
    [Arguments("12", ",", "12,")]
    [Arguments("1.2", ".", "1.2")]
    [Arguments("", ".", "0.")]
    [Arguments("-", ",", "-0,")]
    public async Task AppendSeparator_AddsItOnce(string text, string separator, string expected) =>
        await Assert.That(NumberPadEntry.AppendSeparator(text, separator)).IsEqualTo(expected);

    /// <summary>The minus sign is added or taken away.</summary>
    /// <param name="text">The text so far.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("5", "-5")]
    [Arguments("-5", "5")]
    [Arguments("", "-0")]
    [Arguments("-", "")]
    public async Task ToggleSign_ChangesTheSign(string text, string expected) => await Assert.That(NumberPadEntry.ToggleSign(text)).IsEqualTo(expected);

    /// <summary>Only a finite number is read.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The expected number.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("1.5", 1.5D)]
    [Arguments("-0.", 0D)]
    [Arguments("1,000", 1000D)]
    [Arguments("", null)]
    [Arguments("-", null)]
    [Arguments("NaN", null)]
    [Arguments("1e999", null)]
    public async Task Parse_ReadsAFiniteNumber(string text, double? expected) =>
        await Assert.That(NumberPadEntry.Parse(text, CultureInfo.InvariantCulture)).IsEqualTo(expected);

    /// <summary>The limits are part of the range, and a missing limit accepts everything.</summary>
    /// <param name="value">The number.</param>
    /// <param name="minimum">The minimum.</param>
    /// <param name="maximum">The maximum.</param>
    /// <param name="expected">Whether the number is accepted.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(5D, 0D, 10D, true)]
    [Arguments(0D, 0D, 10D, true)]
    [Arguments(10D, 0D, 10D, true)]
    [Arguments(-1D, 0D, 10D, false)]
    [Arguments(11D, 0D, 10D, false)]
    [Arguments(11D, 0D, null, true)]
    [Arguments(-1D, null, 10D, true)]
    [Arguments(null, null, null, false)]
    public async Task IsInRange_ChecksBothLimits(double? value, double? minimum, double? maximum, bool expected) =>
        await Assert.That(NumberPadEntry.IsInRange(value, minimum, maximum)).IsEqualTo(expected);

    /// <summary>The pad starts with the accepted number nearest to zero.</summary>
    /// <param name="minimum">The minimum.</param>
    /// <param name="maximum">The maximum.</param>
    /// <param name="expected">The expected number.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(null, null, 0D)]
    [Arguments(-5D, 5D, 0D)]
    [Arguments(3D, 5D, 3D)]
    [Arguments(-5D, -3D, -3D)]
    [Arguments(3D, null, 3D)]
    public async Task GetInitialValue_IsNearestToZero(double? minimum, double? maximum, double expected) =>
        await Assert.That(NumberPadEntry.GetInitialValue(minimum, maximum)).IsEqualTo(expected);

    /// <summary>The pad is right of its owner, or left of it without space, and never outside the top left of the window.</summary>
    /// <param name="ownerX">The left edge of the owner.</param>
    /// <param name="ownerY">The top edge of the owner.</param>
    /// <param name="ownerWidth">The width of the owner.</param>
    /// <param name="x">The expected left edge.</param>
    /// <param name="y">The expected top edge.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(100D, 200D, 50D, 160D, 100D)]
    [Arguments(530D, 200D, 50D, 590D, 100D)]
    [Arguments(531D, 200D, 50D, 331D, 100D)]
    [Arguments(700D, 200D, 50D, 500D, 100D)]
    [Arguments(50D, 200D, 700D, 0D, 100D)]
    [Arguments(100D, 50D, 50D, 160D, 0D)]
    [Arguments(100D, 590D, 50D, 160D, 290D)]
    [Arguments(900D, 200D, 50D, 590D, 100D)]
    public async Task GetPosition_StaysInTheWindow(double ownerX, double ownerY, double ownerWidth, double x, double y)
    {
        Rect owner = new(ownerX, ownerY, ownerWidth, OwnerHeight);

        await Assert.That(NumberPadEntry.GetPosition(owner, Window, Pad)).IsEqualTo(new(x, y));
    }
}

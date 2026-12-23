// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the text of <see cref="ColorComponentToTextConverter"/>.</summary>
public sealed class ColorComponentToTextConverterTests
{
    /// <summary>The largest component of the tests.</summary>
    private const double Maximum = 100D;

    /// <summary>A component is text with a decimal point, and another type is no text.</summary>
    /// <param name="value">The component.</param>
    /// <param name="format">The number format.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(127.4D, "F0", "127")]
    [Arguments(0.256D, "F2", "0.26")]
    [Arguments(127, "F0", "")]
    [Arguments(null, "F0", "")]
    public async Task Convert_FormatsTheComponent(object? value, string format, string expected)
    {
        var converter = new ColorComponentToTextConverter { Format = format };

        await Assert.That(converter.Convert(value!, typeof(string), string.Empty, string.Empty)).IsEqualTo(expected);
    }

    /// <summary>Text becomes a component in range. A comma works as a decimal point.</summary>
    /// <param name="text">The text.</param>
    /// <param name="isNumber">Whether the text is a number.</param>
    /// <param name="expected">The expected component.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("12.5", true, 12.5D)]
    [Arguments("12,5", true, 12.5D)]
    [Arguments(" 7 ", true, 7D)]
    [Arguments("-3", true, 0D)]
    [Arguments("100.1", true, Maximum)]
    [Arguments("NaN", false, 0D)]
    [Arguments("red", false, 0D)]
    [Arguments("", false, 0D)]
    [Arguments(null, false, 0D)]
    public async Task TryParse_LimitsTheNumber(string? text, bool isNumber, double expected)
    {
        var isParsed = ColorComponentToTextConverter.TryParse(text, Maximum, out var component);

        await Assert.That(isParsed).IsEqualTo(isNumber);
        await Assert.That(component).IsEqualTo(expected);
    }

    /// <summary>The largest component is 255 unless the converter has another maximum.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertBack_UsesTheMaximum()
    {
        const string text = "300";
        var byDefault = new ColorComponentToTextConverter().ConvertBack(text, typeof(double), string.Empty, string.Empty);
        var limited = new ColorComponentToTextConverter { Maximum = Maximum }.ConvertBack(text, typeof(double), string.Empty, string.Empty);

        await Assert.That(byDefault).IsEqualTo((double)byte.MaxValue);
        await Assert.That(limited).IsEqualTo(Maximum);
    }
}

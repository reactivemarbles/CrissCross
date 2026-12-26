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

/// <summary>Checks the <see cref="RangeConstrainedDoubleToDoubleConverter"/>.</summary>
public sealed class RangeConstrainedDoubleToDoubleConverterTests
{
    /// <summary>Entered text is limited to the range from 0 to 10. Other text is refused.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The expected number, or null when the text is refused.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("4,5", 4.5D)]
    [Arguments("4.5", 4.5D)]
    [Arguments("12", 10D)]
    [Arguments("-3", 0D)]
    [Arguments("text", null)]
    public async Task ConvertBack_LimitsTheNumber(string text, double? expected)
    {
        const double maximum = 10D;

        var number = await WinUiThread.Run(() =>
        {
            var converter = new RangeConstrainedDoubleToDoubleConverter { Min = 0D, Max = maximum };
            return converter.ConvertBack(text, typeof(double), string.Empty, string.Empty) as double?;
        });

        await Assert.That(number).IsEqualTo(expected);
    }
}

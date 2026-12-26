// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks reading changes through the gauge's shared property contract.</summary>
public sealed class CircularGaugeTests
{
    /// <summary>CLR and dependency-property updates both refresh the formatted reading.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReadingUpdatesRefreshTextThroughBothPropertyPaths()
    {
        const double InitialReading = 12.345;
        const double UpdatedReading = 7.25;
        string? valueText = null;
        await WinUiThread.Run(async () =>
        {
            const int DefaultDecimals = 2;
            var gauge = new CircularGauge();
            await Assert.That(gauge.Value).IsEqualTo(0D);
            await Assert.That(gauge.Decimals).IsEqualTo(DefaultDecimals);

            gauge.Value = InitialReading;
            await Assert.That(gauge.ValueText).IsEqualTo(InitialReading.ToString("F2", CultureInfo.CurrentCulture));

            gauge.Decimals = 1;
            await Assert.That(gauge.ValueText).IsEqualTo(InitialReading.ToString("F1", CultureInfo.CurrentCulture));

            gauge.SetValue(CircularGauge.ValueProperty, UpdatedReading);
            await Assert.That(gauge.Value).IsEqualTo(UpdatedReading);
            valueText = gauge.ValueText;
        });
        await Assert.That(valueText).IsEqualTo(UpdatedReading.ToString("F1", CultureInfo.CurrentCulture));
    }
}

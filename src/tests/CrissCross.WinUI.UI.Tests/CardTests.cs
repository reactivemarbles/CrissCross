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

/// <summary>Checks optional card content availability.</summary>
public sealed class CardTests
{
    /// <summary>Header and footer availability follow nullness independently, including empty text.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Content_TracksHeaderAndFooterPresence()
    {
        var observed = false;
        await WinUiThread.Run(async () =>
        {
            var card = new Card();
            await Assert.That(card.HasHeader).IsFalse();
            await Assert.That(card.HasFooter).IsFalse();
            card.Header = string.Empty;
            card.Footer = "footer";
            await Assert.That(card.HasHeader).IsTrue();
            await Assert.That(card.HasFooter).IsTrue();
            await Assert.That(card.Header).IsEqualTo(string.Empty);
            await Assert.That(card.Footer).IsEqualTo("footer");
            _ = card.ApplyTemplate();
            card.Header = null;
            await Assert.That(card.HasHeader).IsFalse();
            await Assert.That(card.HasFooter).IsTrue();
            card.Footer = null;
            observed = card.HasFooter;
        });
        await Assert.That(observed).IsFalse();
    }
}

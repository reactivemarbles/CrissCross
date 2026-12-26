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

/// <summary>Checks the rules of <see cref="ThumbRate"/>.</summary>
public sealed class ThumbRateTests
{
    /// <summary>A click selects a thumb, and a second click clears it.</summary>
    /// <param name="current">The current state.</param>
    /// <param name="clicked">The clicked thumb.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ThumbRateState.None, ThumbRateState.Liked, ThumbRateState.Liked)]
    [Arguments(ThumbRateState.None, ThumbRateState.Disliked, ThumbRateState.Disliked)]
    [Arguments(ThumbRateState.Liked, ThumbRateState.Liked, ThumbRateState.None)]
    [Arguments(ThumbRateState.Disliked, ThumbRateState.Disliked, ThumbRateState.None)]
    [Arguments(ThumbRateState.Liked, ThumbRateState.Disliked, ThumbRateState.Disliked)]
    public async Task Toggle_SelectsOrClearsTheThumb(ThumbRateState current, ThumbRateState clicked, ThumbRateState expected) =>
        await Assert.That(ThumbRate.Toggle(current, clicked)).IsEqualTo(expected);

    /// <summary>The thumbs have the color of the control and not the color of a button.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Foreground_ReachesTheButtons()
    {
        var isSame = false;
        await WinUiThread.Run(async () =>
        {
            var rate = new ThumbRate { Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Red) };
            await TestWindow.Show(rate, () => isSame = ReferenceEquals(TestWindow.Find<Button>(rate, "PART_LikeButton")?.Foreground, rate.Foreground));
        });

        await Assert.That(isSame).IsTrue();
    }
}

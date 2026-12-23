// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the templates of the expanders.</summary>
public sealed class ExpanderTests
{
    /// <summary>The angle of the arrow while the content is visible.</summary>
    private const double ExpandedAngle = 180D;

    /// <summary>The arrow turns when the expander opens and turns back when it closes.</summary>
    /// <param name="isCard">Whether to check <see cref="CardExpander"/> and not <see cref="Microsoft.UI.Xaml.Controls.Expander"/>.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Chevron_FollowsTheContent(bool isCard)
    {
        var isUp = false;
        var isDown = false;
        await WinUiThread.Run(async () =>
        {
            var expander = isCard ? new CardExpander() : new Microsoft.UI.Xaml.Controls.Expander();
            expander.Header = "Header";
            expander.Content = "Content";
            expander.IsExpanded = true;
            await TestWindow.Show(expander, async () =>
            {
                var rotation = TestWindow.Find<Microsoft.UI.Xaml.Controls.Grid>(expander, "ChevronGrid")?.RenderTransform as RotateTransform;
                isUp = await TestWindow.WaitUntil(() => rotation?.Angle is ExpandedAngle);
                expander.IsExpanded = false;
                isDown = await TestWindow.WaitUntil(() => rotation?.Angle is 0D);
            });
        });

        await Assert.That(isUp).IsTrue();
        await Assert.That(isDown).IsTrue();
    }
}

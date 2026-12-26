// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Frame = Microsoft.UI.Xaml.Controls.Frame;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="FrameExtensions"/>.</summary>
public sealed class FrameExtensionsTests
{
    /// <summary>Clearing native history retains the active element and its context.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CleanNavigation_PreservesTheCurrentContentAndContext()
    {
        var finalContext = new object();
        await WinUiThread.Run(async () =>
        {
            var frame = new Frame();
            var context = new object();
            var page = new Microsoft.UI.Xaml.Controls.Page { DataContext = context };
            frame.Content = page;
            frame.BackStack.Add(new(typeof(Microsoft.UI.Xaml.Controls.Page), null, null));
            frame.BackStack.Add(new(typeof(Microsoft.UI.Xaml.Controls.Page), "previous", null));
            await TestWindow.Show(frame, async () =>
            {
                await Assert.That(frame.ContentDataContext).IsEqualTo(context);
                await Assert.That(frame.CanGoBack).IsTrue();
                frame.CleanNavigation();
                await Assert.That(frame.BackStack.Count).IsEqualTo(0);
                await Assert.That(frame.CanGoBack).IsFalse();
                await Assert.That(frame.Content).IsEqualTo(page);
                await Assert.That(frame.ContentDataContext).IsEqualTo(context);
                frame.CleanNavigation();
                frame.Content = null;
                finalContext = frame.ContentDataContext;
            });
        });

        await Assert.That(finalContext).IsNull();
    }

    /// <summary>A missing frame has no data and no history.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Members_WithoutAFrame_DoNothing()
    {
        const Frame missing = null!;

        await Assert.That(missing.ContentDataContext).IsNull();
        await Assert.That(static () => missing.CleanNavigation()).ThrowsNothing();
    }
}

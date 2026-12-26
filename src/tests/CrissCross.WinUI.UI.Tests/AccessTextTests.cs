// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Documents;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks access key ownership as text enters and leaves the native visual tree.</summary>
public sealed class AccessTextTests
{
    /// <summary>Editing and removing a loaded label updates and releases its owner's access key.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TextChanges_UpdateAndReleaseTheOwnersKey()
    {
        const int ExpectedInlineCount = 3;
        var completed = false;
        await WinUiThread.Run(async () =>
        {
            var text = new AccessText { Text = "Sa_ve" };
            var owner = new Microsoft.UI.Xaml.Controls.Button { Content = text };
            await TestWindow.Show(owner, async () =>
            {
                await Assert.That(owner.AccessKey).IsEqualTo("V");
                await Assert.That(text.AccessKeyText).IsEqualTo("V");
                await Assert.That(text.Inlines.Count).IsEqualTo(ExpectedInlineCount);
                await Assert.That(((Run)text.Inlines[0]).Text).IsEqualTo("Sa");
                await Assert.That(((Run)text.Inlines[1]).Text).IsEqualTo("v");
                await Assert.That(((Run)text.Inlines[2]).Text).IsEqualTo("e");
                text.Text = "_Open";
                await Assert.That(owner.AccessKey).IsEqualTo("O");
                text.Text = "Plain";
                await Assert.That(owner.AccessKey).IsEqualTo(string.Empty);
                await Assert.That(text.AccessKeyText).IsEqualTo(string.Empty);
                text.Text = "Clos_e";
                await Assert.That(owner.AccessKey).IsEqualTo("E");
                owner.Content = null;
                completed = await TestWindow.WaitUntil(() => !text.IsLoaded && string.IsNullOrEmpty(owner.AccessKey));
            });
        });

        await Assert.That(completed).IsTrue();
    }

    /// <summary>A label preserves a key already supplied by its owner and can attach after reparenting.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Reparenting_PreservesExplicitKeysAndAcquiresAnAvailableOwner()
    {
        var completed = false;
        await WinUiThread.Run(async () =>
        {
            var text = new AccessText { Text = "_File" };
            var first = new Microsoft.UI.Xaml.Controls.Button { Content = text, AccessKey = "X" };
            var second = new Microsoft.UI.Xaml.Controls.Button();
            var panel = new Microsoft.UI.Xaml.Controls.StackPanel { Children = { first, second } };
            await TestWindow.Show(panel, async () =>
            {
                await Assert.That(first.AccessKey).IsEqualTo("X");
                first.Content = null;
                _ = await TestWindow.WaitUntil(() => !text.IsLoaded);
                second.Content = text;
                var attached = await TestWindow.WaitUntil(() => second.AccessKey == "F");
                await Assert.That(attached).IsTrue();
                await Assert.That(first.AccessKey).IsEqualTo("X");
                completed = second.AccessKey == "F";
            });
        });

        await Assert.That(completed).IsTrue();
    }
}

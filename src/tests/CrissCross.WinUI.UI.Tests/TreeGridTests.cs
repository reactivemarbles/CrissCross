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

/// <summary>Checks tree grid headers and realized row containers.</summary>
public sealed class TreeGridTests
{
    /// <summary>The expected test value.</summary>
    private const int ExpectedHeaderCount = 2;

    /// <summary>The loaded grid projects its headers and realizes rows using its own container type.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Items_RealizesRowsAndTracksHeaderCollection()
    {
        var observed = 0;
        await WinUiThread.Run(async () =>
        {
            var grid = new TreeGrid();
            var name = new TreeGridHeader { Title = "Name" };
            grid.Headers.Add(name);
            grid.Items.Add("Ada");
            await TestWindow.Show(grid, async () =>
            {
                var headers = await Assert.That(TestWindow.Find<Microsoft.UI.Xaml.Controls.ItemsControl>(grid, "PART_Headers")).IsNotNull();
                await Assert.That(headers.ItemsSource).IsSameReferenceAs(grid.Headers);
                await Assert.That(headers.Items.Count).IsEqualTo(1);
                await Assert.That(await TestWindow.WaitUntil(() => grid.ContainerFromIndex(0) is TreeGridItem)).IsTrue();
                grid.Headers.Add(new TreeGridHeader { Title = "Role" });
                await Assert.That(headers.Items.Count).IsEqualTo(ExpectedHeaderCount);
                _ = grid.Headers.Remove(name);
                await Assert.That(headers.Items.Count).IsEqualTo(1);
                grid.Items.Clear();
                observed = grid.Items.Count;
            });
        });
        await Assert.That(observed).IsEqualTo(0);
    }
}

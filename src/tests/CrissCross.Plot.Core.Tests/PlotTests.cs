// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a plot can be edited on one thread while another draws it, as happens when a control has its own render thread.</summary>
public sealed partial class PlotTests
{
    /// <summary>The size of a picture in pixels.</summary>
    private const int ImageSize = 60;

    /// <summary>The number of pictures drawn while the plot is edited.</summary>
    private const int DrawingCount = 150;

    /// <summary>The number of items that stay on the plot.</summary>
    private const int ItemCount = 20;

    /// <summary>The number of threads that add items together.</summary>
    private const int ThreadCount = 8;

    /// <summary>Checks items can be added, moved and removed during drawing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_CanChangeDuringDrawing()
    {
        using Plot plot = new();
        for (var i = 0; i < ItemCount; i++)
        {
            _ = plot.Add.Marker(i, i);
        }

        await DrawWhile(plot, () =>
        {
            var marker = plot.Add.Marker(1, 1);
            _ = plot.Add.Text("Note", 1, 1);
            plot.MoveToBack(marker);
            plot.MoveToFront(marker);
            plot.Remove(marker);
            plot.Remove<Text>();
        });

        await Assert.That(plot.PlottableList.Count).IsEqualTo(ItemCount);
    }

    /// <summary>Checks axes and panels can be added and removed during drawing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Axes_CanChangeDuringDrawing()
    {
        using Plot plot = new();
        _ = plot.Add.Marker(1, 1);
        var panelCount = plot.Axes.GetPanels().Length;

        await DrawWhile(plot, () =>
        {
            var right = plot.Axes.AddRightAxis();
            var top = plot.Axes.AddTopAxis();
            _ = plot.Axes.NumericTicksBottom();
            plot.Axes.Remove(right);
            plot.Axes.Remove(top);
        });

        await Assert.That(plot.Axes.GetPanels().Length).IsEqualTo(panelCount);
    }

    /// <summary>Checks a new range waits for the drawing in progress, which would otherwise scale over it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_AreKeptWhenSetDuringDrawing()
    {
        const double Left = -3;
        const double Right = 9;
        using Plot plot = new();
        using ManualResetEventSlim drawing = new();
        using ManualResetEventSlim asked = new();
        _ = plot.Add.Marker(1, 1);
        plot.Axes.ContinuouslyAutoscale = true;
        plot.Axes.ContinuousAutoscaleAction = pack =>
        {
            drawing.Set();

            // Without the lock the new range is set at once, and the scaling below replaces it.
            _ = asked.Wait(TimeSpan.FromMilliseconds(ImageSize));
            pack.Plot.Axes.AutoScale();
        };

        var picture = Task.Run(() => plot.RenderInMemory());
        drawing.Wait();
        plot.Axes.ContinuouslyAutoscale = false;
        plot.Axes.SetLimitsX(Left, Right);
        asked.Set();
        await picture;

        await Assert.That(plot.Axes.GetLimits().Left).IsEqualTo(Left);
        await Assert.That(plot.Axes.GetLimits().Right).IsEqualTo(Right);
    }

    /// <summary>Checks no item is lost when several threads add items together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_AddedByManyThreads_AreAllKept()
    {
        const int ItemsPerThread = 2_000;
        using Plot plot = new();
        _ = Parallel.For(0, ThreadCount, new ParallelOptions { MaxDegreeOfParallelism = ThreadCount }, unused =>
        {
            for (var i = 0; i < ItemsPerThread; i++)
            {
                _ = plot.Add.Marker(i, i);
            }
        });

        await Assert.That(plot.PlottableList.Count).IsEqualTo(ThreadCount * ItemsPerThread);
    }

    /// <summary>Checks a plot holds its lock while it disposes its items, so none is drawn half disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_HoldsTheLock()
    {
        Plot plot = new();
        LockObserver item = new(plot.Sync);
        _ = plot.Add.Plottable(item);
        plot.Dispose();

        await Assert.That(item.WasLocked).IsTrue();
        await Assert.That(plot.PlottableList.Count).IsEqualTo(0);
    }

    /// <summary>Draws pictures on another thread, and repeats an edit until the last one is done.</summary>
    /// <param name="plot">The plot to draw.</param>
    /// <param name="edit">The edit to repeat.</param>
    /// <returns>A task that fails when a drawing or an edit fails.</returns>
    private static async Task DrawWhile(Plot plot, Action edit)
    {
        var drawing = Task.Run(() =>
        {
            for (var i = 0; i < DrawingCount; i++)
            {
                using var image = plot.GetImage(ImageSize, ImageSize);
            }
        });

        do
        {
            edit();
        }
        while (!drawing.IsCompleted);

        await drawing;
    }

    /// <summary>An item that records whether the plot was locked when the item was disposed.</summary>
    /// <param name="sync">The lock of the plot.</param>
    private sealed class LockObserver(object sync) : IPlottable, IDisposable
    {
        /// <inheritdoc/>
        public bool IsVisible { get; set; }

        /// <inheritdoc/>
        public IAxes Axes { get; set; } = new Axes();

        /// <inheritdoc/>
        public IEnumerable<LegendItem> LegendItems => [];

        /// <summary>Gets a value indicating whether the plot was locked during disposal.</summary>
        internal bool WasLocked { get; private set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

        /// <inheritdoc/>
        public void Render(RenderPack rp)
        {
        }

        /// <inheritdoc/>
        public void Dispose() => WasLocked = Monitor.IsEntered(sync);
    }
}

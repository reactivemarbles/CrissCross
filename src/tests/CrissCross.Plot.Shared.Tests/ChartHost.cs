// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Owns a live chart for the length of a test. Only some of the UI frameworks have a chart that can be disposed.</summary>
internal sealed class ChartHost : IDisposable
{
    /// <summary>Gets the chart.</summary>
    internal LiveChart Chart { get; } = new();

    /// <summary>Gets the chart's view model.</summary>
    internal LiveChartViewModel Model => Chart.ViewModel!;

    /// <inheritdoc/>
    public void Dispose()
    {
        Model.Dispose();
#if PLOT_MAUI
        Chart.Dispose();
#endif
    }
}

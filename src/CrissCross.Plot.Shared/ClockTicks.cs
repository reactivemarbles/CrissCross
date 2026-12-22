// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Converts clock ticks to positions on a time axis.</summary>
internal static class ClockTicks
{
    /// <summary>The first year that a time axis can show.</summary>
    private const int FirstYear = 100;

    /// <summary>The first tick that a time axis can show.</summary>
    private static readonly long First = new DateTime(FirstYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).Ticks;

    /// <summary>Converts clock ticks to a position on a time axis.</summary>
    /// <param name="ticks">The number of 100-nanosecond ticks since the start of year 1.</param>
    /// <returns>The position, or <see cref="double.NaN"/> when a time axis cannot show that time.</returns>
    internal static double ToAxisPosition(double ticks) =>
        ticks >= First && ticks < DateTime.MaxValue.Ticks
            ? new DateTime(Convert.ToInt64(ticks), DateTimeKind.Local).ToOADate()
            : double.NaN;
}

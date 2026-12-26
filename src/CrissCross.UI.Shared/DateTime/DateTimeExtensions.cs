// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Extensions;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Converts dates and times to Unix timestamps.</summary>
public static class DateTimeExtensions
{
    /// <summary>Specifies the number of microseconds in a millisecond.</summary>
    private const long MicrosecondsPerMillisecond = 1000;

    /// <summary>Specifies the Unix epoch: 00:00:00 UTC on 1 January 1970.</summary>
    private static readonly DateTimeOffset UnixEpoch = new(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>Adds Unix timestamp conversions that exclude leap seconds.</summary>
    /// <param name="dateTime">The instant to measure from 00:00:00 UTC on 1 January 1970.</param>
    extension(DateTimeOffset dateTime)
    {
        /// <summary>Gets the elapsed time since the Unix epoch in seconds, excluding leap seconds.</summary>
        /// <returns>The signed number of seconds, with fractional seconds discarded toward zero.</returns>
        public long GetTimestamp() => (long)dateTime.Subtract(UnixEpoch).TotalSeconds;

        /// <summary>Gets the elapsed time since the Unix epoch in milliseconds, excluding leap seconds.</summary>
        /// <returns>The signed number of milliseconds, with fractional milliseconds discarded toward zero.</returns>
        public long GetMillisTimestamp() => // Should be 10^-3
            (long)dateTime.Subtract(UnixEpoch).TotalMilliseconds;

        /// <summary>Gets the elapsed time since the Unix epoch in microseconds, excluding leap seconds.</summary>
        /// <returns>The signed number of microseconds, with fractional microseconds discarded toward zero.</returns>
        public long GetMicroTimestamp() => // Should be 10^-6
            dateTime.Subtract(UnixEpoch).Ticks / (TimeSpan.TicksPerMillisecond / MicrosecondsPerMillisecond);
    }
}

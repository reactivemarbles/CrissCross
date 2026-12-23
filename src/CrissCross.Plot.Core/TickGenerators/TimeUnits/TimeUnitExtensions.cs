// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators.TimeUnits;

/// <summary>Steps through dates without running off the end of the calendar.</summary>
internal static class TimeUnitExtensions
{
    /// <summary>Adds stepping to time units.</summary>
    /// <param name="unit">The time unit.</param>
    extension(ITimeUnit unit)
    {
        /// <summary>Moves a date forward by a number of units.</summary>
        /// <param name="date">The date to move.</param>
        /// <param name="increment">The number of units.</param>
        /// <returns>The later date, or <see langword="null"/> when the calendar has none.</returns>
        internal DateTime? Advance(DateTime date, int increment)
        {
            try
            {
                var next = unit.Next(date, increment);
                return next > date ? next : null;
            }
            catch (ArgumentOutOfRangeException)
            {
                return null;
            }
        }
    }
}

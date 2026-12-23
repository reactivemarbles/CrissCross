// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.DataSources;

/// <summary>Works out where prices are on the horizontal axis. They can be in any order.</summary>
internal static class OHLCSourceExtensions
{
    /// <summary>Half of the space that each item takes.</summary>
    private const double Half = 0.5;

    /// <summary>Adds positions to price sources.</summary>
    /// <param name="source">The prices.</param>
    extension(IOHLCSource source)
    {
        /// <summary>Gets the limits of every item, including its width.</summary>
        /// <param name="isSequential">Whether items are placed by their order and not their date.</param>
        /// <returns>The limits, or <see cref="AxisLimits.NoLimits"/> without items.</returns>
        internal AxisLimits GetItemLimits(bool isSequential)
        {
            var items = source.GetOHLCs();
            if (items.Count == 0)
            {
                return AxisLimits.NoLimits;
            }

            var prices = source.GetLimitsY();
            if (isSequential)
            {
                return new(-Half, items.Count - Half, prices.Min, prices.Max);
            }

            var (left, right) = (double.PositiveInfinity, double.NegativeInfinity);
            for (var i = 0; i < items.Count; i++)
            {
                var range = items[i].GetItemRange(i, isSequential, 1);
                left = Math.Min(left, range.Min);
                right = Math.Max(right, range.Max);
            }

            return new(left, right, prices.Min, prices.Max);
        }

        /// <summary>Finds the item closest to a position.</summary>
        /// <param name="x">The position.</param>
        /// <param name="isSequential">Whether items are placed by their order and not their date.</param>
        /// <returns>The index and item, or <see langword="null"/> when the position is outside every item's limits.</returns>
        internal (int Index, OHLC Ohlc)? GetNearestItem(double x, bool isSequential)
        {
            var limits = source.GetItemLimits(isSequential);
            if (!limits.XRange.Contains(x))
            {
                return null;
            }

            var items = source.GetOHLCs();
            if (isSequential)
            {
                var index = Math.Min(items.Count - 1, (int)Math.Max(0, Math.Round(x)));
                return (index, items[index]);
            }

            var nearest = 0;
            var shortest = double.PositiveInfinity;
            for (var i = 0; i < items.Count; i++)
            {
                var distance = Math.Abs(NumericConversion.ToNumber(items[i].DateTime) - x);
                if (distance < shortest)
                {
                    (nearest, shortest) = (i, distance);
                }
            }

            return (nearest, items[nearest]);
        }

        /// <summary>Gets the prices of the items in part of the axis.</summary>
        /// <param name="view">The part of the axis.</param>
        /// <param name="isSequential">Whether items are placed by their order and not their date.</param>
        /// <returns>The lowest and highest price, or <see cref="CoordinateRange.NoLimits"/> when no item is there.</returns>
        internal CoordinateRange GetPriceRange(in CoordinateRange view, bool isSequential)
        {
            var items = source.GetOHLCs();
            var (low, high) = (double.PositiveInfinity, double.NegativeInfinity);
            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (!view.Overlaps(item.GetItemRange(i, isSequential, 1)))
                {
                    continue;
                }

                low = Math.Min(low, item.Low);
                high = Math.Max(high, item.High);
            }

            return low > high ? CoordinateRange.NoLimits : new(low, high);
        }
    }

    /// <summary>Adds a position to prices.</summary>
    /// <param name="item">The item.</param>
    extension(OHLC item)
    {
        /// <summary>Gets the part of the axis that an item covers.</summary>
        /// <param name="index">The index of the item.</param>
        /// <param name="isSequential">Whether items are placed by their order and not their date.</param>
        /// <param name="width">The width of the item, as a part of its space.</param>
        /// <returns>The range. The item is in the center.</returns>
        internal CoordinateRange GetItemRange(int index, bool isSequential, double width)
        {
            var center = isSequential ? index : NumericConversion.ToNumber(item.DateTime);
            var halfWidth = (isSequential ? 1 : item.TimeSpan.TotalDays) * Half * width;
            return new(center - halfWidth, center + halfWidth);
        }
    }
}

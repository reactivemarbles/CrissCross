// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.DataSources;

/// <summary>Provides OHLC data from an array.</summary>
/// <param name="prices">The array of OHLC values.</param>
[System.Diagnostics.DebuggerDisplay("OHLCSourceArray: {Count}")]
public class OHLCSourceArray(OHLC[] prices) : OHLCSourceBase
{
    /// <summary>The array of OHLC values used by this data source.</summary>
    private readonly OHLC[] _prices = prices;

    /// <summary>Gets the number of OHLC values in the source.</summary>
    public override int Count => _prices.Length;

    /// <summary>Gets the OHLC values in this source.</summary>
    /// <returns>The underlying array of OHLC values.</returns>
    public override IReadOnlyList<OHLC> GetOHLCs() => _prices;
}

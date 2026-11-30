// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>Provides signal-source behavior for values stored in a generic array.</summary>
/// <typeparam name="T">The type of the signal values.</typeparam>
[System.Diagnostics.DebuggerDisplay("SignalSourceGenericArray: {Length}")]
public class SignalSourceGenericArray<T> : SignalSourceBase, ISignalSource, IDataSource
{
    /// <summary>The underlying signal array exposed to derived source types.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST1401",
        Justification = "The protected field is retained for existing derived-source implementations.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST2322",
        Justification = "The protected array is the established backing-storage contract for derived sources.")]
    protected readonly T[] Ys;

    /// <summary>Initializes a new instance of the <see cref="SignalSourceGenericArray{T}"/> class.</summary>
    /// <param name="ys">The signal values.</param>
    /// <param name="period">The horizontal coordinate distance between values.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST2241",
        Justification = "The constructor assigns the inherited Period property, which cannot be initialized in a storage initializer.")]
    public SignalSourceGenericArray(T[] ys, double period)
    {
        Ys = ys;
        Period = period;
    }

    /// <summary>Gets the number of signal values.</summary>
    public override int Length => Ys.Length;

    bool IDataSource.PreferCoordinates => false;

    /// <summary>Gets signal values converted to double precision.</summary>
    /// <returns>The converted values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyList<double> GetYs() => NumericConversion.GenericToDoubleArray(Ys);

    /// <summary>Enumerates signal values within the specified index range.</summary>
    /// <param name="index1">The first index, inclusive.</param>
    /// <param name="index2">The last index, inclusive.</param>
    /// <returns>The values in the requested range.</returns>
    public IEnumerable<double> GetYs(int index1, int index2)
    {
        index1 = Math.Max(index1, MinRenderIndex);
        index2 = Math.Min(index2, MaxRenderIndex);
        for (int i = index1; i <= index2; i++)
        {
            yield return NumericConversion.GenericToDouble(ref Ys[i]);
        }
    }

    /// <summary>Gets the signal value at the specified index.</summary>
    /// <param name="index">The signal index.</param>
    /// <returns>The signal value converted to double precision.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetY(int index) => NumericConversion.GenericToDouble(ref Ys[index]);

    /// <summary>Gets the minimum and maximum signal values in an index range.</summary>
    /// <param name="firstIndex">The first index, inclusive.</param>
    /// <param name="lastIndex">The last index, inclusive.</param>
    /// <returns>The minimum and maximum signal values in the range.</returns>
    public override SignalRangeY GetLimitsY(int firstIndex, int lastIndex)
    {
        var min = double.PositiveInfinity;
        var max = double.NegativeInfinity;

        for (int i = firstIndex; i <= lastIndex; i++)
        {
            var value = NumericConversion.GenericToDouble(ref Ys[i]);
            min = Math.Min(min, value);
            max = Math.Max(max, value);
        }

        return new(min, max);
    }

    /// <summary>Gets the signal bounds represented by a horizontal pixel column.</summary>
    /// <param name="axes">The axes used to transform coordinates and pixels.</param>
    /// <param name="xPixelIndex">The horizontal pixel index within the data rectangle.</param>
    /// <returns>The pixel column and its vertical signal bounds.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST1305",
        Justification = "The parameter name matches the implemented interface contract.")]
    public PixelColumn GetPixelColumn(IAxes axes, int xPixelIndex)
    {
        const double pixelOverlapFraction = 0.01;
        var pixelXCoordinate = axes.DataRect.Left + xPixelIndex;
        var minimumHorizontalCoordinate = axes.GetCoordinateX(pixelXCoordinate);
        var horizontalUnitsPerPixel = (float)(axes.XAxis.Width / axes.DataRect.Width);
        var maximumHorizontalCoordinate = minimumHorizontalCoordinate + horizontalUnitsPerPixel;

        if (UsePixelOverlap)
        {
            maximumHorizontalCoordinate += horizontalUnitsPerPixel * pixelOverlapFraction;
        }

        if (!RangeContainsSignal(minimumHorizontalCoordinate, maximumHorizontalCoordinate))
        {
            return PixelColumn.WithoutData(pixelXCoordinate);
        }

        var firstIndex = GetIndex(minimumHorizontalCoordinate, true);
        var lastIndex = GetIndex(maximumHorizontalCoordinate, true);
        var entryPixelY = axes.GetPixelY((NumericConversion.GenericToDouble(Ys, firstIndex) * YScale) + YOffset);
        var exitPixelY = axes.GetPixelY((NumericConversion.GenericToDouble(Ys, lastIndex) * YScale) + YOffset);
        var verticalRange = GetLimitsY(firstIndex, lastIndex);
        var minimumVerticalCoordinate = (verticalRange.Min * YScale) + YOffset;
        var maximumVerticalCoordinate = (verticalRange.Max * YScale) + YOffset;
        var bottomPixelY = axes.GetPixelY(minimumVerticalCoordinate);
        var topPixelY = axes.GetPixelY(maximumVerticalCoordinate);

        return new(pixelXCoordinate, entryPixelY, exitPixelY, bottomPixelY, topPixelY);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    int IDataSource.GetXClosestIndex(Coordinates mouseLocation) => GetIndex(mouseLocation.X, true);

    Coordinates IDataSource.GetCoordinate(int index) => new(index * Period, NumericConversion.GenericToDouble(Ys, index));

    Coordinates IDataSource.GetCoordinateScaled(int index) => new((index * Period) + XOffset, DataSourceUtilities.ScaleXY(Ys, index, YScale, YOffset));

    double IDataSource.GetX(int index) => index * Period;

    double IDataSource.GetXScaled(int index) => (index * Period) + XOffset;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    double IDataSource.GetY(int index) => NumericConversion.GenericToDouble(Ys, index);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    double IDataSource.GetYScaled(int index) => DataSourceUtilities.ScaleXY(Ys, index, YScale, YOffset);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IDataSource.IsSorted() => true;
}

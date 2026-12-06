// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.NamedColors;
using CrissCross.Plot.Statistics;
using SkiaSharp;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Verifies rectangular storage and the plotting operations that consume it.</summary>
public sealed class RectangularGridTests
{
    /// <summary>The number of rows in a nonsquare sample.</summary>
    private const int SampleRows = 2;

    /// <summary>The number of columns in a nonsquare sample.</summary>
    private const int SampleColumns = 3;

    /// <summary>The last sample value.</summary>
    private const double LastValue = 4;

    /// <summary>Checks that both empty dimensions survive cloning and transposition.</summary>
    /// <param name="rows">The source row count.</param>
    /// <param name="columns">The source column count.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(0, SampleColumns)]
    [Arguments(SampleColumns, 0)]
    [Arguments(0, 0)]
    public async Task EmptyDimensionsRemainExplicit(int rows, int columns)
    {
        var grid = new RectangularGrid<double>(rows, columns);
        var clone = grid.Clone();
        var transpose = Descriptive.ArrayTranspose(grid);

        await Assert.That(clone.GetLength(0)).IsEqualTo(rows);
        await Assert.That(clone.GetLength(1)).IsEqualTo(columns);
        await Assert.That(clone.Length).IsEqualTo(0);
        await Assert.That(transpose.GetLength(0)).IsEqualTo(columns);
        await Assert.That(transpose.GetLength(1)).IsEqualTo(rows);
    }

    /// <summary>Checks that invalid coordinates cannot alias an adjacent row.</summary>
    /// <param name="row">The row index.</param>
    /// <param name="column">The column index.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(0, SampleColumns)]
    [Arguments(1, -1)]
    [Arguments(-1, 0)]
    [Arguments(SampleRows, 0)]
    public async Task IndexerChecksEachCoordinate(int row, int column)
    {
        var grid = new RectangularGrid<double>(SampleRows, SampleColumns);

        await Assert.That(() => grid[row, column]).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => grid[row, column] = 1).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks that conversion retains nulls and shape without sharing cell storage.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task NullableConversionRoundTripsAndCopiesCells()
    {
        var source = new RectangularGrid<double?>(SampleRows, SampleColumns);
        source[0, 1] = 1;
        var doubles = DataOperations.ReplaceNullWithNaN(source);
        var restored = DataOperations.ReplaceNaNWithNull(doubles);
        var clone = restored.Clone();
        clone[0, 1] = LastValue;

        await Assert.That(double.IsNaN(doubles[0, 0])).IsTrue();
        await Assert.That(restored[0, 0]).IsNull();
        await Assert.That(restored[0, 1]).IsEqualTo(1);
        await Assert.That(restored.RowCount).IsEqualTo(source.RowCount);
        await Assert.That(restored.ColumnCount).IsEqualTo(source.ColumnCount);
    }

    /// <summary>Checks row-major generation, transposition, and reduction against known values.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task PlotOperationsKeepRowAndColumnOrder()
    {
        var source = Generate.Consecutive2D(SampleRows, SampleColumns, offset: 1);
        var transpose = Descriptive.ArrayTranspose(source);
        var reduced = DataOperations.ResizeHalf(source);

        await Assert.That(source[1, 0]).IsEqualTo(LastValue);
        await Assert.That(transpose[0, 1]).IsEqualTo(source[1, 0]);
        await Assert.That(reduced.RowCount).IsEqualTo(1);
        await Assert.That(reduced.ColumnCount).IsEqualTo(1);
        await Assert.That(reduced[0, 0]).IsEqualTo(SampleColumns);
        await Assert.That(Descriptive.NanVariance(source)).IsEqualTo(1);
    }

    /// <summary>Checks nonsquare image shape and the existing RGB channel ordering.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ImagePixelsKeepTheirShapeAndChannelOrder()
    {
        var grayscale = new RectangularGrid<byte>(1, SampleColumns);
        grayscale[0, 1] = 1;
        using var grayscaleImage = new Image(grayscale);
        var restored = grayscaleImage.GetArrayGrayscale();
        await Assert.That(restored.RowCount).IsEqualTo(1);
        await Assert.That(restored.ColumnCount).IsEqualTo(SampleColumns);
        await Assert.That(restored[0, 1]).IsEqualTo((byte)1);

        var colors = new RectangularGrid<Color>(1, SampleColumns);
        var color = WebColors.CornflowerBlue;
        colors[0, 1] = color;
        using var colorImage = new Image(colors);
        using var bitmap = new SKBitmap(new SKImageInfo(SampleColumns, 1, SKColorType.Rgba8888, SKAlphaType.Premul));
        bitmap.SetPixel(1, 0, color.ToSKColor());
        using var nativeImage = SKImage.FromBitmap(bitmap);
        using var nativeBitmap = SKBitmap.FromImage(nativeImage);
        var secondPixel = nativeBitmap.GetPixelSpan()[nativeBitmap.BytesPerPixel..];

        // The previous array API returned the native bitmap's bytes in reverse channel order.
        var expected = new Color(secondPixel[2], secondPixel[1], secondPixel[0]);
        var channels = colorImage.GetArrayRGB();
        await Assert.That(channels.RowCount).IsEqualTo(1);
        await Assert.That(channels.ColumnCount).IsEqualTo(SampleColumns);
        await Assert.That(channels[0, 1]).IsEqualTo(expected);
    }

    /// <summary>Checks that jagged input is copied and ragged rows are rejected.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task RowInputIsValidatedAndCopied()
    {
        double[][] rows = [[1, 0], [0, 1]];
        var grid = new RectangularGrid<double>(rows);
        rows[0][0] = LastValue;

        await Assert.That(grid[0, 0]).IsEqualTo(1);
        await Assert.That(static () => new RectangularGrid<double>([[1], [1, 0]])).Throws<ArgumentException>();
    }
}

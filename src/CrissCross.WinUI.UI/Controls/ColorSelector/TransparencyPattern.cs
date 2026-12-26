// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Draws the gray and white squares that show through a transparent color.</summary>
[DebuggerDisplay("TransparencyPattern: {ActualWidth} x {ActualHeight}")]
public sealed partial class TransparencyPattern : NativeGrid
{
    /// <summary>The side of one square.</summary>
    internal const double SquareSide = 4D;

    /// <summary>The level of the gray squares.</summary>
    private const byte GrayLevel = 0xE5;

    /// <summary>The part of a square between its edge and its center line.</summary>
    private const double Half = 0.5D;

    /// <summary>Draws every row of gray squares as a dashed line.</summary>
    private readonly Microsoft.UI.Xaml.Shapes.Path _rows = new()
    {
        Stroke = new SolidColorBrush(Color.FromArgb(byte.MaxValue, GrayLevel, GrayLevel, GrayLevel)),
        StrokeThickness = SquareSide,
        StrokeDashArray = [1D, 1D],
        IsHitTestVisible = false,
    };

    /// <summary>Initializes a new instance of the <see cref="TransparencyPattern"/> class.</summary>
    public TransparencyPattern()
    {
        // A canvas takes no space, so the lines never decide the size of the pattern.
        var canvas = new Canvas();
        canvas.Children.Add(_rows);
        Children.Add(canvas);
        Background = new SolidColorBrush(Colors.White);
        IsHitTestVisible = false;
        SizeChanged += OnSizeChanged;
    }

    /// <summary>Counts the rows of squares that cover a height.</summary>
    /// <param name="height">The height to cover.</param>
    /// <returns>The number of rows, including a last row that is only partly visible.</returns>
    internal static int CountRows(double height) => height > 0D ? (int)Math.Ceiling(height / SquareSide) : 0;

    /// <summary>Finds the center line of a row. Every other row starts one square later.</summary>
    /// <param name="row">The index of the row, from the top.</param>
    /// <returns>The first point of the line.</returns>
    internal static Point GetRowStart(int row) => new((row & 1) * SquareSide, (row + Half) * SquareSide);

    /// <summary>Draws the rows for a new size and clips them to it.</summary>
    /// <param name="sender">The pattern.</param>
    /// <param name="e">The new size.</param>
    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        var width = e.NewSize.Width;
        var height = e.NewSize.Height;
        var lines = new GeometryGroup();
        var count = CountRows(height);
        for (var row = 0; row < count; row++)
        {
            var start = GetRowStart(row);
            if (start.X < width)
            {
                lines.Children.Add(new LineGeometry { StartPoint = start, EndPoint = new(width, start.Y) });
            }
        }

        _rows.Data = lines;
        _rows.Clip = new() { Rect = new(0D, 0D, width, height) };
    }
}

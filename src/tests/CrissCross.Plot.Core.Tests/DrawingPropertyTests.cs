// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Compares drawn shapes with plain geometry, and checks each shape respects its style.</summary>
public sealed class DrawingPropertyTests
{
    /// <summary>The size of the canvas, in pixels.</summary>
    private const int Size = 80;

    /// <summary>The middle of the canvas.</summary>
    private const int Middle = 40;

    /// <summary>How far a shape can be from the middle.</summary>
    private const int MaximumShift = 4;

    /// <summary>The smallest radius.</summary>
    private const int MinimumRadius = 10;

    /// <summary>The largest radius.</summary>
    private const int MaximumRadius = 34;

    /// <summary>The degrees in a full turn.</summary>
    private const int FullTurn = 360;

    /// <summary>The size of the hole in a ring, as a part of the whole.</summary>
    private const double HoleSize = 0.5;

    /// <summary>The distance from the corner of a pixel to its center.</summary>
    private const double PixelCenter = 0.5;

    /// <summary>How close to an edge a pixel can be before its color depends on rounding.</summary>
    private const double EdgeMargin = 2;

    /// <summary>The scale of the canvas in the hairline check.</summary>
    private const float Zoom = 2;

    /// <summary>The bytes in a pixel.</summary>
    private const int BytesPerPixel = 4;

    /// <summary>The area each shape is drawn in.</summary>
    private static readonly PixelRect _area = new(MinimumRadius, MaximumRadius, MaximumRadius, MinimumRadius);

    /// <summary>The hole in each ring.</summary>
    private static readonly PixelRect _hole = new(MinimumRadius + MaximumShift, MaximumRadius - MaximumShift, MaximumRadius - MaximumShift, MinimumRadius + MaximumShift);

    /// <summary>The corners of a triangle.</summary>
    private static readonly Pixel[] _corners = [_area.TopLeft, _area.BottomLeft, _area.BottomRight];

    /// <summary>Every way to stroke a shape.</summary>
    private static readonly Dictionary<string, Action<SKCanvas, Paint, LineStyle>> _strokes = new(StringComparer.Ordinal)
    {
        ["Line"] = static (canvas, paint, style) => Drawing.DrawLine(canvas, paint, _area.TopLeft, _area.BottomRight, style),
        ["Pixel line"] = static (canvas, paint, style) => Drawing.DrawLine(canvas, paint, new(_area.TopLeft, _area.BottomRight), style),
        ["Separate lines"] = static (canvas, paint, style) => Drawing.DrawLines(canvas, paint, [new PixelLine(_area.TopLeft, _area.BottomRight)], style),
        ["Joined lines"] = static (canvas, paint, style) => Drawing.DrawLines(canvas, paint, _corners, style),
        ["Open path"] = static (canvas, paint, style) => Drawing.DrawPath(canvas, paint, _corners, style),
        ["Closed path"] = static (canvas, paint, style) => Drawing.DrawPath(canvas, paint, _corners, style, close: true),
        ["Labelled path"] = static (canvas, paint, style) => Drawing.DrawPath(canvas, paint, _corners, style, string.Empty, new LabelStyle { IsVisible = true }, close: true),
        ["Rectangle"] = static (canvas, paint, style) => Drawing.DrawRectangle(canvas, _area, paint, style),
        ["Circle"] = static (canvas, paint, style) => Drawing.DrawCircle(canvas, _area.Center, MinimumRadius, style, paint),
        ["Oval"] = static (canvas, paint, style) => Drawing.DrawOval(canvas, paint, style, _area),
        ["Arc"] = static (canvas, paint, style) => Drawing.DrawArc(canvas, paint, style, _area, 0, Middle),
        ["Elliptical arc"] = static (canvas, paint, style) => Drawing.DrawEllipticalArc(canvas, paint, style, _area, 0, Middle),
        ["Ring"] = static (canvas, paint, style) => Drawing.DrawEllipticalAnnulus(canvas, paint, style, _area, _hole),
        ["Ring slice"] = static (canvas, paint, style) => Drawing.DrawAnnularSector(canvas, paint, style, _area, _hole, 0, Middle),
        ["Slice"] = static (canvas, paint, style) => Drawing.DrawSector(canvas, paint, style, _area, 0, Middle),
    };

    /// <summary>Every way to fill a shape.</summary>
    private static readonly Dictionary<string, Action<SKCanvas, Paint, FillStyle>> _fills = new(StringComparer.Ordinal)
    {
        ["Path"] = static (canvas, paint, style) => Drawing.FillPath(canvas, paint, _corners, style),
        ["Path in an area"] = static (canvas, paint, style) => Drawing.FillPath(canvas, paint, _corners, style, _area),
        ["Rectangle"] = static (canvas, paint, style) => Drawing.FillRectangle(canvas, _area, paint, style),
        ["Circle"] = static (canvas, paint, style) => Drawing.FillCircle(canvas, _area.Center, MinimumRadius, style, paint),
        ["Oval"] = static (canvas, paint, style) => Drawing.FillOval(canvas, paint, style, _area),
        ["Ring"] = static (canvas, paint, style) => Drawing.FillEllipticalAnnulus(canvas, paint, style, _area, _hole),
        ["Ring slice"] = static (canvas, paint, style) => Drawing.FillAnnularSector(canvas, paint, style, _area, _hole, 0, Middle),
        ["Slice"] = static (canvas, paint, style) => Drawing.FillSector(canvas, paint, style, _area, 0, Middle),
    };

    /// <summary>Makes slices of ovals, up to a full turn in either direction from any start.</summary>
    private static readonly Gen<Slice> _slices =
        from x in Gen.Int[Middle - MaximumShift, Middle + MaximumShift]
        from y in Gen.Int[Middle - MaximumShift, Middle + MaximumShift]
        from radiusX in Gen.Int[MinimumRadius, MaximumRadius]
        from radiusY in Gen.Int[MinimumRadius, MaximumRadius]
        from start in Gen.Int[-FullTurn, FullTurn]
        from sweep in Gen.Int[1, FullTurn]
        from backwards in Gen.Bool
        select new Slice(x, y, radiusX, radiusY, start, backwards ? -sweep : sweep);

    /// <summary>Gets the name of each stroked shape.</summary>
    /// <returns>The names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetStrokes() => [.. _strokes.Keys];

    /// <summary>Gets the name of each filled shape.</summary>
    /// <returns>The names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetFills() => [.. _fills.Keys];

    /// <summary>Checks a slice of an oval fills the angles it is given, wherever the oval is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Slice_FillsItsAngles()
    {
        var checks = PropertyCheck.Holds(_slices, static slice => Fills(slice, 0, static (canvas, paint, style, slice) =>
            Drawing.FillSector(canvas, paint, style, slice.GetArea(1), slice.Start, slice.Sweep)));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a slice of a ring fills the angles it is given, and leaves its hole empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RingSlice_FillsItsAngles()
    {
        var checks = PropertyCheck.Holds(_slices, static slice => Fills(slice, HoleSize, static (canvas, paint, style, slice) =>
            Drawing.FillAnnularSector(canvas, paint, style, slice.GetArea(1), slice.GetArea(HoleSize), slice.Start, slice.Sweep)));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a stroke shows, and that a style without a width, a color or visibility draws nothing.</summary>
    /// <param name="name">The shape.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetStrokes))]
    public async Task Stroke_ShowsOnlyWithItsStyle(string name)
    {
        var stroke = _strokes[name];

        await Assert.That(IsBlank(Draw(stroke, new(1, Colors.Black)))).IsFalse();
        await Assert.That(IsBlank(Draw(stroke, new(0, Colors.Black)))).IsTrue();
        await Assert.That(IsBlank(Draw(stroke, new(1, Colors.Transparent)))).IsTrue();
        await Assert.That(IsBlank(Draw(stroke, new(1, Colors.Black) { IsVisible = false }))).IsTrue();
    }

    /// <summary>Checks a hairline stays one pixel wide when the canvas is enlarged.</summary>
    /// <param name="name">The shape.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetStrokes))]
    public async Task Hairline_IsOnePixelWide(string name)
    {
        var stroke = _strokes[name];

        var hairline = Draw(stroke, new(MaximumShift, Colors.Black) { Hairline = true }, Zoom);
        var onePixel = Draw(stroke, new(1 / Zoom, Colors.Black), Zoom);

        await Assert.That(hairline.AsSpan().SequenceEqual(onePixel)).IsTrue();
    }

    /// <summary>Checks a fill shows, and that a style without a color or visibility draws nothing.</summary>
    /// <param name="name">The shape.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetFills))]
    public async Task Fill_ShowsOnlyWithItsStyle(string name)
    {
        var fill = _fills[name];

        await Assert.That(IsBlank(Draw(fill, new(Colors.Black)))).IsFalse();
        await Assert.That(IsBlank(Draw(fill, new(Colors.Transparent)))).IsTrue();
        await Assert.That(IsBlank(Draw(fill, new(Colors.Black) { IsVisible = false }))).IsTrue();
    }

    /// <summary>Compares every pixel of a slice with the slice's geometry, apart from those too near an edge to tell.</summary>
    /// <param name="slice">The slice.</param>
    /// <param name="hole">The size of its hole, as a part of the whole.</param>
    /// <param name="fill">Fills the slice.</param>
    /// <returns>Whether they match.</returns>
    private static bool Fills(Slice slice, double hole, Action<SKCanvas, Paint, FillStyle, Slice> fill)
    {
        var pixels = Draw((canvas, paint, style) => fill(canvas, paint, style, slice), new FillStyle(Colors.Black));
        for (var index = 0; index < Size * Size; index++)
        {
            var isFilled = pixels[(index * BytesPerPixel) + BytesPerPixel - 1] > byte.MaxValue / EdgeMargin;
            var (row, column) = Math.DivRem(index, Size);
            if (slice.Contains(column + PixelCenter, row + PixelCenter, hole) is { } expected && expected != isFilled)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Draws on an empty canvas.</summary>
    /// <typeparam name="TStyle">The type of style.</typeparam>
    /// <param name="draw">Draws the shape.</param>
    /// <param name="style">The style.</param>
    /// <param name="scale">The scale of the canvas.</param>
    /// <returns>The bytes of the picture.</returns>
    private static byte[] Draw<TStyle>(Action<SKCanvas, Paint, TStyle> draw, TStyle style, float scale = 1)
    {
        using var bitmap = new SKBitmap(Size, Size, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);
        using var paint = Paint.NewDisposablePaint();
        canvas.Clear();
        canvas.Scale(scale);
        draw(canvas, paint, style);
        canvas.Flush();
        return bitmap.Bytes;
    }

    /// <summary>Checks nothing was drawn.</summary>
    /// <param name="picture">The bytes of the picture.</param>
    /// <returns>Whether every byte is zero.</returns>
    private static bool IsBlank(byte[] picture) => !picture.AsSpan().ContainsAnyExcept((byte)0);

    /// <summary>A slice of an oval.</summary>
    /// <param name="X">The horizontal position of its center.</param>
    /// <param name="Y">The vertical position of its center.</param>
    /// <param name="RadiusX">The horizontal radius.</param>
    /// <param name="RadiusY">The vertical radius.</param>
    /// <param name="Start">The angle of the first edge, in degrees.</param>
    /// <param name="Sweep">The angle to the second edge, in degrees.</param>
    private sealed record Slice(int X, int Y, int RadiusX, int RadiusY, int Start, int Sweep)
    {
        /// <summary>Gets the area around the oval.</summary>
        /// <param name="size">The size, as a part of the whole.</param>
        /// <returns>The area.</returns>
        internal PixelRect GetArea(double size)
        {
            var (width, height) = ((float)(RadiusX * size), (float)(RadiusY * size));
            return new(X - width, X + width, Y + height, Y - height);
        }

        /// <summary>Decides whether a position is in the slice.</summary>
        /// <param name="x">The horizontal position.</param>
        /// <param name="y">The vertical position.</param>
        /// <param name="hole">The size of the hole, as a part of the whole.</param>
        /// <returns>The answer, or <see langword="null"/> too near an edge to tell.</returns>
        internal bool? Contains(double x, double y, double hole)
        {
            var (across, down) = (x - X, y - Y);
            var distance = Math.Sqrt((across * across) + (down * down));
            var size = Math.Sqrt((across * across / (RadiusX * RadiusX)) + (down * down / (RadiusY * RadiusY)));
            var margin = EdgeMargin / Math.Min(RadiusX, RadiusY);
            var angle = Math.Atan2(down, across) * FullTurn / Math.Tau;
            var turned = (((angle - Math.Min(Start, Start + Sweep)) % FullTurn) + FullTurn) % FullTurn;
            var sweep = Math.Abs(Sweep);
            var fromEdge = Math.Min(Math.Min(turned, FullTurn - turned), Math.Abs(turned - sweep)) * Math.Tau / FullTurn * distance;
            return distance < EdgeMargin || fromEdge < EdgeMargin || Math.Abs(size - 1) < margin || Math.Abs(size - hole) < margin
                ? null
                : size < 1 && size > hole && turned < sweep;
        }
    }
}

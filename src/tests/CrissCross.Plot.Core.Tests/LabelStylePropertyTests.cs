// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks where labels put their text, points and pictures.</summary>
public sealed class LabelStylePropertyTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 300;

    /// <summary>The position of the label in both directions.</summary>
    private const int Middle = 150;

    /// <summary>The number of bytes in a pixel.</summary>
    private const int BytesPerPixel = 4;

    /// <summary>The distance that a smooth edge or a slanted letter can reach outside its area.</summary>
    private const int Edge = 2;

    /// <summary>The radius of the point.</summary>
    private const int Radius = 8;

    /// <summary>A line of text with gaps between its letters.</summary>
    private const string Line = "Hq H";

    /// <summary>Makes any alignment.</summary>
    private static readonly Gen<Alignment> Alignments = Gen.Enum<Alignment>();

    /// <summary>Checks text stays in the area that is reported, and the area is on the right side of the label's position.</summary>
    /// <param name="font">A font. One with letters that reach far below its lines still sits in its area. A missing font gives the default one.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("Noto Sans CJK JP")]
    [Arguments("Latin Modern Math")]
    [Arguments("Helvetica")]
    public async Task Text_StaysInItsArea(string font) =>
        await Assert.That(() => Gen.Select(Alignments, Gen.Int[1, 4].Array[1, 4], Gen.Int[8, 30].Nullable(), Gen.Int[0, 9]).Sample((alignment, lines, spacing, padding) =>
        {
            var style = new LabelStyle
            {
                FontName = font.Length == 0 ? LabelStyle.Default.FontName : font,
                Alignment = alignment,
                LineSpacing = spacing,
                PixelPadding = new(padding),
                Text = string.Join('\n', Array.ConvertAll(lines, static repeats => string.Concat(Enumerable.Repeat(Line, repeats)))),
            };
            var ink = GetInk(style);
            var text = style.LastRenderPixelRect.Contract(padding);
            return ink is { } box
                && box.Left >= text.Left - Edge && box.Right <= text.Right + Edge && box.Top >= text.Top - Edge && box.Bottom <= text.Bottom + Edge
                && Math.Abs(text.Left + (text.Width * alignment.HorizontalFraction()) - Middle) < 1
                && Math.Abs(text.Top + (text.Height * (1 - alignment.VerticalFraction())) - Middle) < 1;
        })).ThrowsNothing();

    /// <summary>Checks the point is around the label's position, wherever the text moves to.</summary>
    /// <param name="isFilled">Whether the point is filled.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Point_MarksThePosition(bool isFilled) =>
        await Assert.That(() => Gen.Select(Alignments, Gen.Int[-40, 40], Gen.Int[0, 359]).Sample((alignment, offset, rotation) =>
        {
            var style = new LabelStyle
            {
                Alignment = alignment,
                OffsetX = offset,
                OffsetY = -offset,
                Rotation = rotation,
                Text = Line,
                ForeColor = Colors.Transparent,
                PointSize = Radius,
                PointFilled = isFilled,
            };
            var pixels = Draw(style);
            var ink = FindInk(pixels);
            return ink is { } box
                && Math.Abs(box.Left - (Middle - Radius)) <= Edge && Math.Abs(box.Right - (Middle + Radius)) <= Edge
                && Math.Abs(box.Top - (Middle - Radius)) <= Edge && Math.Abs(box.Bottom - (Middle + Radius)) <= Edge
                && IsInk(pixels, Middle, Middle) == isFilled;
        })).ThrowsNothing();

    /// <summary>Checks an underline runs under the whole of the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Underline_RunsUnderTheText()
    {
        var plain = new LabelStyle { Text = Line };
        var underlined = new LabelStyle { Text = Line, Underline = true };
        var hidden = new LabelStyle { Text = Line, Underline = true, UnderlineWidth = 0 };

        await Assert.That(HasFullRow(plain)).IsFalse();
        await Assert.That(HasFullRow(underlined)).IsTrue();
        await Assert.That(HasFullRow(hidden)).IsFalse();
    }

    /// <summary>Checks every line of an underlined label looks the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Underline_LeavesLaterLinesAlone()
    {
        const int Spacing = 20;
        const int RowLength = Size * BytesPerPixel;
        var pixels = Draw(new() { Text = $"{Line}\n{Line}", Underline = true, LineSpacing = Spacing });
        var first = pixels.AsSpan(Middle * RowLength, Spacing * RowLength).ToArray();
        var second = pixels.AsSpan((Middle + Spacing) * RowLength, Spacing * RowLength).ToArray();

        await Assert.That(first.AsSpan().SequenceEqual(second)).IsTrue();
    }

    /// <summary>Checks the background, border and shadow surround the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Box_SurroundsTheText()
    {
        var filled = new LabelStyle { Text = Line, ForeColor = Colors.Transparent, BackgroundColor = Colors.Red, Padding = Radius, BorderWidth = 0 };
        var bordered = new LabelStyle { Text = Line, ForeColor = Colors.Transparent, BorderColor = Colors.Red, Padding = Radius };
        var shadowed = new LabelStyle { Text = Line, ForeColor = Colors.Transparent, ShadowColor = Colors.Red, Padding = Radius };
        var box = GetInk(filled)!.Value;

        await Assert.That(Math.Abs(box.Left - (Middle - Radius))).IsLessThanOrEqualTo(Edge);
        await Assert.That(Math.Abs(box.Top - (Middle - Radius))).IsLessThanOrEqualTo(Edge);
        await Assert.That(Math.Abs(GetInk(bordered)!.Value.Left - box.Left)).IsLessThanOrEqualTo(Edge);
        await Assert.That(IsInk(Draw(bordered), Middle, Middle)).IsFalse();
        await Assert.That(GetInk(shadowed)!.Value.Left).IsGreaterThan(box.Left);
        await Assert.That(shadowed.LastRenderPixelRect.Right).IsGreaterThan(filled.LastRenderPixelRect.Right);
    }

    /// <summary>Checks a picture replaces the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Image_ReplacesTheText()
    {
        const int Width = 30;
        const int Height = 20;
        using var paint = Paint.NewDisposablePaint();
        var style = new LabelStyle { Text = Line, Image = new(Width, Height, Colors.Red) };
        var ink = GetInk(style)!.Value;

        await Assert.That(style.Measure(paint).Size).IsEqualTo(new(Width, Height));
        await Assert.That(Math.Abs(ink.Left - Middle)).IsLessThanOrEqualTo(1);
        await Assert.That(Math.Abs(ink.Right - (Middle + Width))).IsLessThanOrEqualTo(1);
        await Assert.That(Math.Abs(ink.Bottom - (Middle + Height))).IsLessThanOrEqualTo(1);
    }

    /// <summary>Checks labels with nothing to show draw nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HiddenLabel_DrawsNothing()
    {
        await Assert.That(GetInk(new() { Text = Line, IsVisible = false })).IsNull();
        await Assert.That(GetInk(new() { BackgroundColor = Colors.Red })).IsNull();
        await Assert.That(GetInk(new() { Text = Line }, bottom: false)).IsNotNull();
    }

    /// <summary>Checks the widest and highest text are found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measuring_FindsTheLargest()
    {
        const string High = "H\nH";
        string[] texts = ["H", Line, High, string.Empty];
        using var paint = Paint.NewDisposablePaint();
        var style = new LabelStyle();
        var (widest, width) = style.MeasureWidestString(texts, paint);
        var (highest, height) = style.MeasureHighestString(texts, paint);

        await Assert.That(widest).IsEqualTo(Line);
        await Assert.That(width.Length).IsEqualTo(style.Measure(Line, paint).Width);
        await Assert.That(highest).IsEqualTo(High);
        await Assert.That(height).IsEqualTo(style.Measure(High, paint).Height);
        await Assert.That(style.MeasureWidestString([], paint).Text).IsEmpty();
    }

    /// <summary>Checks text can be placed against each edge of an area.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderLocation_IsAgainstTheEdge()
    {
        var area = new PixelRect(0, Size, Size, 0);
        using var paint = Paint.NewDisposablePaint();
        var style = new LabelStyle { Text = Line };
        var text = style.Measure(paint).Size;
        foreach (var alignment in Enum.GetValues<Alignment>())
        {
            var location = style.GetRenderLocation(area, alignment, Edge, Edge, paint);
            var (across, down) = (alignment.HorizontalFraction(), 1 - alignment.VerticalFraction());
            var expected = new Pixel(GetEdge(across, text.Width), GetEdge(down, text.Height));
            await Assert.That(location.DistanceFrom(expected)).IsLessThan(1);
        }

        await Assert.That(() => style.GetRenderLocation(area, (Alignment)(-1), 0, 0, paint)).Throws<ArgumentOutOfRangeException>();
        style.Alignment = Alignment.LowerRight;
        await Assert.That(() => style.GetRenderLocation(area, Alignment.UpperLeft, 0, 0, paint)).Throws<NotSupportedException>();

        static float GetEdge(float fraction, float length) => (fraction * (Size - length)) + (fraction switch { 0 => Edge, 1 => -Edge, _ => 0 });
    }

    /// <summary>Finds the area that a label draws on.</summary>
    /// <param name="style">The label.</param>
    /// <param name="bottom">Whether the text is placed by its lowest letters.</param>
    /// <returns>The area, or <see langword="null"/> when nothing is drawn.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static PixelRect? GetInk(LabelStyle style, bool bottom = true) => FindInk(Draw(style, bottom));

    /// <summary>Finds the area with ink.</summary>
    /// <param name="pixels">The bytes of the picture.</param>
    /// <returns>The area, or <see langword="null"/> when the picture is empty.</returns>
    private static PixelRect? FindInk(byte[] pixels)
    {
        var (left, right, top, bottom) = (Size, -1, Size, -1);
        for (var index = 0; index < Size * Size; index++)
        {
            var (row, column) = Math.DivRem(index, Size);
            if (!IsInk(pixels, column, row))
            {
                continue;
            }

            (left, right) = (Math.Min(left, column), Math.Max(right, column + 1));
            (top, bottom) = (Math.Min(top, row), Math.Max(bottom, row + 1));
        }

        return right < 0 ? null : new PixelRect(left, right, bottom, top);
    }

    /// <summary>Looks for a row with ink all the way along the text.</summary>
    /// <param name="style">The label.</param>
    /// <returns>Whether there is one.</returns>
    private static bool HasFullRow(LabelStyle style)
    {
        var pixels = Draw(style);
        var area = FindInk(pixels)!.Value;
        for (var row = (int)area.Top; row < area.Bottom; row++)
        {
            var column = (int)area.Left + 1;
            while (column < area.Right - 1 && IsInk(pixels, column, row))
            {
                column++;
            }

            if (column >= area.Right - 1)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks a pixel has ink.</summary>
    /// <param name="pixels">The bytes of the picture.</param>
    /// <param name="column">The column.</param>
    /// <param name="row">The row.</param>
    /// <returns>Whether it is not empty.</returns>
    private static bool IsInk(byte[] pixels, int column, int row) => pixels[(((row * Size) + column + 1) * BytesPerPixel) - 1] != 0;

    /// <summary>Draws a label in the middle of an empty picture.</summary>
    /// <param name="style">The label.</param>
    /// <param name="bottom">Whether the text is placed by its lowest letters.</param>
    /// <returns>The bytes of the picture.</returns>
    private static byte[] Draw(LabelStyle style, bool bottom = true)
    {
        using var bitmap = new SKBitmap(Size, Size, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);
        using var paint = Paint.NewDisposablePaint();
        canvas.Clear();
        style.Render(canvas, new(Middle, Middle), paint, bottom);
        canvas.Flush();
        return bitmap.Bytes;
    }
}

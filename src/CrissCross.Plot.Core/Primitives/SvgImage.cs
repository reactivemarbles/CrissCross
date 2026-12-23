// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;

namespace CrissCross.Plot;

/// <summary>Renders and stores an SVG image using a Skia canvas.</summary>
internal sealed class SvgImage : IDisposable
{
    /// <summary>The most times to draw an image whose labels come out blank.</summary>
    internal const int MostAttempts = 10;

    /// <summary>The positions of a label whose letters were lost.</summary>
    private const string BlankLabel = "x=\"\" y=\"\"";

    /// <summary>The stream containing the rendered SVG document.</summary>
    private readonly MemoryStream _stream;

    /// <summary>Indicates whether this image has been disposed.</summary>
    private int _isDisposed;

    /// <summary>The canvas used to render the SVG image.</summary>
    private SKCanvas? _canvas;

    /// <summary>Initializes a new instance of the <see cref="SvgImage"/> class.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    public SvgImage(int width, int height)
    {
        Width = width;
        Height = height;
        _stream = new();
        SKRect rect = new(0, 0, Width, Height);
        _canvas = SKSvgCanvas.Create(rect, _stream);
    }

    /// <summary>Gets the image width in pixels.</summary>
    public int Width { get; }

    /// <summary>Gets the image height in pixels.</summary>
    public int Height { get; }

    /// <summary>Gets the canvas while the image is being rendered.</summary>
    public SKCanvas Canvas => _canvas ?? throw new InvalidOperationException("Canvas cannot be accessed after rendering.");

    /// <summary>Disposes the SVG canvas and stream.</summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _isDisposed, 1) != 0)
        {
            return;
        }

        _canvas?.Dispose();
        _stream.Dispose();
    }

    /// <summary>Draws an SVG document, and draws it again when a label comes out blank.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <param name="draw">Draws the whole image.</param>
    /// <returns>The SVG document text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Draw(int width, int height, Action<SKCanvas> draw) => DrawComplete(() =>
    {
        using SvgImage image = new(width, height);
        draw(image.Canvas);
        return image.GetXml();
    });

    /// <summary>Repeats a drawing until every label has its letters, or the attempts run out.</summary>
    /// <param name="draw">Draws the image and gives its SVG document.</param>
    /// <returns>The last document drawn.</returns>
    /// <remarks>
    /// Skia finds the letters of a label by asking Windows for the glyphs of the font. Windows sometimes answers with a glyph that the font
    /// does not have, and Skia then writes the label without any letters. See https://crbug.com/470146.
    /// </remarks>
    internal static string DrawComplete(Func<string> draw)
    {
        var document = draw();
        for (var attempt = 1; attempt < MostAttempts && document.Contains(BlankLabel, StringComparison.Ordinal); attempt++)
        {
            document = draw();
        }

        return document;
    }

    /// <summary>Gets the rendered SVG document as XML.</summary>
    /// <returns>The SVG document text.</returns>
    internal string GetXml()
    {
        // The SVG document is not guaranteed to be valid until the canvas is disposed.
        // See: https://learn.microsoft.com/en-us/dotnet/api/skiasharp.sksvgcanvas?view=skiasharp-2.88#remarks
        _canvas?.Dispose();

        _canvas = null;
        return Encoding.UTF8.GetString(_stream.ToArray());
    }
}

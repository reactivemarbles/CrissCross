// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Xml.Linq;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the pictures a plot saves, by reading them back.</summary>
public sealed class PlotImageTests
{
    /// <summary>The width of each picture. It differs from the height, so that mixing them up shows.</summary>
    private const int Width = 120;

    /// <summary>The height of each picture.</summary>
    private const int Height = 80;

    /// <summary>The quality of compressed pictures.</summary>
    private const int Quality = 60;

    /// <summary>Every way to save a picture, by the file extension it needs.</summary>
    private static readonly Dictionary<string, Func<Plot, string, SavedImageInfo>> _saves = new(StringComparer.Ordinal)
    {
        [".png"] = static (plot, path) => plot.SavePng(path, Width, Height),
        [".jpg"] = static (plot, path) => plot.SaveJpeg(path, Width, Height, Quality),
        [".bmp"] = static (plot, path) => plot.SaveBmp(path, Width, Height),
        [".webp"] = static (plot, path) => plot.SaveWebp(path, Width, Height, Quality),
        [".svg"] = static (plot, path) => plot.SaveSvg(path, Width, Height),
    };

    /// <summary>Gets each file extension.</summary>
    /// <returns>The extensions.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetExtensions() => [.. _saves.Keys];

    /// <summary>Checks a saved file holds a picture of the right size, whether its format is named or comes from its extension.</summary>
    /// <param name="extension">The file extension.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetExtensions))]
    public async Task SavedFile_HoldsThePicture(string extension)
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            using var plot = new Plot();
            _ = plot.Add.Marker(1, 1);
            var named = _saves[extension](plot, Path.Combine(folder.FullName, $"named{extension}"));
            var guessed = plot.Save(Path.Combine(folder.FullName, $"guessed{extension}"), Width, Height);

            foreach (var saved in new[] { named, guessed })
            {
                await Assert.That((long)saved.FileSize).IsEqualTo(new FileInfo(saved.Path).Length);
                await Assert.That(await ReadSize(saved.Path)).IsEqualTo((Width, Height));
            }
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>Checks a plot refuses sizes and formats that it cannot draw.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvalidPicture_IsRefused()
    {
        using var plot = new Plot();

        await Assert.That(() => plot.GetImage(0, Height)).Throws<ArgumentException>();
        await Assert.That(() => plot.GetImage(Width, 0)).Throws<ArgumentException>();
        await Assert.That(() => plot.Save("unused.png", Width, Height, (ImageFormat)(-1))).Throws<Exception>();
    }

    /// <summary>Checks a web page can hold the picture as text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Html_HoldsThePicture()
    {
        const string Marker = "base64,";
        const string ClassName = "chart";
        using var plot = new Plot();

        var html = plot.GetPngHtml(Width, Height, ClassName);
        var start = html.IndexOf(Marker, StringComparison.Ordinal) + Marker.Length;
        var length = html.AsSpan(start).IndexOfAny('\'', '"');
        using var picture = SKBitmap.Decode(Convert.FromBase64String(html[start..(start + length)]));

        await Assert.That((picture.Width, picture.Height)).IsEqualTo((Width, Height));
        await Assert.That(html).Contains(ClassName);
        await Assert.That(plot.GetSvgHtml(Width, Height)).IsEqualTo(plot.GetSvgXml(Width, Height));
    }

    /// <summary>Checks drawing a vector picture leaves the plot ready to clear the canvas again.</summary>
    /// <param name="clears">Whether the plot clears its canvas.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task VectorPicture_KeepsTheClearSetting(bool clears)
    {
        using var plot = new Plot();
        plot.RenderManager.ClearCanvasBeforeEachRender = clears;

        _ = plot.GetSvgXml(Width, Height);

        await Assert.That(plot.RenderManager.ClearCanvasBeforeEachRender).IsEqualTo(clears);
    }

    /// <summary>Reads the size of a saved picture.</summary>
    /// <param name="path">The path of the file.</param>
    /// <returns>The width and height.</returns>
    private static async Task<(int Width, int Height)> ReadSize(string path)
    {
        if (!path.EndsWith(".svg", StringComparison.Ordinal))
        {
            using var picture = SKBitmap.Decode(await File.ReadAllBytesAsync(path));
            return (picture.Width, picture.Height);
        }

        var root = XDocument.Parse(await File.ReadAllTextAsync(path)).Root!;
        return ((int)root.Attribute("width")!, (int)root.Attribute("height")!);
    }
}

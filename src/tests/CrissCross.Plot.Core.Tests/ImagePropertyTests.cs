// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks pictures keep their pixels when they are made, saved, loaded and resized.</summary>
public sealed class ImagePropertyTests
{
    /// <summary>The largest side of a picture.</summary>
    private const int MaximumSide = 12;

    /// <summary>Makes solid colors.</summary>
    private static readonly Gen<Color> _colors = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (red, green, blue) => new Color(red, green, blue));

    /// <summary>Makes pictures.</summary>
    private static readonly Gen<RectangularGrid<Color>> _pictures =
        from height in Gen.Int[1, MaximumSide]
        from width in Gen.Int[1, MaximumSide]
        from colors in _colors.Array[height * width]
        select ToGrid(colors, height, width);

    /// <summary>Checks the pixels put into a picture come back out, directly and through each format that loses nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pixels_SurviveARoundTrip()
    {
        ImageFormat[] exactFormats = [ImageFormat.Png, ImageFormat.Bmp, ImageFormat.Webp];
        var checks = PropertyCheck.Holds(_pictures, pixels =>
        {
            using var image = new Image(pixels);
            return HasPixels(image, pixels) && Array.TrueForAll(exactFormats, format =>
            {
                using var loaded = new Image(image.GetImageBytes(format));
                return HasPixels(loaded, pixels);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks gray pictures keep their shades, and comparing two finds each pixel that changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GrayPictures_CompareByPixel()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_pictures, Gen.Byte), static input =>
        {
            var (pixels, shade) = input;
            var (height, width) = (pixels.GetLength(0), pixels.GetLength(1));
            var grays = new RectangularGrid<byte>(height, width);
            var (changed, total, largest) = (0, 0, 0);
            for (var i = 0; i < height * width; i++)
            {
                var gray = pixels[i / width, i % width].Red;
                grays[i / width, i % width] = gray;
                var difference = Math.Abs(gray - shade);
                changed += difference > 0 ? 1 : 0;
                total += difference;
                largest = Math.Max(largest, difference);
            }

            using var image = new Image(grays);
            using var flat = new Image(width, height, Color.Gray(shade));
            var diff = new ImageDiff(image, flat);
            var values = image.GetArrayGrayscale();
            using var differences = diff.DifferenceImage!;
            var hasShades = true;
            for (var i = 0; i < height * width; i++)
            {
                hasShades &= values[i / width, i % width] == grays[i / width, i % width]
                    && differences.GetArrayGrayscale()[i / width, i % width] == Math.Abs(grays[i / width, i % width] - shade);
            }

            return hasShades
                && Exactly.Same(diff.NumberOfDifferentPixels, changed)
                && Exactly.Same(diff.TotalDifference, total)
                && Exactly.Same(diff.MaxDifference, largest)
                && new ImageDiff(image, image, false) is { NumberOfDifferentPixels: 0, DifferenceImage: null };
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks doubling a picture without smoothing repeats each pixel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scaled_RepeatsPixels()
    {
        const int Twice = 2;
        var checks = PropertyCheck.Holds(_pictures, static pixels =>
        {
            using var image = new Image(pixels);
            using var scaled = image.Scaled(Twice, false);
            var result = scaled.GetArrayRGB();
            var isRepeated = scaled.Width == image.Width * Twice && scaled.Height == image.Height * Twice;
            for (var i = 0; isRepeated && i < scaled.Width * scaled.Height; i++)
            {
                var (row, column) = Math.DivRem(i, scaled.Width);
                isRepeated = result[row, column] == pixels[row / Twice, column / Twice];
            }

            using var smooth = image.Scaled(1, Twice);
            return isRepeated && smooth.Size == new PixelSize(image.Width, image.Height * Twice);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks brightening a picture makes its brightest channel full, and leaves a black picture alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Autoscaled_UsesTheFullRange()
    {
        var checks = PropertyCheck.Holds(_pictures, static pixels =>
        {
            using var image = new Image(pixels);
            using var bright = image.GetAutoscaledImage();
            var (before, after) = (GetBrightest(pixels), GetBrightest(bright.GetArrayRGB()));
            return after == (before == 0 ? 0 : byte.MaxValue);
        });
        using var black = new Image(new PixelSize(1, 1));
        using var stillBlack = black.GetAutoscaledImage();

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(stillBlack.GetArrayRGB()[0, 0]).IsEqualTo(Colors.Black);
    }

    /// <summary>Checks a saved plot has the colors of the plot, in every format.</summary>
    /// <param name="extension">The file extension.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(".png")]
    [Arguments(".bmp")]
    [Arguments(".jpg")]
    [Arguments(".webp")]
    public async Task SavedPlots_KeepTheirColors(string extension)
    {
        const int Side = 40;

        // JPEG is lossy, and its rounding differs between processors.
        const int Dark = 40;
        var path = Path.Combine(Path.GetTempPath(), Path.ChangeExtension(Path.GetRandomFileName(), extension));
        try
        {
            using var plot = new Plot();
            plot.FigureBackground.Color = Colors.Red;
            var info = plot.Save(path, Side, Side);
            using var image = new Image(path);
            var corner = image.GetArrayRGB()[0, 0];

            await Assert.That(corner.Red).IsGreaterThan((byte)(byte.MaxValue - Dark));
            await Assert.That(corner.Blue).IsLessThan((byte)Dark);
            await Assert.That(info.FileSize).IsEqualTo((int)new FileInfo(path).Length);
            await Assert.That(info.Path).IsEqualTo(path);
            await Assert.That(info.ToString()).Contains($"{Side}x{Side}").And.Contains(path);
            await Assert.That(info.GetViewerHtml(1)).Contains($"width=\"{Side}\"").And.Contains("refresh=1000").And.DoesNotContain("{{");
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks an SVG file reports its size in bytes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveSvg_ReportsItsSize()
    {
        const int Side = 200;
        var path = Path.Combine(Path.GetTempPath(), Path.ChangeExtension(Path.GetRandomFileName(), ".svg"));
        try
        {
            using var plot = new Plot();
            plot.Axes.Title.Label.Text = "\u00e9\u00e8";
            var info = plot.Save(path, Side, Side);

            await Assert.That(info.FileSize).IsEqualTo((int)new FileInfo(path).Length);
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks data that is not a picture is refused at once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnreadableData_Throws()
    {
        using var image = new Image(1, 1);

        await Assert.That(static () => new Image([1])).Throws<ArgumentException>();
        await Assert.That(static () => new Image(Path.GetRandomFileName())).Throws<FileNotFoundException>();
        await Assert.That(() => image.Save(Path.GetRandomFileName(), ImageFormat.Svg)).Throws<ArgumentException>();
        await Assert.That(() => new ImageDiff(image, new Image(1, 1 + 1))).Throws<InvalidOperationException>();
    }

    /// <summary>Checks each file extension gives its format, whatever its case.</summary>
    /// <param name="filename">The file name.</param>
    /// <param name="format">The format.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a.jpg", ImageFormat.Jpeg)]
    [Arguments("a.JPEG", ImageFormat.Jpeg)]
    [Arguments("a.png", ImageFormat.Png)]
    [Arguments("a.Bmp", ImageFormat.Bmp)]
    [Arguments("a.webp", ImageFormat.Webp)]
    [Arguments("a.svg", ImageFormat.Svg)]
    public async Task FromFilename_FindsTheFormat(string filename, ImageFormat format) => await Assert.That(ImageFormats.FromFilename(filename)).IsEqualTo(format);

    /// <summary>Checks a file name without a known picture extension is refused.</summary>
    /// <param name="filename">The file name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a")]
    [Arguments("a.txt")]
    public async Task FromFilename_UnknownFormat_Throws(string filename) => await Assert.That(() => ImageFormats.FromFilename(filename)).Throws<ArgumentException>();

    /// <summary>Checks the sample pictures have the asked size and are not blank.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SampleImages_AreNotBlank()
    {
        const int Width = 60;
        const int Height = 50;
        Image[] samples = [SampleImages.ScottPlotLogo(Width, Height), SampleImages.NoiseGrayscale(Width, Height), SampleImages.NoisyText("abc", Width, Height)];
        foreach (var sample in samples)
        {
            using (sample)
            {
                await Assert.That(sample.Size).IsEqualTo(new(Width, Height));
                await Assert.That(new ImageDiff(sample, new Image(Width, Height)).NumberOfDifferentPixels).IsGreaterThan(0);
            }
        }

        using var logo = SampleImages.ScottPlotLogo();
        using var wide = SampleImages.ScottPlotLogo(Width);
        using var painting = SampleImages.MonaLisa();
        await Assert.That(logo.Height).IsEqualTo(wide.Height);
        await Assert.That(painting.Height).IsEqualTo(SampleData.MonaLisa().GetLength(0));
    }

    /// <summary>Puts pixels into a grid.</summary>
    /// <param name="colors">The colors, row by row.</param>
    /// <param name="height">The number of rows.</param>
    /// <param name="width">The number of columns.</param>
    /// <returns>The grid.</returns>
    private static RectangularGrid<Color> ToGrid(Color[] colors, int height, int width)
    {
        var grid = new RectangularGrid<Color>(height, width);
        for (var i = 0; i < colors.Length; i++)
        {
            grid[i / width, i % width] = colors[i];
        }

        return grid;
    }

    /// <summary>Checks the pixels of a picture.</summary>
    /// <param name="image">The picture.</param>
    /// <param name="pixels">The pixels wanted.</param>
    /// <returns>Whether they match.</returns>
    private static bool HasPixels(Image image, RectangularGrid<Color> pixels)
    {
        var actual = image.GetArrayRGB();
        var matches = image.Width == pixels.GetLength(1) && image.Height == pixels.GetLength(0);
        for (var i = 0; matches && i < image.Width * image.Height; i++)
        {
            matches = actual[i / image.Width, i % image.Width] == pixels[i / image.Width, i % image.Width];
        }

        return matches;
    }

    /// <summary>Finds the brightest channel of any pixel.</summary>
    /// <param name="pixels">The pixels.</param>
    /// <returns>The value.</returns>
    private static byte GetBrightest(RectangularGrid<Color> pixels)
    {
        byte brightest = 0;
        for (var i = 0; i < pixels.GetLength(0) * pixels.GetLength(1); i++)
        {
            var color = pixels[i / pixels.GetLength(1), i % pixels.GetLength(1)];
            brightest = Math.Max(brightest, Math.Max(color.Red, Math.Max(color.Green, color.Blue)));
        }

        return brightest;
    }
}

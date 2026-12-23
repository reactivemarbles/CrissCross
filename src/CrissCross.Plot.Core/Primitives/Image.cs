// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CrissCross.Plot.IO;

namespace CrissCross.Plot;

/// <summary>Bitmap representation of an image with helper methods for manipulating the image and enabling IO with other platforms.</summary>
[System.Diagnostics.DebuggerDisplay("Image: {Width}")]
public class Image : IDisposable
{
    /// <summary>Number of color channels in an RGB pixel.</summary>
    private const int RgbChannelCount = 3;

    /// <summary>Bit shift for the green channel in packed pixels.</summary>
    private const int GreenChannelShift = 8;

    /// <summary>Bit shift for the blue channel in packed pixels.</summary>
    private const int RedChannelShift = 16;

    /// <summary>Bit shift for the alpha channel in packed pixels.</summary>
    private const int AlphaChannelShift = 24;

    /// <summary>Byte offset of the green component in a pixel.</summary>
    private const int GreenPixelOffset = 1;

    /// <summary>Byte offset of the blue component in a pixel.</summary>
    private const int BluePixelOffset = 2;

    /// <summary>Divisor used to calculate the mean of RGB color channels.</summary>
    private const int RgbChannelDivisor = RgbChannelCount;

    /// <summary>Indicates whether this instance has released its image resource.</summary>
    private bool _isDisposed;

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="surface">The surface to snapshot.</param>
    public Image(SKSurface surface)
    {
        ArgumentExceptionHelper.ThrowIfNull(surface);
        SKImage = surface.Snapshot();
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="filename">The image file path.</param>
    /// <exception cref="FileNotFoundException">Thrown when <c>!File.Exists(filename)</c>.</exception>
    public Image(string filename)
    {
        if (!File.Exists(filename))
        {
            throw new FileNotFoundException(filename);
        }

        var bytes = File.ReadAllBytes(filename);
        SKImage = Decode(bytes);
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="bytes">The encoded image data.</param>
    public Image(byte[] bytes)
    {
        ArgumentExceptionHelper.ThrowIfNull(bytes);
        SKImage = Decode(bytes);
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="bmp">The bitmap to copy.</param>
    public Image(SKBitmap bmp)
    {
        ArgumentExceptionHelper.ThrowIfNull(bmp);
        SKImage = SKImage.FromBitmap(bmp);
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    public Image(int width, int height)
        : this(width, height, Colors.Black)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="size">The image dimensions in pixels.</param>
    public Image(PixelSize size)
        : this((int)size.Width, (int)size.Height, Colors.Black)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <param name="color">The initial fill color.</param>
    public Image(int width, int height, Color color)
    {
        using var surface = SKSurface.Create(new SKImageInfo(width, height));
        surface.Canvas.Clear(color.ToSKColor());
        SKImage = surface.Snapshot();
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="pixelArray">The grayscale value for each pixel.</param>
    public Image(RectangularGrid<byte> pixelArray)
    {
        ArgumentExceptionHelper.ThrowIfNull(pixelArray);
        var (height, width) = (pixelArray.GetLength(0), pixelArray.GetLength(1));
        using var bitmap = CreateBitmap(width, height);
        var pixels = MemoryMarshal.Cast<byte, uint>(bitmap.GetPixelSpan());
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var value = pixelArray[y, x];
                pixels[(y * width) + x] = PackOpaque(value, value, value);
            }
        }

        SKImage = Share(bitmap);
    }

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    /// <param name="pixelArray">The color channel values for each pixel.</param>
    public Image(RectangularGrid<Color> pixelArray)
    {
        ArgumentExceptionHelper.ThrowIfNull(pixelArray);
        var (height, width) = (pixelArray.GetLength(0), pixelArray.GetLength(1));
        using var bitmap = CreateBitmap(width, height);
        var pixels = MemoryMarshal.Cast<byte, uint>(bitmap.GetPixelSpan());
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var color = pixelArray[y, x];
                pixels[(y * width) + x] = PackOpaque(color.Red, color.Green, color.Blue);
            }
        }

        SKImage = Share(bitmap);
    }

    /// <summary>Gets the width of the image in pixels.</summary>
    public int Width => SKImage.Width;

    /// <summary>Gets the height of the image in pixels.</summary>
    public int Height => SKImage.Height;

    /// <summary>Gets the image dimensions in pixels.</summary>
    public PixelSize Size => new(Width, Height);

    /// <summary>Gets the pixel channel ordering used by the image.</summary>
    public PixelFormat PixelFormat =>
        SKImage.ColorType switch
        {
            // ARGB and BGRA are the same bytes interpreted with different endianness.
            SKColorType.Bgra8888 => PixelFormat.Bgra8888,
            SKColorType.Rgba8888 => PixelFormat.Rgba8888,
            _ => PixelFormat.Unknown
        };

    /// <summary>Gets the image alpha representation.</summary>
    public AlphaType AlphaType => SKImage.AlphaType switch
    {
        SKAlphaType.Unknown => AlphaType.Unknown,
        SKAlphaType.Opaque => AlphaType.Opaque,
        SKAlphaType.Premul => AlphaType.Premultiplied,
        SKAlphaType.Unpremul => AlphaType.Unpremultiplied,
        _ => AlphaType.Unknown
    };

    /// <summary>Gets the underlying Skia image.</summary>
    internal SKImage SKImage { get; }

    /// <summary>Encodes the image as a platform-independent byte array.</summary>
    /// <param name="format">The desired encoded image format.</param>
    /// <param name="quality">The quality value used by lossy encoders.</param>
    /// <returns>The encoded image bytes.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "SST2309", Justification = "Optional encoding defaults are part of the established public API.")]
    public byte[] GetImageBytes(ImageFormat format = ImageFormat.Png, int quality = 100)
    {
        var encodedFormat = format.ToSKFormat();

        if (format == ImageFormat.Bmp)
        {
            return GetBitmapBytes();
        }

        using var encodedData = SKImage.Encode(encodedFormat, quality);
        return encodedData.ToArray();
    }

    /// <summary>Saves the image as a JPEG file.</summary>
    /// <param name="path">The destination path.</param>
    /// <param name="quality">The JPEG quality from 0 to 100.</param>
    /// <returns>Information about the saved file.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "SST2309", Justification = "The optional quality default is part of the established public API.")]
    public SavedImageInfo SaveJpeg(string path, int quality = 85)
    {
        var bytes = GetImageBytes(ImageFormat.Jpeg, quality);
        File.WriteAllBytes(path, bytes);
        return new(path, bytes.Length);
    }

    /// <summary>Saves the image as a PNG file.</summary>
    /// <param name="path">The destination path.</param>
    /// <returns>Information about the saved file.</returns>
    public SavedImageInfo SavePng(string path)
    {
        var bytes = GetImageBytes();
        File.WriteAllBytes(path, bytes);
        return new(path, bytes.Length);
    }

    /// <summary>Saves the image as a BMP file.</summary>
    /// <param name="path">The destination path.</param>
    /// <returns>Information about the saved file.</returns>
    public SavedImageInfo SaveBmp(string path)
    {
        var bytes = GetImageBytes(ImageFormat.Bmp);
        File.WriteAllBytes(path, bytes);
        return new(path, bytes.Length);
    }

    /// <summary>Saves the image as a WebP file.</summary>
    /// <param name="path">The destination path.</param>
    /// <param name="quality">The WebP quality from 0 to 100.</param>
    /// <returns>Information about the saved file.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "SST2309", Justification = "The optional quality default is part of the established public API.")]
    public SavedImageInfo SaveWebp(string path, int quality = 85)
    {
        var bytes = GetImageBytes(ImageFormat.Webp, quality);
        File.WriteAllBytes(path, bytes);
        return new(path, bytes.Length);
    }

    /// <summary>Saves the image using the requested format.</summary>
    /// <param name="path">The destination path.</param>
    /// <param name="format">The output image format.</param>
    /// <param name="quality">The quality value used by lossy encoders.</param>
    /// <returns>Information about the saved file.</returns>
    /// <exception cref="ArgumentException">An argument is not valid.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "SST2309", Justification = "Optional output defaults are part of the established public API.")]
    public SavedImageInfo Save(string path, ImageFormat format = ImageFormat.Png, int quality = 85) => format switch
        {
            ImageFormat.Png => SavePng(path),
            ImageFormat.Jpeg => SaveJpeg(path, quality),
            ImageFormat.Webp => SaveWebp(path, quality),
            ImageFormat.Bmp => SaveBmp(path),
            _ => throw new ArgumentException($"Unsupported image format: {format}"),
        };

    /// <summary>Releases the image resources.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Draws the image onto the specified canvas.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="target">The destination rectangle.</param>
    /// <param name="paint">The paint settings.</param>
    /// <param name="antiAlias">Whether to use antialiasing while resizing.</param>
    public void Render(SKCanvas canvas, PixelRect target, Paint paint, bool antiAlias)
    {
        paint.Color = Colors.White;
        paint.SetResizeFilter(antiAlias ? ResizeFilter.Bicubic : ResizeFilter.NearestNeighbor);
        paint.IsAntialias = antiAlias;
        Drawing.DrawImage(canvas, SKImage, target, paint);
    }

    /// <summary>Returns the image as a two-dimensional grayscale byte array.</summary>
    /// <returns>A grayscale value for each pixel, indexed by row then column.</returns>
    public RectangularGrid<byte> GetArrayGrayscale()
    {
        using var bmp = ReadPixels(SKImage);

        ReadOnlySpan<byte> pixelBytes = bmp.GetPixelSpan();
        var grayscaleBytes = new RectangularGrid<byte>(bmp.Height, bmp.Width);
        for (int y = 0; y < bmp.Height; y++)
        {
            for (int x = 0; x < bmp.Width; x++)
            {
                var offset = ((y * bmp.Width) + x) * bmp.BytesPerPixel;
                var red = pixelBytes[offset];
                var green = pixelBytes[offset + GreenPixelOffset];
                var blue = pixelBytes[offset + BluePixelOffset];
                grayscaleBytes[y, x] = (byte)((red + green + blue) / RgbChannelDivisor);
            }
        }

        return grayscaleBytes;
    }

    /// <summary>Returns the image as a rectangular grid of RGB colors.</summary>
    /// <returns>Color channel values for each pixel, indexed by row then column.</returns>
    public RectangularGrid<Color> GetArrayRGB()
    {
        using var bmp = ReadPixels(SKImage);

        ReadOnlySpan<byte> pixelBytes = bmp.GetPixelSpan();
        var rgbBytes = new RectangularGrid<Color>(bmp.Height, bmp.Width);
        for (int y = 0; y < bmp.Height; y++)
        {
            for (int x = 0; x < bmp.Width; x++)
            {
                var offset = ((y * bmp.Width) + x) * bmp.BytesPerPixel;
                var red = pixelBytes[offset];
                var green = pixelBytes[offset + GreenPixelOffset];
                var blue = pixelBytes[offset + BluePixelOffset];
                rgbBytes[y, x] = new(blue, green, red);
            }
        }

        return rgbBytes;
    }

    /// <summary>Returns a new image with brightness and contrast scaled to the data range.</summary>
    /// <returns>An image with its brightest color channel mapped to the maximum byte value.</returns>
    public Image GetAutoscaledImage()
    {
        var values = GetArrayRGB();

        byte maxValue = 0;
        for (int y = 0; y < values.GetLength(0); y++)
        {
            for (int x = 0; x < values.GetLength(1); x++)
            {
                var color = values[y, x];
                maxValue = Math.Max(maxValue, Math.Max(color.Red, Math.Max(color.Green, color.Blue)));
            }
        }

        if (maxValue == 0)
        {
            return new(values);
        }

        for (int y = 0; y < values.GetLength(0); y++)
        {
            for (int x = 0; x < values.GetLength(1); x++)
            {
                var color = values[y, x];
                values[y, x] = new(
                    (byte)((double)color.Red / maxValue * byte.MaxValue),
                    (byte)((double)color.Green / maxValue * byte.MaxValue),
                    (byte)((double)color.Blue / maxValue * byte.MaxValue));
            }
        }

        return new(values);
    }

    /// <summary>Returns an image scaled uniformly by the specified factor.</summary>
    /// <param name="scale">The factor applied to both dimensions.</param>
    /// <param name="antiAlias">Whether to use antialiasing while resizing.</param>
    /// <returns>The scaled image.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "SST2309", Justification = "The optional antialiasing default is part of the established public API.")]
    public Image Scaled(double scale, bool antiAlias = true) => Scaled(scale, scale, antiAlias);

    /// <summary>Returns an image scaled by the specified horizontal and vertical factors.</summary>
    /// <param name="scaleX">The factor applied to the width.</param>
    /// <param name="scaleY">The factor applied to the height.</param>
    /// <param name="antiAlias">Whether to use antialiasing while resizing.</param>
    /// <returns>The scaled image.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "SST2309", Justification = "The optional antialiasing default is part of the established public API.")]
    public Image Scaled(double scaleX, double scaleY, bool antiAlias = true) => Resized((int)(scaleX * Width), (int)(scaleY * Height), antiAlias);

    /// <summary>Returns an image resized to the specified dimensions.</summary>
    /// <param name="newWidth">The output width in pixels.</param>
    /// <param name="newHeight">The output height in pixels.</param>
    /// <param name="antiAlias">Whether to use antialiasing while resizing.</param>
    /// <returns>The resized image.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "SST2309", Justification = "The optional antialiasing default is part of the established public API.")]
    public Image Resized(int newWidth, int newHeight, bool antiAlias = true)
    {
        PixelRect newRect = new(0, newWidth, newHeight, 0);

        using var paint = Paint.NewDisposablePaint();
        paint.SetResizeFilter(antiAlias ? ResizeFilter.Bicubic : ResizeFilter.NearestNeighbor);
        using var targetBitmap = CreateBitmap(newWidth, newHeight);
        using SKCanvas targetCanvas = new(targetBitmap);
        Drawing.DrawImage(targetCanvas, SKImage, newRect, paint);

        targetCanvas.Flush();
        return new(targetBitmap);
    }

    /// <summary>Releases managed image resources.</summary>
    /// <param name="disposing"><see langword="true"/> when called by <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed || !disposing)
        {
            return;
        }

        SKImage.Dispose();
        _isDisposed = true;
    }

    /// <summary>Creates bitmap-encoded bytes from a Skia image.</summary>
    /// <param name="image">The image to encode.</param>
    /// <returns>The BMP file bytes.</returns>
    private static byte[] GetBitmapBytes(SKImage image)
    {
        using var bitmap = ReadPixels(image);
        ReadOnlySpan<byte> pixels = bitmap.GetPixelSpan();
        var bitmapBytes = new byte[BitmapHeader.FileHeaderSize + pixels.Length];
        MemoryMarshal.Cast<byte, BitmapHeader>(bitmapBytes.AsSpan(0, BitmapHeader.FileHeaderSize))[0] = new(image.Width, image.Height);
        pixels.CopyTo(bitmapBytes.AsSpan(BitmapHeader.FileHeaderSize));
        return bitmapBytes;
    }

    /// <summary>Copies the pixels of an image in blue, green, red, alpha order, whatever order this platform prefers.</summary>
    /// <param name="image">The image.</param>
    /// <returns>A bitmap that the caller disposes.</returns>
    private static SKBitmap ReadPixels(SKImage image)
    {
        SKBitmap bitmap = new(new SKImageInfo(image.Width, image.Height, SKColorType.Bgra8888, SKAlphaType.Premul));
        RequireSuccess(image.ReadPixels(bitmap.Info, bitmap.GetPixels(), bitmap.RowBytes, 0, 0));
        return bitmap;
    }

    /// <summary>Creates an empty bitmap that holds blue, green, red and alpha.</summary>
    /// <param name="width">The width, in pixels.</param>
    /// <param name="height">The height, in pixels.</param>
    /// <returns>The bitmap.</returns>
    private static SKBitmap CreateBitmap(int width, int height) => new(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul));

    /// <summary>Makes an image from a finished bitmap without copying its pixels.</summary>
    /// <param name="bitmap">The bitmap, which can no longer change.</param>
    /// <returns>The image.</returns>
    private static SKImage Share(SKBitmap bitmap)
    {
        bitmap.SetImmutable();
        return SKImage.FromBitmap(bitmap);
    }

    /// <summary>Packs an opaque color in blue, green, red, alpha order.</summary>
    /// <param name="red">The red channel.</param>
    /// <param name="green">The green channel.</param>
    /// <param name="blue">The blue channel.</param>
    /// <returns>The packed color.</returns>
    private static uint PackOpaque(byte red, byte green, byte blue) =>
        blue | ((uint)green << GreenChannelShift) | ((uint)red << RedChannelShift) | ((uint)byte.MaxValue << AlphaChannelShift);

    /// <summary>Decodes a picture file.</summary>
    /// <param name="bytes">The contents of the file.</param>
    /// <returns>The image.</returns>
    /// <exception cref="ArgumentException">The bytes are not a picture that can be read.</exception>
    private static SKImage Decode(byte[] bytes) =>
        SKImage.FromEncodedData(bytes) ?? throw new ArgumentException("The data is not a picture that can be read.", nameof(bytes));

    /// <summary>Reports that SkiaSharp could not copy pixels.</summary>
    /// <param name="succeeded">Whether it could.</param>
    /// <exception cref="InvalidOperationException">SkiaSharp could not copy the pixels.</exception>
    [ExcludeFromCodeCoverage(Justification = "SkiaSharp only fails to copy pixels when its graphics device is lost, which a test cannot cause.")]
    private static void RequireSuccess(bool succeeded)
    {
        if (succeeded)
        {
            return;
        }

        throw new InvalidOperationException("SkiaSharp could not copy the pixels.");
    }

    /// <summary>Returns the image as BMP-encoded bytes.</summary>
    /// <returns>The BMP file bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private byte[] GetBitmapBytes() => GetBitmapBytes(SKImage);
}

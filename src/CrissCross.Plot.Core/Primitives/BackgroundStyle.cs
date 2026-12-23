// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Defines the background color, fill, and optional image for a plot.</summary>
[System.Diagnostics.DebuggerDisplay("BackgroundStyle: {Color}")]
public class BackgroundStyle : IDisposable
{
    /// <summary>Gets or sets whether to antialias the background image.</summary>
    public bool AntiAlias { get; set; } = true;

    /// <summary>Gets or sets the background color.</summary>
    public Color Color { get => FillStyle.Color; set => FillStyle.Color = value; }

    /// <summary>Gets or sets the background fill style.</summary>
    public FillStyle FillStyle { get; set; } = new() { IsVisible = true, Color = Colors.White, };

    /// <summary>Gets or sets how the background image is sized and positioned.</summary>
    public ImagePosition ImagePosition { get; set; } = ImagePosition.Stretch;

    /// <summary>Gets or sets the background image. The caller owns the image and disposes it.</summary>
    public Image? Image { get; set; }

    /// <summary>Releases the resources of a derived style. The image belongs to the caller.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Gets the rectangle occupied by the background image in a target area.</summary>
    /// <param name="targetRect">The target rectangle.</param>
    /// <returns>The image rectangle, or <see cref="PixelRect.Zero"/> when no image is set.</returns>
    public PixelRect GetImageRect(PixelRect targetRect) => Image is null
        ? PixelRect.Zero
        : ImagePosition.GetRect(Image.Size, targetRect);

    /// <summary>Renders the background within the specified target area.</summary>
    /// <param name="rp">The render pack providing the canvas and paint.</param>
    /// <param name="target">The target rectangle.</param>
    public void Render(RenderPack rp, PixelRect target)
    {
        Drawing.FillRectangle(rp.Canvas, target, rp.Paint, FillStyle);

        if (Image is null)
        {
            return;
        }

        var imgRect = ImagePosition.GetRect(Image.Size, target);
        Image.Render(rp.Canvas, imgRect, rp.Paint, AntiAlias);
    }

    /// <summary>Releases the resources of a derived style.</summary>
    /// <param name="disposing">Whether managed resources should be released.</param>
    protected virtual void Dispose(bool disposing)
    {
        // This class holds nothing to release.
    }
}

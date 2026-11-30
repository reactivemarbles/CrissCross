// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Provides sizing operations for image positions.</summary>
public static class ImageScaleModeExtensions
{
    /// <summary>Gets the divisor used to calculate half of a dimension.</summary>
    private const float HalfDivisor = 2;

    /// <summary>Extension members for <see cref="ImagePosition"/>.</summary>
    /// <param name="position">The image position to extend.</param>
    extension(ImagePosition position)
    {
        /// <summary>Gets the image rectangle to display inside a target rectangle.</summary>
        /// <param name="imageSize">The size of the image.</param>
        /// <param name="targetRect">The rectangle in which to display the image.</param>
        /// <returns>The rectangle occupied by the image.</returns>
        public PixelRect GetRect(PixelSize imageSize, PixelRect targetRect)
        {
            var imgWidth = imageSize.Width;
            var imgHeight = imageSize.Height;

            switch (position)
            {
                case ImagePosition.TopLeft:
                {
                    var left = targetRect.Left;
                    var top = targetRect.Top;
                    var right = left + imgWidth;
                    return new(left, right, top + imgHeight, top);
                }

                case ImagePosition.Center:
                {
                    var left = targetRect.HorizontalCenter - (imgWidth / HalfDivisor);
                    var top = targetRect.VerticalCenter - (imgHeight / HalfDivisor);
                    var right = left + imgWidth;
                    return new(left, right, top + imgHeight, top);
                }

                case ImagePosition.Stretch:
                    return targetRect;

                case ImagePosition.Fill:
                {
                    var ratioX = targetRect.Width / imgWidth;
                    var minRatio = Math.Min(ratioX, targetRect.Height / imgHeight);
                    var width = minRatio * imgWidth;
                    var height = minRatio * imgHeight;
                    var left = targetRect.HorizontalCenter - (width / HalfDivisor);
                    var right = targetRect.HorizontalCenter + (width / HalfDivisor);
                    var bottom = targetRect.VerticalCenter + (height / HalfDivisor);
                    var top = targetRect.VerticalCenter - (height / HalfDivisor);
                    return new(left, right, bottom, top);
                }

                case ImagePosition.Zoom:
                {
                    var ratioX = targetRect.Width / imgWidth;
                    var maxRatio = Math.Max(ratioX, targetRect.Height / imgHeight);
                    var width = maxRatio * imgWidth;
                    var height = maxRatio * imgHeight;
                    var left = targetRect.HorizontalCenter - (width / HalfDivisor);
                    var right = targetRect.HorizontalCenter + (width / HalfDivisor);
                    var bottom = targetRect.VerticalCenter + (height / HalfDivisor);
                    var top = targetRect.VerticalCenter - (height / HalfDivisor);
                    return new(left, right, bottom, top);
                }

                default:
                    throw new ArgumentOutOfRangeException(nameof(position), position, "The image position is not supported.");
            }
        }
    }
}

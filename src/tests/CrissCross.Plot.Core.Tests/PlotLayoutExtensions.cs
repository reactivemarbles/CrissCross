// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Draws plots for tests that check positions and limits, not pictures.</summary>
internal static class PlotLayoutExtensions
{
    /// <summary>The default width of a drawing.</summary>
    private const int DefaultWidth = 400;

    /// <summary>The default height of a drawing.</summary>
    private const int DefaultHeight = 300;

    /// <summary>Draws a plot without its picture.</summary>
    /// <param name="plot">The plot.</param>
    extension(Plot plot)
    {
        /// <summary>Runs every step of a drawing without painting pixels, which take most of the time.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void DrawLayout() => plot.DrawLayout(DefaultWidth, DefaultHeight);

        /// <summary>Runs every step of a drawing without painting pixels, which take most of the time.</summary>
        /// <param name="width">The width of the drawing.</param>
        /// <param name="height">The height of the drawing.</param>
        internal void DrawLayout(int width, int height)
        {
            using var canvas = new SKNoDrawCanvas(width, height);
            plot.Render(canvas, width, height);
        }
    }
}

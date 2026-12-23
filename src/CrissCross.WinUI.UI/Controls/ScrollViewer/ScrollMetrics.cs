// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Holds the position and sizes of a scroll viewer at one moment.</summary>
/// <param name="HorizontalOffset">The distance scrolled from the left edge.</param>
/// <param name="VerticalOffset">The distance scrolled from the top edge.</param>
/// <param name="ViewportWidth">The width of the visible area.</param>
/// <param name="ViewportHeight">The height of the visible area.</param>
/// <param name="ExtentWidth">The width of the whole content.</param>
/// <param name="ExtentHeight">The height of the whole content.</param>
internal readonly record struct ScrollMetrics(
    double HorizontalOffset,
    double VerticalOffset,
    double ViewportWidth,
    double ViewportHeight,
    double ExtentWidth,
    double ExtentHeight);

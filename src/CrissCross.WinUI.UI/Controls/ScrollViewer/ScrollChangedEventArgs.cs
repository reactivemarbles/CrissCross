// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Describes a change of the scroll position, the viewport or the content size.</summary>
[DebuggerDisplay("{HorizontalOffset}, {VerticalOffset}")]
public sealed class ScrollChangedEventArgs : EventArgs
{
    /// <summary>Initializes a new instance of the <see cref="ScrollChangedEventArgs"/> class.</summary>
    /// <param name="previous">The position and sizes before the change.</param>
    /// <param name="current">The position and sizes after the change.</param>
    internal ScrollChangedEventArgs(in ScrollMetrics previous, in ScrollMetrics current)
    {
        HorizontalOffset = current.HorizontalOffset;
        VerticalOffset = current.VerticalOffset;
        ViewportWidth = current.ViewportWidth;
        ViewportHeight = current.ViewportHeight;
        ExtentWidth = current.ExtentWidth;
        ExtentHeight = current.ExtentHeight;
        HorizontalChange = current.HorizontalOffset - previous.HorizontalOffset;
        VerticalChange = current.VerticalOffset - previous.VerticalOffset;
        ViewportWidthChange = current.ViewportWidth - previous.ViewportWidth;
        ViewportHeightChange = current.ViewportHeight - previous.ViewportHeight;
        ExtentWidthChange = current.ExtentWidth - previous.ExtentWidth;
        ExtentHeightChange = current.ExtentHeight - previous.ExtentHeight;
    }

    /// <summary>Gets the new horizontal offset.</summary>
    public double HorizontalOffset { get; }

    /// <summary>Gets the new vertical offset.</summary>
    public double VerticalOffset { get; }

    /// <summary>Gets the new width of the visible area.</summary>
    public double ViewportWidth { get; }

    /// <summary>Gets the new height of the visible area.</summary>
    public double ViewportHeight { get; }

    /// <summary>Gets the new width of the whole content.</summary>
    public double ExtentWidth { get; }

    /// <summary>Gets the new height of the whole content.</summary>
    public double ExtentHeight { get; }

    /// <summary>Gets how far the content moved horizontally.</summary>
    public double HorizontalChange { get; }

    /// <summary>Gets how far the content moved vertically.</summary>
    public double VerticalChange { get; }

    /// <summary>Gets how much the width of the visible area changed.</summary>
    public double ViewportWidthChange { get; }

    /// <summary>Gets how much the height of the visible area changed.</summary>
    public double ViewportHeightChange { get; }

    /// <summary>Gets how much the content width changed.</summary>
    public double ExtentWidthChange { get; }

    /// <summary>Gets how much the content height changed.</summary>
    public double ExtentHeightChange { get; }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Places the items of a <see cref="StatusBar"/> in one row.</summary>
[System.Diagnostics.DebuggerDisplay("StatusBarPanel: {_widths}")]
public sealed partial class StatusBarPanel : Panel
{
    /// <summary>The width of each child, kept between layout passes.</summary>
    private double[] _widths = [];

    /// <summary>Whether each child stands at the right end, kept between layout passes.</summary>
    private bool[] _atEnd = [];

    /// <summary>The horizontal place of each child, kept between layout passes.</summary>
    private (double Start, double Length)[] _slots = [];

    /// <summary>Gets the horizontal place of each item.</summary>
    /// <param name="widths">The width that each item needs.</param>
    /// <param name="atEnd">Whether each item stands at the right end.</param>
    /// <param name="available">The width of the row.</param>
    /// <param name="slots">Receives the start and the length of each item.</param>
    /// <remarks>End items keep their order, so the last one touches the right edge. The last start item fills the space between.</remarks>
    internal static void Arrange(ReadOnlySpan<double> widths, ReadOnlySpan<bool> atEnd, double available, Span<(double Start, double Length)> slots)
    {
        var end = available;
        var lastStart = -1;
        for (var index = widths.Length - 1; index >= 0; index--)
        {
            if (!atEnd[index])
            {
                lastStart = Math.Max(lastStart, index);
                continue;
            }

            var length = Math.Min(widths[index], end);
            end -= length;
            slots[index] = (end, length);
        }

        var position = 0D;
        for (var index = 0; index <= lastStart; index++)
        {
            if (atEnd[index])
            {
                continue;
            }

            var free = Math.Max(0D, end - position);
            var length = index == lastStart ? free : Math.Min(widths[index], free);
            slots[index] = (position, length);
            position += length;
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var width = 0D;
        var height = 0D;
        foreach (var child in Children)
        {
            child.Measure(new(Math.Max(0D, availableSize.Width - width), availableSize.Height));
            width += child.DesiredSize.Width;
            height = Math.Max(height, child.DesiredSize.Height);
        }

        return new(width, height);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var count = Children.Count;
        if (_widths.Length != count)
        {
            _widths = new double[count];
            _atEnd = new bool[count];
            _slots = new (double Start, double Length)[count];
        }

        for (var index = 0; index < count; index++)
        {
            _widths[index] = Children[index].DesiredSize.Width;
            _atEnd[index] = IsAtEnd(Children[index]);
        }

        Arrange(_widths, _atEnd, finalSize.Width, _slots);
        for (var index = 0; index < count; index++)
        {
            Children[index].Arrange(new(_slots[index].Start, 0D, _slots[index].Length, finalSize.Height));
        }

        return finalSize;
    }

    /// <summary>Checks whether a child stands at the right end.</summary>
    /// <param name="child">The child.</param>
    /// <returns><see langword="true"/> for a child, or a container of content, with a right alignment.</returns>
    private static bool IsAtEnd(UIElement child) => child is FrameworkElement
    {
        HorizontalAlignment: HorizontalAlignment.Right,
    }
    || child is ContentControl { Content: FrameworkElement { HorizontalAlignment: HorizontalAlignment.Right } };
}

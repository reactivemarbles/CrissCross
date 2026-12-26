// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Places column headers next to each other and gives those of one group the same width.</summary>
[DebuggerDisplay("{Children.Count} headers")]
public sealed partial class TreeGridHeaderPanel : Panel
{
    /// <summary>The widths found by the last measure pass.</summary>
    private double[] _widths = [];

    /// <summary>Raises the width of each header to the widest one of its group.</summary>
    /// <param name="groups">The group of each header. Headers without a group keep their own width.</param>
    /// <param name="widths">The width that each header needs. It receives the shared widths.</param>
    internal static void ShareWidths(ReadOnlySpan<string?> groups, Span<double> widths)
    {
        var widest = new Dictionary<string, double>(StringComparer.Ordinal);
        for (var i = 0; i < groups.Length; i++)
        {
            if (string.IsNullOrEmpty(groups[i]))
            {
                continue;
            }

            ref var width = ref CollectionsMarshal.GetValueRefOrAddDefault(widest, groups[i]!, out _);
            width = Math.Max(width, widths[i]);
        }

        for (var i = 0; i < groups.Length; i++)
        {
            if (string.IsNullOrEmpty(groups[i]))
            {
                continue;
            }

            widths[i] = widest[groups[i]!];
        }
    }

    /// <summary>Measures the headers and shares the widths inside each group.</summary>
    /// <param name="availableSize">The space for the header row.</param>
    /// <returns>The size of all headers together.</returns>
    protected override Size MeasureOverride(Size availableSize)
    {
        var count = Children.Count;
        if (count == 0)
        {
            _widths = [];
            return default;
        }

        var widths = new double[count];
        var groups = new string?[count];
        var height = 0D;
        for (var i = 0; i < count; i++)
        {
            var child = Children[i];
            child.Measure(new(double.PositiveInfinity, availableSize.Height));
            widths[i] = child.DesiredSize.Width;
            groups[i] = GetHeader(child)?.Group;
            height = Math.Max(height, child.DesiredSize.Height);
        }

        ShareWidths(groups, widths);
        _widths = widths;
        var total = 0D;
        foreach (var width in widths)
        {
            total += width;
        }

        return new(total, height);
    }

    /// <summary>Places the headers from left to right.</summary>
    /// <param name="finalSize">The space of the header row.</param>
    /// <returns>The used size.</returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var left = 0D;
        for (var i = 0; i < Children.Count && i < _widths.Length; i++)
        {
            Children[i].Arrange(new(left, 0D, _widths[i], finalSize.Height));
            left += _widths[i];
        }

        return finalSize;
    }

    /// <summary>Gets the header in a child, which can be a container around it.</summary>
    /// <param name="child">The child of the panel.</param>
    /// <returns>The header, or <c>null</c> for other content.</returns>
    private static TreeGridHeader? GetHeader(UIElement child) =>
        child as TreeGridHeader ?? (child as ContentPresenter)?.Content as TreeGridHeader;
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Places children side by side and continues on a new line when a line is full.</summary>
[System.Diagnostics.DebuggerDisplay("WrapPanel: {Orientation}")]
public partial class WrapPanel : Panel
{
    /// <summary>Property for <see cref="Orientation"/>.</summary>
    public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
        nameof(Orientation),
        typeof(Orientation),
        typeof(WrapPanel),
        new(Orientation.Horizontal, OnLayoutPropertyChanged));

    /// <summary>Property for <see cref="ItemWidth"/>.</summary>
    public static readonly DependencyProperty ItemWidthProperty = DependencyProperty.Register(
        nameof(ItemWidth),
        typeof(double),
        typeof(WrapPanel),
        new(double.NaN, OnLayoutPropertyChanged));

    /// <summary>Property for <see cref="ItemHeight"/>.</summary>
    public static readonly DependencyProperty ItemHeightProperty = DependencyProperty.Register(
        nameof(ItemHeight),
        typeof(double),
        typeof(WrapPanel),
        new(double.NaN, OnLayoutPropertyChanged));

    /// <summary>The size of each child, kept between layout passes.</summary>
    private Size[] _sizes = [];

    /// <summary>The place of each child, kept between layout passes.</summary>
    private Rect[] _slots = [];

    /// <summary>Gets or sets the direction in which children follow each other. The default is horizontal.</summary>
    public Orientation Orientation
    {
        get => (Orientation)GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>Gets or sets the width of every child. The default, not a number, lets each child choose its width.</summary>
    public double ItemWidth
    {
        get => (double)GetValue(ItemWidthProperty);
        set => SetValue(ItemWidthProperty, value);
    }

    /// <summary>Gets or sets the height of every child. The default, not a number, lets each child choose its height.</summary>
    public double ItemHeight
    {
        get => (double)GetValue(ItemHeightProperty);
        set => SetValue(ItemHeightProperty, value);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var width = ItemWidth;
        var height = ItemHeight;
        Size childSpace = new(
            double.IsNaN(width) ? availableSize.Width : width,
            double.IsNaN(height) ? availableSize.Height : height);
        foreach (var child in Children)
        {
            child.Measure(childSpace);
        }

        var vertical = Orientation == Orientation.Vertical;
        return WrapLayout.Measure(GetSizes(width, height), vertical ? availableSize.Height : availableSize.Width, vertical);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var sizes = GetSizes(ItemWidth, ItemHeight);
        if (_slots.Length != sizes.Length)
        {
            _slots = new Rect[sizes.Length];
        }

        var vertical = Orientation == Orientation.Vertical;
        WrapLayout.Arrange(sizes, vertical ? finalSize.Height : finalSize.Width, vertical, _slots);
        for (var index = 0; index < sizes.Length; index++)
        {
            Children[index].Arrange(_slots[index]);
        }

        return finalSize;
    }

    /// <summary>Lays the panel out again.</summary>
    /// <param name="d">The panel.</param>
    /// <param name="e">The property change, which is not used.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnLayoutPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((WrapPanel)d).InvalidateMeasure();

    /// <summary>Reads the size of each child.</summary>
    /// <param name="width">The fixed width of a child, or not a number.</param>
    /// <param name="height">The fixed height of a child, or not a number.</param>
    /// <returns>The sizes.</returns>
    private Size[] GetSizes(double width, double height)
    {
        var count = Children.Count;
        if (_sizes.Length != count)
        {
            _sizes = new Size[count];
        }

        for (var index = 0; index < count; index++)
        {
            var desired = Children[index].DesiredSize;
            _sizes[index] = new(double.IsNaN(width) ? desired.Width : width, double.IsNaN(height) ? desired.Height : height);
        }

        return _sizes;
    }
}

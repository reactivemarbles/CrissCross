// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;
#else
using System.Windows.Controls;
using Point = System.Windows.Point;
using Size = System.Windows.Size;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shared virtualization orientation, geometry and item scrolling.</summary>
public partial class VirtualizingWrapPanel
{
    /// <summary>Gets or sets the spacing mode used when arranging the items. The default value is Uniform.</summary>
    public SpacingMode SpacingMode
    {
        get => (SpacingMode)GetValue(SpacingModeProperty);
        set => SetValue(SpacingModeProperty, value);
    }

    /// <summary>Gets or sets the direction in which the rows follow each other. The default value is Vertical.</summary>
    public Orientation Orientation
    {
        get => (Orientation)GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Gets or sets a value that specifies the size of the items. The default value is <see cref="Size.Empty"/>, which
    /// takes the size of the first item.
    /// </summary>
    public Size ItemSize
    {
        get => (Size)GetValue(ItemSizeProperty);
        set => SetValue(ItemSizeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the items grow to fill the remaining space of a row.</summary>
    /// <remarks>
    /// The MaxWidth and MaxHeight properties of the root element in the item template limit the growth. The
    /// <see cref="SpacingMode"/> then distributes the rest.
    /// </remarks>
    public bool StretchItems
    {
        get => (bool)GetValue(StretchItemsProperty);
        set => SetValue(StretchItemsProperty, value);
    }

    /// <summary>Gets or sets the size of the single child element.</summary>
    protected Size ChildSize { get; set; }

    /// <summary>Gets or sets the number of rows.</summary>
    protected int RowCount { get; set; }

    /// <summary>Makes the mouse wheel follow the new <see cref="Orientation"/>.</summary>
    protected virtual void OnOrientationChanged() =>
        MouseWheelScrollDirection =
            Orientation == Orientation.Vertical ? ScrollDirection.Vertical : ScrollDirection.Horizontal;

    /// <inheritdoc />
    protected override double GetLineUpScrollAmount() => -Math.Min(ChildSize.Height * ScrollLineDeltaItem, Viewport.Height);

    /// <inheritdoc />
    protected override double GetLineDownScrollAmount() => Math.Min(ChildSize.Height * ScrollLineDeltaItem, Viewport.Height);

    /// <inheritdoc />
    protected override double GetLineLeftScrollAmount() => -Math.Min(ChildSize.Width * ScrollLineDeltaItem, Viewport.Width);

    /// <inheritdoc />
    protected override double GetLineRightScrollAmount() => Math.Min(ChildSize.Width * ScrollLineDeltaItem, Viewport.Width);

    /// <inheritdoc />
    protected override double GetMouseWheelUpScrollAmount() => -Math.Min(ChildSize.Height * MouseWheelDeltaItem, Viewport.Height);

    /// <inheritdoc />
    protected override double GetMouseWheelDownScrollAmount() => Math.Min(ChildSize.Height * MouseWheelDeltaItem, Viewport.Height);

    /// <inheritdoc />
    protected override double GetMouseWheelLeftScrollAmount() => -Math.Min(ChildSize.Width * MouseWheelDeltaItem, Viewport.Width);

    /// <inheritdoc />
    protected override double GetMouseWheelRightScrollAmount() => Math.Min(ChildSize.Width * MouseWheelDeltaItem, Viewport.Width);

    /// <inheritdoc />
    protected override double GetPageUpScrollAmount() => -Viewport.Height;

    /// <inheritdoc />
    protected override double GetPageDownScrollAmount() => Viewport.Height;

    /// <inheritdoc />
    protected override double GetPageLeftScrollAmount() => -Viewport.Width;

    /// <inheritdoc />
    protected override double GetPageRightScrollAmount() => Viewport.Width;

    /// <summary>Gets the position of a point along the row.</summary>
    /// <param name="point">The point.</param>
    /// <returns>A coordinate.</returns>
    protected double GetX(Point point) => Orientation == Orientation.Vertical ? point.X : point.Y;

    /// <summary>Gets the position of a point along the scroll direction.</summary>
    /// <param name="point">The point.</param>
    /// <returns>A coordinate.</returns>
    protected double GetY(Point point) => Orientation == Orientation.Vertical ? point.Y : point.X;

    /// <summary>Gets the length of a size along the row.</summary>
    /// <param name="size">The size.</param>
    /// <returns>A length.</returns>
    protected double GetWidth(Size size) => Orientation == Orientation.Vertical ? size.Width : size.Height;

    /// <summary>Gets the length of a size along the scroll direction.</summary>
    /// <param name="size">The size.</param>
    /// <returns>A length.</returns>
    protected double GetHeight(Size size) => Orientation == Orientation.Vertical ? size.Height : size.Width;

    /// <summary>Creates a size from lengths along the row and along the scroll direction.</summary>
    /// <param name="width">The length along the row.</param>
    /// <param name="height">The length along the scroll direction.</param>
    /// <returns>A size.</returns>
    protected Size CreateSize(double width, double height)
    {
        if (Orientation == Orientation.Horizontal)
        {
            (width, height) = (height, width);
        }

        return new(width, height);
    }

    /// <summary>Creates a rectangle at a position along the row and along the scroll direction.</summary>
    /// <param name="x">The position along the row.</param>
    /// <param name="y">The position along the scroll direction.</param>
    /// <param name="width">The width on the screen.</param>
    /// <param name="height">The height on the screen.</param>
    /// <returns>A rect.</returns>
    protected Rect CreateRect(double x, double y, double width, double height)
    {
        if (Orientation == Orientation.Horizontal)
        {
            (x, y) = (y, x);
        }

        return new(x, y, width, height);
    }
}

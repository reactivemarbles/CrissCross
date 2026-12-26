// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Lays out the column headers and lets the user drag them to another place.</summary>
[DebuggerDisplay("HorizontalOffset = {HorizontalOffset}")]
public sealed partial class GridViewHeaderRowPresenter : GridViewRowPresenterBase
{
    /// <summary>Identifies the <see cref="IndicatorTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty IndicatorTemplateProperty = DependencyProperty.Register(
        nameof(IndicatorTemplate),
        typeof(ControlTemplate),
        typeof(GridViewHeaderRowPresenter),
        new(null, static (d, e) => ((GridViewHeaderRowPresenter)d)._indicator.Template = (ControlTemplate?)e.NewValue));

    /// <summary>Identifies the <see cref="HorizontalOffset"/> dependency property.</summary>
    public static readonly DependencyProperty HorizontalOffsetProperty = DependencyProperty.Register(
        nameof(HorizontalOffset),
        typeof(double),
        typeof(GridViewHeaderRowPresenter),
        new(0D, static (d, _) => ((UIElement)d).InvalidateArrange()));

    /// <summary>The width reserved for the drop indicator.</summary>
    private const double IndicatorWidth = 3D;

    /// <summary>The header after the last column.</summary>
    private readonly GridViewColumnHeader _paddingHeader = new() { Role = GridViewColumnHeaderRole.Padding, IsHitTestVisible = false, IsTabStop = false };

    /// <summary>Shows where a dragged column would be dropped.</summary>
    private readonly ContentControl _indicator = new() { IsTabStop = false, IsHitTestVisible = false, Visibility = Visibility.Collapsed };

    /// <summary>The gap where the dragged column would be dropped.</summary>
    private int _gapIndex;

    /// <summary>Occurs when the user clicks a header. The sender is the <see cref="GridViewColumnHeader"/>.</summary>
    public event EventHandler<RoutedEventArgs>? HeaderClick;

    /// <summary>Gets or sets the template of the mark that shows where a dragged column would be dropped.</summary>
    public ControlTemplate? IndicatorTemplate
    {
        get => (ControlTemplate?)GetValue(IndicatorTemplateProperty);
        set => SetValue(IndicatorTemplateProperty, value);
    }

    /// <summary>Gets or sets how far the rows are scrolled to the side.</summary>
    public double HorizontalOffset
    {
        get => (double)GetValue(HorizontalOffsetProperty);
        set => SetValue(HorizontalOffsetProperty, value);
    }

    /// <summary>Measures the headers after limiting the column widths.</summary>
    /// <param name="availableSize">The amount of area that is available to display the column header row.</param>
    /// <returns>The size the header row needs.</returns>
    protected override Size MeasureOverride(Size availableSize)
    {
        var size = MeasureCells(availableSize);
        _paddingHeader.Measure(availableSize);
        _indicator.Measure(availableSize);
        return new(Math.Min(size.Width, availableSize.Width), size.Height);
    }

    /// <summary>Positions the headers above their columns and cuts off those that are scrolled away.</summary>
    /// <param name="finalSize">The area that is available for the column header row.</param>
    /// <returns>The final size of the column header row.</returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var right = ArrangeCells(finalSize, -HorizontalOffset);
        _paddingHeader.Arrange(new(right, 0D, Math.Max(0D, finalSize.Width - right), finalSize.Height));

        var gapOffset = GridViewLayout.GetGapOffset(GetWidths(), _gapIndex) - HorizontalOffset;
        _indicator.Arrange(new(gapOffset, 0D, IndicatorWidth, finalSize.Height));
        Clip = new RectangleGeometry { Rect = new(0D, 0D, finalSize.Width, finalSize.Height) };
        return finalSize;
    }

    /// <inheritdoc/>
    private protected override UIElement CreateCell(GridViewColumn column)
    {
        if (column.Header is not GridViewColumnHeader header)
        {
            header = new() { Content = column.Header, ContentTemplate = column.HeaderTemplate ?? View?.ColumnHeaderTemplate };
            if ((column.HeaderContainerStyle ?? View?.ColumnHeaderContainerStyle) is { } style)
            {
                header.Style = style;
            }
        }

        header.Column = column;
        header.ContextFlyout = View?.ColumnHeaderContextMenu;
        header.ManipulationMode = View is { AllowsColumnReorder: true } ? ManipulationModes.TranslateX : ManipulationModes.System;
        ToolTipService.SetToolTip(header, View?.ColumnHeaderToolTip);
        header.Click += OnHeaderClick;
        header.ManipulationStarted += OnHeaderManipulationStarted;
        header.ManipulationDelta += OnHeaderManipulationDelta;
        header.ManipulationCompleted += OnHeaderManipulationCompleted;
        return header;
    }

    /// <inheritdoc/>
    private protected override void AddExtraChildren()
    {
        if (View?.ColumnHeaderContainerStyle is { } style)
        {
            _paddingHeader.Style = style;
        }
        else
        {
            _paddingHeader.ClearValue(StyleProperty);
        }

        Children.Add(_paddingHeader);
        Children.Add(_indicator);
    }

    /// <inheritdoc/>
    private protected override void ApplyHeaderSettings() => RebuildCells();

    /// <inheritdoc/>
    private protected override void ReleaseCell(UIElement cell)
    {
        if (cell is not GridViewColumnHeader { Column: { } column } header)
        {
            return;
        }

        header.Click -= OnHeaderClick;
        header.ManipulationStarted -= OnHeaderManipulationStarted;
        header.ManipulationDelta -= OnHeaderManipulationDelta;
        header.ManipulationCompleted -= OnHeaderManipulationCompleted;
        header.Column = null;
        if (ReferenceEquals(column.Header, header))
        {
            return;
        }

        // An element in the header content can have only one parent, and the next header needs it.
        header.Content = null;
    }

    /// <summary>Copies the current column widths.</summary>
    /// <returns>The widths in display order.</returns>
    private double[] GetWidths()
    {
        if (Columns is not { Count: > 0 } columns)
        {
            return [];
        }

        var widths = new double[columns.Count];
        for (var i = 0; i < widths.Length; i++)
        {
            widths[i] = columns[i].ActualWidth;
        }

        return widths;
    }

    /// <summary>Reports a click on a header.</summary>
    /// <param name="sender">The header.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnHeaderClick(object sender, RoutedEventArgs e) => HeaderClick?.Invoke(sender, e);

    /// <summary>Lifts a header from its place, unless the user drags its resize handle.</summary>
    /// <param name="sender">The header.</param>
    /// <param name="e">The manipulation data.</param>
    private void OnHeaderManipulationStarted(object sender, ManipulationStartedRoutedEventArgs e)
    {
        var header = (GridViewColumnHeader)sender;
        if (header.IsResizing || header.Column is null)
        {
            e.Complete();
            return;
        }

        header.Role = GridViewColumnHeaderRole.Floating;
        header.RenderTransform = new TranslateTransform();
        Canvas.SetZIndex(header, 1);
        _gapIndex = Columns?.IndexOf(header.Column) ?? 0;
    }

    /// <summary>Moves the lifted header and shows where its column would be dropped.</summary>
    /// <param name="sender">The header.</param>
    /// <param name="e">The manipulation data.</param>
    private void OnHeaderManipulationDelta(object sender, ManipulationDeltaRoutedEventArgs e)
    {
        if (sender is not GridViewColumnHeader { Role: GridViewColumnHeaderRole.Floating, RenderTransform: TranslateTransform transform } header)
        {
            return;
        }

        transform.X = e.Cumulative.Translation.X;
        var pointer = header.TransformToVisual(this).TransformPoint(e.Position);
        _gapIndex = GridViewLayout.GetGapIndex(GetWidths(), pointer.X + HorizontalOffset);
        _indicator.Visibility = Visibility.Visible;
        InvalidateArrange();
        e.Handled = true;
    }

    /// <summary>Puts the header down and moves its column.</summary>
    /// <param name="sender">The header.</param>
    /// <param name="e">The manipulation data.</param>
    private void OnHeaderManipulationCompleted(object sender, ManipulationCompletedRoutedEventArgs e)
    {
        if (sender is not GridViewColumnHeader { Role: GridViewColumnHeaderRole.Floating, Column: { } column } header)
        {
            return;
        }

        header.Role = GridViewColumnHeaderRole.Normal;
        header.RenderTransform = null;
        Canvas.SetZIndex(header, 0);
        _indicator.Visibility = Visibility.Collapsed;
        e.Handled = true;

        if (Columns is not { } columns)
        {
            return;
        }

        var source = columns.IndexOf(column);
        var target = GridViewLayout.GetTargetIndex(source, _gapIndex);
        if (source < 0 || source == target)
        {
            return;
        }

        columns.Move(source, target);
    }
}

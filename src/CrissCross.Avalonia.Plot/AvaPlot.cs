// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using Avalonia.Threading;
using CrissCross.Plot;
using SkiaSharp;
using Controls = Avalonia.Controls;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotModel = CrissCross.Plot.Plot;
using PlotMultiplot = CrissCross.Plot.Multiplot;
using PlotPixelRect = CrissCross.Plot.PixelRect;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Provides an interactive Avalonia plot control.</summary>
[System.Diagnostics.DebuggerDisplay("AvaPlot: {Plot}")]
public class AvaPlot : Controls.Control, IPlotControl
{
    /// <summary>The lazily initialized input processor.</summary>
    private Interactivity.UserInputProcessor? _userInputProcessor;

    /// <summary>Whether the menu was set to <see langword="null"/>, so that no default menu is made.</summary>
    private bool _isMenuOff;

    /// <summary>Initializes a new instance of the <see cref="AvaPlot"/> class.</summary>
    public AvaPlot()
    {
        Plot = new() { PlotControl = this };
        Multiplot = new PlotMultiplot(Plot);
        ClipToBounds = true;
        DisplayScale = DetectDisplayScale();
        Focusable = true;
        Refresh();
    }

    /// <inheritdoc/>
    public PlotModel Plot { get; internal set; }

    /// <inheritdoc/>
    public IMultiplot Multiplot { get; set; }

    /// <inheritdoc/>
    public IPlotMenu? Menu
    {
        get => _isMenuOff ? null : field ??= new AvaPlotMenu(this);
        set
        {
            field = value;
            _isMenuOff = value is null;
        }
    }

    /// <inheritdoc/>
    public Interactivity.UserInputProcessor UserInputProcessor => _userInputProcessor ??= new(this);

    /// <inheritdoc/>
    public GRContext? GRContext => null;

    /// <summary>Gets or sets whether mouse-wheel events are handled instead of bubbling to parent controls.</summary>
    public bool HandleMouseWheelEvent { get; set; } = true;

    /// <inheritdoc/>
    public float DisplayScale { get; set; } = 1;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset() => Reset(new() { PlotControl = this });

    /// <inheritdoc/>
    public void Reset(PlotModel plot)
    {
        ArgumentExceptionHelper.ThrowIfNull(plot);
        if (ReferenceEquals(Plot, plot))
        {
            return;
        }

        var oldPlot = Plot;
        Plot = plot;
        Plot.PlotControl = this;
        Multiplot.Reset(plot);

        // The render thread can still reach the old plot until the multiplot has let go of it.
        oldPlot.Dispose();
    }

    /// <inheritdoc/>
    public void Refresh() => _ = Dispatcher.UIThread.InvokeAsync(InvalidateVisual, DispatcherPriority.Background);

    /// <inheritdoc/>
    public void ShowContextMenu(Pixel position)
    {
        if (_isMenuOff)
        {
            return;
        }

        Menu!.ShowContextMenu(position);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float DetectDisplayScale() => 1.0F;

    /// <inheritdoc/>
    public void SetCursor(PlotCursor cursor) => Cursor = cursor.GetCursor();

    /// <inheritdoc/>
    public override void Render(DrawingContext context)
    {
        Rect controlBounds = new(Bounds.Size);
        CustomDrawOp customDrawOp = new(controlBounds, Multiplot);
        context.Custom(customDrawOp);
    }

    /// <inheritdoc/>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        var pixel = e.ToPixel(this);
        var kind = e.GetCurrentPoint(this).Properties.PointerUpdateKind;
        UserInputProcessor.ProcessMouseDown(pixel, kind, e.KeyModifiers);
        e.Pointer.Capture(this);
    }

    /// <inheritdoc/>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        var pixel = e.ToPixel(this);
        var kind = e.GetCurrentPoint(this).Properties.PointerUpdateKind;
        UserInputProcessor.ProcessMouseUp(pixel, kind, e.KeyModifiers);
        e.Pointer.Capture(null);
    }

    /// <inheritdoc/>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        var pixel = e.ToPixel(this);
        UserInputProcessor.ProcessMouseMove(pixel, e.KeyModifiers);
    }

    /// <inheritdoc/>
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        var pixel = e.ToPixel(this);
        var delta = (float)e.Delta.Y;
        if (delta != 0)
        {
            UserInputProcessor.ProcessMouseWheel(pixel, delta, e.KeyModifiers);
        }

        e.Handled = HandleMouseWheelEvent;
    }

    /// <inheritdoc/>
    protected override void OnKeyDown(KeyEventArgs e) => UserInputProcessor.ProcessKeyDown(e);

    /// <inheritdoc/>
    protected override void OnKeyUp(KeyEventArgs e) => UserInputProcessor.ProcessKeyUp(e);

    /// <inheritdoc/>
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        UserInputProcessor.ProcessLostFocus();
    }

    /// <summary>Draws the plot using Avalonia's Skia drawing context.</summary>
    private sealed class CustomDrawOp : ICustomDrawOperation
    {
        /// <summary>The multiplot rendered by this operation.</summary>
        private readonly IMultiplot _multiplot;

        /// <summary>Initializes a new instance of the <see cref="CustomDrawOp"/> class.</summary>
        /// <param name="bounds">The bounds of the control.</param>
        /// <param name="multiplot">The plot renderer.</param>
        public CustomDrawOp(in Rect bounds, IMultiplot multiplot)
        {
            ArgumentExceptionHelper.ThrowIfNull(multiplot);
            Bounds = bounds;
            _multiplot = multiplot;
        }

        /// <inheritdoc/>
        public Rect Bounds { get; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool HitTest(Point p) => true;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(ICustomDrawOperation? other) => ReferenceEquals(this, other);

        /// <inheritdoc/>
        public void Dispose()
        {
        }

        /// <inheritdoc/>
        public void Render(ImmediateDrawingContext context)
        {
            var leaseFeature = context.TryGetFeature<ISkiaSharpApiLeaseFeature>();
            if (leaseFeature is null)
            {
                return;
            }

            using var lease = leaseFeature.Lease();
            PlotPixelRect plotRect = new(0, (float)Bounds.Width, (float)Bounds.Height, 0);
            using SKAutoCanvasRestore canvasRestore = new(lease.SkCanvas, false);
            _ = lease.SkCanvas.SaveLayer();
            _multiplot.Render(lease.SkCanvas, plotRect);
        }

        /// <inheritdoc/>
        public override int GetHashCode() => RuntimeHelpers.GetHashCode(this);
    }
}

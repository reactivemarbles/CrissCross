// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;
using PlotMultiplot = CrissCross.Plot.Multiplot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Provides an interactive native MAUI plot control.</summary>
[System.Diagnostics.DebuggerDisplay("MauiPlot: {Plot}")]
public class MauiPlot : SKCanvasView, IPlotControl, IDisposable
{
    /// <summary>The number of taps required to autoscale the plot.</summary>
    private const int DoubleTapCount = 2;

    /// <summary>The lazily initialized input processor.</summary>
    private Interactivity.UserInputProcessor? _userInputProcessor;

    /// <summary>Whether the menu was set to <see langword="null"/>, so that no default menu is made.</summary>
    private bool _isMenuOff;

    /// <summary>Indicates whether mobile gesture recognizers have been added.</summary>
    private int _gestureRecognizersAdded;

    /// <summary>Indicates whether the control has been disposed.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the <see cref="MauiPlot"/> class.</summary>
    public MauiPlot()
    {
        Plot = new() { PlotControl = this };
        Multiplot = new PlotMultiplot(Plot);
        DisplayScale = DetectDisplayScale();
        IgnorePixelScaling = true;

        if (DeviceInfo.Idiom != DeviceIdiom.Desktop)
        {
            return;
        }

        EnableTouchEvents = true;
        Touch += OnTouch;
    }

    /// <inheritdoc/>
    public PlotModel Plot { get; internal set; }

    /// <inheritdoc/>
    public IMultiplot Multiplot { get; set; }

    /// <inheritdoc/>
    public SkiaSharp.GRContext? GRContext => null;

    /// <inheritdoc/>
    public IPlotMenu? Menu
    {
        get => _isMenuOff ? null : field ??= new MauiPlotMenu(this);
        set
        {
            field = value;
            _isMenuOff = value is null;
        }
    }

    /// <inheritdoc/>
    public Interactivity.UserInputProcessor UserInputProcessor => _userInputProcessor ??= new(this);

    /// <inheritdoc/>
    public float DisplayScale { get; set; } = 1;

    /// <summary>Gets or sets the most recent pointer position in plot pixels.</summary>
    internal Pixel LastPixel { get; set; }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset() => Reset(new());

    /// <inheritdoc/>
    public void Reset(PlotModel plot)
    {
        ArgumentExceptionHelper.ThrowIfNull(plot);
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        if (ReferenceEquals(Plot, plot))
        {
            return;
        }

        var previous = Plot;
        Plot = plot;
        Plot.PlotControl = this;
        Multiplot.Reset(plot);
        previous.Dispose();
    }

    /// <inheritdoc/>
    public void Refresh()
    {
        if (Dispatcher.IsDispatchRequired)
        {
            _ = Dispatcher.Dispatch(InvalidateSurface);
            return;
        }

        InvalidateSurface();
    }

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
    public float DetectDisplayScale()
    {
        if (Parent is VisualElement parent)
        {
            Plot.ScaleFactor = parent.Scale;
            DisplayScale = (float)parent.Scale;
        }

        return DisplayScale;
    }

    /// <inheritdoc/>
    public void SetCursor(Cursor cursor) => _ = cursor;

    /// <summary>Disposes the plot owned by this control.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Adds the pan, pinch and double tap gestures of touch devices. Later calls do nothing.</summary>
    internal void AddGestureRecognizers()
    {
        if (Interlocked.Exchange(ref _gestureRecognizersAdded, 1) != 0)
        {
            return;
        }

        PanGestureRecognizer panGestureRecognizer = new();
        PinchGestureRecognizer pinchGestureRecognizer = new();
        TapGestureRecognizer tapGestureRecognizer = new() { NumberOfTapsRequired = DoubleTapCount, Command = new Command(ScaleToData) };
        panGestureRecognizer.PanUpdated += OnPanUpdated;
        pinchGestureRecognizer.PinchUpdated += OnPinchUpdated;

        GestureRecognizers.Add(pinchGestureRecognizer);
        GestureRecognizers.Add(panGestureRecognizer);
        GestureRecognizers.Add(tapGestureRecognizer);
    }

    /// <summary>Releases the resources owned by this control.</summary>
    /// <param name="disposing"><see langword="true"/> to release managed and unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        if (disposing)
        {
            Plot.Dispose();
        }
    }

    /// <inheritdoc/>
    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        DisplayScale = DetectDisplayScale();

        if (DeviceInfo.Idiom == DeviceIdiom.Desktop)
        {
            return;
        }

        AddGestureRecognizers();
    }

    /// <inheritdoc/>
    protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
    {
        base.OnPaintSurface(e);
        e.Surface.Canvas.Clear();
        Multiplot.Render(e.Surface);
    }

    /// <summary>Processes native touch events on desktop MAUI platforms.</summary>
    /// <param name="sender">The control that raised the event.</param>
    /// <param name="e">The touch event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnTouch(object? sender, SKTouchEventArgs e) => UserInputProcessor.ProcessTouch(e);

    /// <summary>Processes a pan-gesture update.</summary>
    /// <param name="sender">The gesture recognizer that raised the event.</param>
    /// <param name="e">The pan event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPanUpdated(object? sender, PanUpdatedEventArgs e) => UserInputProcessor.ProcessPanUpdated(this, e);

    /// <summary>Processes a pinch-gesture update.</summary>
    /// <param name="sender">The gesture recognizer that raised the event.</param>
    /// <param name="e">The pinch event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPinchUpdated(object? sender, PinchGestureUpdatedEventArgs e) => UserInputProcessor.ProcessPinchUpdated(this, e, (float)Width, (float)Height);

    /// <summary>Fits the axes to the data after a double tap.</summary>
    private void ScaleToData()
    {
        Plot.Axes.AutoScale();
        Refresh();
    }
}

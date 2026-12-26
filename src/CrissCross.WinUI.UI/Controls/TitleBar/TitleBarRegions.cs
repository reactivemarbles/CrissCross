// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Windows.Graphics;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Tells Windows which parts of a title bar are buttons, and which receive ordinary input.</summary>
internal sealed class TitleBarRegions
{
    /// <summary>The title bar.</summary>
    private readonly FrameworkElement _owner;

    /// <summary>Runs when the maximize area is clicked. Its argument tells whether the window was maximized before.</summary>
    private readonly Action<bool>? _maximizeClicked;

    /// <summary>The areas that receive ordinary input.</summary>
    private readonly List<RectInt32> _interactive = [];

    /// <summary>The areas that receive ordinary input as Windows knows them.</summary>
    private RectInt32[] _appliedInteractive = [];

    /// <summary>The other areas as Windows knows them.</summary>
    private (RectInt32 Maximize, RectInt32 Icon, RectInt32 Caption) _applied;

    /// <summary>The area of the maximize button.</summary>
    private RectInt32 _maximize;

    /// <summary>The area of the icon.</summary>
    private RectInt32 _icon;

    /// <summary>The maximize button.</summary>
    private TitleBarButton? _maximizeButton;

    /// <summary>The frame of the window.</summary>
    private AppWindow? _window;

    /// <summary>Receives the areas and reports the pointer in them.</summary>
    private InputNonClientPointerSource? _source;

    /// <summary>Whether the window was maximized when the maximize button went down, or null when it is not down.</summary>
    private bool? _wasMaximized;

    /// <summary>Initializes a new instance of the <see cref="TitleBarRegions"/> class.</summary>
    /// <param name="owner">The title bar.</param>
    /// <param name="maximizeClicked">Runs when the maximize area is clicked, or null when the title bar has none.</param>
    internal TitleBarRegions(FrameworkElement owner, Action<bool>? maximizeClicked)
    {
        _owner = owner;
        _maximizeClicked = maximizeClicked;
    }

    /// <summary>Starts setting the areas of a window.</summary>
    /// <param name="window">The frame of the window.</param>
    internal void Attach(AppWindow window)
    {
        Detach();
        _window = window;
        _source = InputNonClientPointerSource.GetForWindowId(window.Id);
        _source.PointerEntered += OnPointerEntered;
        _source.PointerExited += OnPointerExited;
        _source.PointerPressed += OnPointerPressed;
        _source.PointerReleased += OnPointerReleased;
        window.Destroying += OnWindowDestroying;
    }

    /// <summary>Stops listening. The areas are set again by the next <see cref="Attach"/>.</summary>
    internal void Detach()
    {
        if (_source is null)
        {
            return;
        }

        _source.PointerEntered -= OnPointerEntered;
        _source.PointerExited -= OnPointerExited;
        _source.PointerPressed -= OnPointerPressed;
        _source.PointerReleased -= OnPointerReleased;
        _source = null;
        _window?.Destroying -= OnWindowDestroying;
        _window = null;
        _appliedInteractive = [];
        _applied = default;
        _wasMaximized = null;
    }

    /// <summary>Starts a new set of areas.</summary>
    internal void Begin()
    {
        _interactive.Clear();
        _maximize = default;
        _icon = default;
    }

    /// <summary>Lets an element receive ordinary input.</summary>
    /// <param name="element">The element. A missing or hidden element is ignored.</param>
    internal void AddInteractive(FrameworkElement? element)
    {
        var area = GetArea(element);
        if (area == default)
        {
            return;
        }

        _interactive.Add(area);
    }

    /// <summary>Makes Windows treat a button as the maximize button, which offers snap layouts.</summary>
    /// <param name="button">The button, if the template has it.</param>
    internal void SetMaximize(TitleBarButton? button)
    {
        _maximizeButton = button;
        _maximize = GetArea(button);
    }

    /// <summary>Makes Windows treat an element as the window icon, which opens the system menu.</summary>
    /// <param name="element">The element, or null for no icon.</param>
    internal void SetIcon(FrameworkElement? element) => _icon = GetArea(element);

    /// <summary>Sends the areas to Windows if they changed.</summary>
    /// <param name="setsCaption">Whether to make the whole title bar move the window too.</param>
    internal void Commit(bool setsCaption)
    {
        if (_source is null)
        {
            return;
        }

        if (!_interactive.SequenceEqual(_appliedInteractive))
        {
            _appliedInteractive = [.. _interactive];
            _source.SetRegionRects(NonClientRegionKind.Passthrough, _appliedInteractive);
        }

        var areas = (_maximize, _icon, setsCaption ? GetArea(_owner) : default);
        if (areas == _applied)
        {
            return;
        }

        _applied = areas;
        SetRegion(_source, NonClientRegionKind.Maximize, areas._maximize);
        SetRegion(_source, NonClientRegionKind.Icon, areas._icon);
        if (!setsCaption)
        {
            return;
        }

        SetRegion(_source, NonClientRegionKind.Caption, areas.Item3);
    }

    /// <summary>Sets or clears one area.</summary>
    /// <param name="source">Receives the area.</param>
    /// <param name="kind">The meaning of the area.</param>
    /// <param name="area">The area, or an empty one to clear it.</param>
    private static void SetRegion(InputNonClientPointerSource source, NonClientRegionKind kind, RectInt32 area)
    {
        if (area == default)
        {
            source.ClearRegionRects(kind);
            return;
        }

        source.SetRegionRects(kind, [area]);
    }

    /// <summary>Gets the area of an element in the window.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The area in physical pixels, or an empty area for an element that is not visible.</returns>
    private static RectInt32 GetArea(FrameworkElement? element)
    {
        if (element is not { IsLoaded: true, ActualWidth: > 0, ActualHeight: > 0, XamlRoot: { } root }
            || element.Visibility != Visibility.Visible)
        {
            return default;
        }

        var bounds = element.TransformToVisual(null).TransformBounds(new(0, 0, element.ActualWidth, element.ActualHeight));
        return WindowPlacement.ToPixels(bounds, root.RasterizationScale);
    }

    /// <summary>Stops using the window before it is gone. The title bar can still get a layout pass after that.</summary>
    /// <param name="sender">The frame of the window.</param>
    /// <param name="args">The event has no data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void OnWindowDestroying(AppWindow sender, object args) => Detach();

    /// <summary>Shows the hover colors when the pointer is over the maximize area.</summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="args">The area under the pointer.</param>
    private void OnPointerEntered(InputNonClientPointerSource sender, NonClientPointerEventArgs args)
    {
        if (args.RegionKind != NonClientRegionKind.Maximize)
        {
            return;
        }

        _maximizeButton?.Hover();
    }

    /// <summary>Shows the normal colors when the pointer leaves the maximize area.</summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="args">The area that the pointer left.</param>
    private void OnPointerExited(InputNonClientPointerSource sender, NonClientPointerEventArgs args)
    {
        if (args.RegionKind != NonClientRegionKind.Maximize)
        {
            return;
        }

        _wasMaximized = null;
        _maximizeButton?.RemoveHover();
    }

    /// <summary>Remembers the state of the window when the maximize area is pressed.</summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="args">The pressed area.</param>
    private void OnPointerPressed(InputNonClientPointerSource sender, NonClientPointerEventArgs args) =>
        _wasMaximized = args.RegionKind == NonClientRegionKind.Maximize ? WindowLocator.IsMaximized(_window) : null;

    /// <summary>Reports a click when the maximize area is released.</summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="args">The released area.</param>
    private void OnPointerReleased(InputNonClientPointerSource sender, NonClientPointerEventArgs args)
    {
        if (args.RegionKind != NonClientRegionKind.Maximize || _wasMaximized is not { } wasMaximized)
        {
            return;
        }

        _wasMaximized = null;
        _ = _owner.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, () => _maximizeClicked?.Invoke(wasMaximized));
    }
}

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

/// <summary>Leaves wheel input unhandled when another scroll viewer should receive it.</summary>
/// <remarks>The native scroll viewer cannot be derived from, so this control hosts one in its template.</remarks>
[TemplatePart(Name = PartScrollViewer, Type = typeof(ScrollViewer))]
[TemplatePart(Name = PartContent, Type = typeof(UIElement))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class PassiveScrollViewer : ContentControl
{
    /// <summary>Identifies the <see cref="IsScrollSpillEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty IsScrollSpillEnabledProperty = DependencyProperty.Register(
        nameof(IsScrollSpillEnabled),
        typeof(bool),
        typeof(PassiveScrollViewer),
        new(true, OnScrollSettingChanged));

    /// <summary>Identifies the <see cref="VerticalScrollBarVisibility"/> dependency property.</summary>
    public static readonly DependencyProperty VerticalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(VerticalScrollBarVisibility),
        typeof(ScrollBarVisibility),
        typeof(PassiveScrollViewer),
        new(ScrollBarVisibility.Visible, OnScrollSettingChanged));

    /// <summary>Identifies the <see cref="HorizontalScrollBarVisibility"/> dependency property.</summary>
    public static readonly DependencyProperty HorizontalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(HorizontalScrollBarVisibility),
        typeof(ScrollBarVisibility),
        typeof(PassiveScrollViewer),
        new(ScrollBarVisibility.Disabled, OnScrollSettingChanged));

    /// <summary>Identifies the <see cref="VerticalScrollMode"/> dependency property.</summary>
    public static readonly DependencyProperty VerticalScrollModeProperty = DependencyProperty.Register(
        nameof(VerticalScrollMode),
        typeof(ScrollMode),
        typeof(PassiveScrollViewer),
        new(ScrollMode.Auto, OnScrollSettingChanged));

    /// <summary>Identifies the <see cref="HorizontalScrollMode"/> dependency property.</summary>
    public static readonly DependencyProperty HorizontalScrollModeProperty = DependencyProperty.Register(
        nameof(HorizontalScrollMode),
        typeof(ScrollMode),
        typeof(PassiveScrollViewer),
        new(ScrollMode.Auto, OnScrollSettingChanged));

    /// <summary>Identifies the <see cref="ComputedVerticalScrollBarVisibility"/> dependency property.</summary>
    public static readonly DependencyProperty ComputedVerticalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(ComputedVerticalScrollBarVisibility),
        typeof(Visibility),
        typeof(PassiveScrollViewer),
        new(Visibility.Collapsed));

    /// <summary>Identifies the <see cref="ComputedHorizontalScrollBarVisibility"/> dependency property.</summary>
    public static readonly DependencyProperty ComputedHorizontalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(ComputedHorizontalScrollBarVisibility),
        typeof(Visibility),
        typeof(PassiveScrollViewer),
        new(Visibility.Collapsed));

    /// <summary>The name of the native scroll viewer in the template.</summary>
    private const string PartScrollViewer = "PART_ScrollViewer";

    /// <summary>The name of the element that holds the content inside the native scroll viewer.</summary>
    private const string PartContent = "PART_Content";

    /// <summary>The distance of one line step, in pixels.</summary>
    private const double LineStep = 16D;

    /// <summary>The native properties that move together with the scroll metrics.</summary>
    private static readonly DependencyProperty[] _observedProperties =
    [
        ScrollViewer.HorizontalOffsetProperty,
        ScrollViewer.VerticalOffsetProperty,
        ScrollViewer.ViewportWidthProperty,
        ScrollViewer.ViewportHeightProperty,
        ScrollViewer.ExtentWidthProperty,
        ScrollViewer.ExtentHeightProperty,
        ScrollViewer.ComputedHorizontalScrollBarVisibilityProperty,
        ScrollViewer.ComputedVerticalScrollBarVisibilityProperty,
    ];

    /// <summary>The callback tokens that match <see cref="_observedProperties"/>.</summary>
    private readonly long[] _observedTokens = new long[_observedProperties.Length];

    /// <summary>The wheel handler of the content, kept so that the same instance can be removed.</summary>
    private readonly PointerEventHandler _contentWheelHandler;

    /// <summary>The wheel handler, kept so that the same instance can be removed.</summary>
    private readonly PointerEventHandler _wheelHandler;

    /// <summary>The native scroll viewer of the current template.</summary>
    private ScrollViewer? _scrollViewer;

    /// <summary>The element that holds the content in the current template.</summary>
    private UIElement? _contentPart;

    /// <summary>Whether something inside the content already used the wheel input that is on its way up.</summary>
    private bool _isWheelUsedByContent;

    /// <summary>The position and sizes reported by the last scroll event.</summary>
    private ScrollMetrics _metrics;

    /// <summary>Initializes a new instance of the <see cref="PassiveScrollViewer"/> class.</summary>
    public PassiveScrollViewer()
    {
        DefaultStyleKey = typeof(PassiveScrollViewer);
        _wheelHandler = OnScrollViewerPointerWheelChanged;
        _contentWheelHandler = OnContentPointerWheelChanged;
    }

    /// <summary>Occurs when the scroll position, the viewport or the content size changes.</summary>
    public event EventHandler<ScrollChangedEventArgs>? ScrollChanged;

    /// <summary>Gets or sets a value indicating whether blocked inner scrolling should be propagated forward.</summary>
    public bool IsScrollSpillEnabled
    {
        get => (bool)GetValue(IsScrollSpillEnabledProperty);
        set => SetValue(IsScrollSpillEnabledProperty, value);
    }

    /// <summary>Gets or sets when the vertical scroll bar is shown. <c>Disabled</c> also stops vertical scrolling.</summary>
    public ScrollBarVisibility VerticalScrollBarVisibility
    {
        get => (ScrollBarVisibility)GetValue(VerticalScrollBarVisibilityProperty);
        set => SetValue(VerticalScrollBarVisibilityProperty, value);
    }

    /// <summary>Gets or sets when the horizontal scroll bar is shown. <c>Disabled</c> also stops horizontal scrolling.</summary>
    public ScrollBarVisibility HorizontalScrollBarVisibility
    {
        get => (ScrollBarVisibility)GetValue(HorizontalScrollBarVisibilityProperty);
        set => SetValue(HorizontalScrollBarVisibilityProperty, value);
    }

    /// <summary>Gets or sets whether touch and wheel input scroll the content vertically.</summary>
    public ScrollMode VerticalScrollMode
    {
        get => (ScrollMode)GetValue(VerticalScrollModeProperty);
        set => SetValue(VerticalScrollModeProperty, value);
    }

    /// <summary>Gets or sets whether touch and wheel input scroll the content horizontally.</summary>
    public ScrollMode HorizontalScrollMode
    {
        get => (ScrollMode)GetValue(HorizontalScrollModeProperty);
        set => SetValue(HorizontalScrollModeProperty, value);
    }

    /// <summary>Gets whether the vertical scroll bar is currently shown.</summary>
    public Visibility ComputedVerticalScrollBarVisibility
    {
        get => (Visibility)GetValue(ComputedVerticalScrollBarVisibilityProperty);
        private set => SetValue(ComputedVerticalScrollBarVisibilityProperty, value);
    }

    /// <summary>Gets whether the horizontal scroll bar is currently shown.</summary>
    public Visibility ComputedHorizontalScrollBarVisibility
    {
        get => (Visibility)GetValue(ComputedHorizontalScrollBarVisibilityProperty);
        private set => SetValue(ComputedHorizontalScrollBarVisibilityProperty, value);
    }

    /// <summary>Gets the distance scrolled from the top edge.</summary>
    public double VerticalOffset => _scrollViewer?.VerticalOffset ?? 0D;

    /// <summary>Gets the distance scrolled from the left edge.</summary>
    public double HorizontalOffset => _scrollViewer?.HorizontalOffset ?? 0D;

    /// <summary>Gets the largest vertical offset.</summary>
    public double ScrollableHeight => _scrollViewer?.ScrollableHeight ?? 0D;

    /// <summary>Gets the largest horizontal offset.</summary>
    public double ScrollableWidth => _scrollViewer?.ScrollableWidth ?? 0D;

    /// <summary>Gets the height of the visible area.</summary>
    public double ViewportHeight => _scrollViewer?.ViewportHeight ?? 0D;

    /// <summary>Gets the width of the visible area.</summary>
    public double ViewportWidth => _scrollViewer?.ViewportWidth ?? 0D;

    /// <summary>Gets the height of the whole content.</summary>
    public double ExtentHeight => _scrollViewer?.ExtentHeight ?? 0D;

    /// <summary>Gets the width of the whole content.</summary>
    public double ExtentWidth => _scrollViewer?.ExtentWidth ?? 0D;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Scrolls to a vertical offset without an animation.</summary>
    /// <param name="offset">The distance from the top edge.</param>
    public void ScrollToVerticalOffset(double offset) => _ = ChangeView(null, offset, true);

    /// <summary>Scrolls to a horizontal offset without an animation.</summary>
    /// <param name="offset">The distance from the left edge.</param>
    public void ScrollToHorizontalOffset(double offset) => _ = ChangeView(offset, null, true);

    /// <summary>Scrolls to the top edge.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ScrollToTop() => ScrollToVerticalOffset(0D);

    /// <summary>Scrolls to the bottom edge.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ScrollToBottom() => ScrollToVerticalOffset(ScrollableHeight);

    /// <summary>Scrolls to the left edge.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ScrollToLeftEnd() => ScrollToHorizontalOffset(0D);

    /// <summary>Scrolls to the right edge.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ScrollToRightEnd() => ScrollToHorizontalOffset(ScrollableWidth);

    /// <summary>Scrolls to the start of the content on both axes.</summary>
    public void ScrollToHome() => _ = ChangeView(0D, 0D, true);

    /// <summary>Scrolls to the end of the content on both axes.</summary>
    public void ScrollToEnd() => _ = ChangeView(ScrollableWidth, ScrollableHeight, true);

    /// <summary>Scrolls up by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineUp() => ScrollToVerticalOffset(VerticalOffset - LineStep);

    /// <summary>Scrolls down by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineDown() => ScrollToVerticalOffset(VerticalOffset + LineStep);

    /// <summary>Scrolls left by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineLeft() => ScrollToHorizontalOffset(HorizontalOffset - LineStep);

    /// <summary>Scrolls right by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineRight() => ScrollToHorizontalOffset(HorizontalOffset + LineStep);

    /// <summary>Scrolls up by the height of the visible area.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageUp() => ScrollToVerticalOffset(VerticalOffset - ViewportHeight);

    /// <summary>Scrolls down by the height of the visible area.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageDown() => ScrollToVerticalOffset(VerticalOffset + ViewportHeight);

    /// <summary>Scrolls left by the width of the visible area.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageLeft() => ScrollToHorizontalOffset(HorizontalOffset - ViewportWidth);

    /// <summary>Scrolls right by the width of the visible area.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageRight() => ScrollToHorizontalOffset(HorizontalOffset + ViewportWidth);

    /// <summary>Moves the content to the given offsets.</summary>
    /// <param name="horizontalOffset">The new horizontal offset, or <c>null</c> to keep the current one.</param>
    /// <param name="verticalOffset">The new vertical offset, or <c>null</c> to keep the current one.</param>
    /// <param name="disableAnimation"><c>true</c> to jump to the new position.</param>
    /// <returns><c>true</c> if the view changes; otherwise, <c>false</c>.</returns>
    public bool ChangeView(double? horizontalOffset, double? verticalOffset, bool disableAnimation) =>
        _scrollViewer?.ChangeView(ClampOffset(horizontalOffset), ClampOffset(verticalOffset), null, disableAnimation) ?? false;

    /// <summary>Decides whether a wheel step belongs to a parent instead of this viewer.</summary>
    /// <param name="isScrollingDisabled">Whether vertical scrolling is turned off.</param>
    /// <param name="scrollableHeight">The largest vertical offset.</param>
    /// <param name="verticalOffset">The current vertical offset.</param>
    /// <param name="wheelDelta">The wheel movement. Positive values move up.</param>
    /// <param name="isSpillEnabled">Whether input at an edge continues to the parent.</param>
    /// <returns><c>true</c> if the parent should receive the input; otherwise, <c>false</c>.</returns>
    internal static bool ShouldPassWheelToParent(
        bool isScrollingDisabled,
        double scrollableHeight,
        double verticalOffset,
        int wheelDelta,
        bool isSpillEnabled)
    {
        if (isScrollingDisabled || scrollableHeight <= 0D)
        {
            return true;
        }

        return isSpillEnabled
            && ((wheelDelta > 0 && verticalOffset <= 0D) || (wheelDelta < 0 && verticalOffset >= scrollableHeight));
    }

    /// <summary>Connects the native scroll viewer of the new template.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        DetachScrollViewer();
        _scrollViewer = GetTemplateChild(PartScrollViewer) as ScrollViewer;
        _contentPart = GetTemplateChild(PartContent) as UIElement;
        _contentPart?.AddHandler(PointerWheelChangedEvent, _contentWheelHandler, true);
        if (_scrollViewer is null)
        {
            return;
        }

        for (var i = 0; i < _observedProperties.Length; i++)
        {
            _observedTokens[i] = _scrollViewer.RegisterPropertyChangedCallback(_observedProperties[i], OnScrollViewerPropertyChanged);
        }

        _scrollViewer.AddHandler(PointerWheelChangedEvent, _wheelHandler, true);
        ApplyScrollSettings();
    }

    /// <summary>Raises <see cref="ScrollChanged"/>.</summary>
    /// <param name="e">The scroll event data, including both offset changes.</param>
    /// <remarks>Overrides should call the base method to keep the scroll event.</remarks>
    protected virtual void OnScrollChanged(ScrollChangedEventArgs e) => ScrollChanged?.Invoke(this, e);

    /// <summary>Copies the changed setting to the native scroll viewer.</summary>
    /// <param name="d">The viewer whose setting changed.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnScrollSettingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((PassiveScrollViewer)d).ApplyScrollSettings();

    /// <summary>Replaces a negative or undefined offset with the start of the content.</summary>
    /// <param name="offset">The requested offset.</param>
    /// <returns>An offset that the native scroll viewer accepts.</returns>
    private static double? ClampOffset(double? offset)
    {
        if (offset is not { } value)
        {
            return null;
        }

        return value > 0D ? value : 0D;
    }

    /// <summary>Copies all scroll settings to the native scroll viewer.</summary>
    private void ApplyScrollSettings()
    {
        if (_scrollViewer is not { } scrollViewer)
        {
            return;
        }

        scrollViewer.VerticalScrollBarVisibility = VerticalScrollBarVisibility;
        scrollViewer.HorizontalScrollBarVisibility = HorizontalScrollBarVisibility;
        scrollViewer.VerticalScrollMode = VerticalScrollMode;
        scrollViewer.HorizontalScrollMode = HorizontalScrollMode;
        scrollViewer.IsVerticalScrollChainingEnabled = IsScrollSpillEnabled;
        scrollViewer.IsHorizontalScrollChainingEnabled = IsScrollSpillEnabled;
    }

    /// <summary>Disconnects the native scroll viewer of the previous template.</summary>
    private void DetachScrollViewer()
    {
        _contentPart?.RemoveHandler(PointerWheelChangedEvent, _contentWheelHandler);
        _contentPart = null;
        if (_scrollViewer is not { } scrollViewer)
        {
            return;
        }

        for (var i = 0; i < _observedProperties.Length; i++)
        {
            scrollViewer.UnregisterPropertyChangedCallback(_observedProperties[i], _observedTokens[i]);
        }

        scrollViewer.RemoveHandler(PointerWheelChangedEvent, _wheelHandler);
        _scrollViewer = null;
    }

    /// <summary>Reports new metrics when the native scroll viewer moves or changes size.</summary>
    /// <param name="sender">The native scroll viewer.</param>
    /// <param name="property">The property that changed.</param>
    private void OnScrollViewerPropertyChanged(DependencyObject sender, DependencyProperty property)
    {
        var scrollViewer = (ScrollViewer)sender;
        ComputedVerticalScrollBarVisibility = scrollViewer.ComputedVerticalScrollBarVisibility;
        ComputedHorizontalScrollBarVisibility = scrollViewer.ComputedHorizontalScrollBarVisibility;

        var current = new ScrollMetrics(
            scrollViewer.HorizontalOffset,
            scrollViewer.VerticalOffset,
            scrollViewer.ViewportWidth,
            scrollViewer.ViewportHeight,
            scrollViewer.ExtentWidth,
            scrollViewer.ExtentHeight);
        if (current == _metrics)
        {
            return;
        }

        var previous = _metrics;
        _metrics = current;
        OnScrollChanged(new(previous, current));
    }

    /// <summary>Remembers whether the content already used the wheel input before the native scroll viewer sees it.</summary>
    /// <param name="sender">The element that holds the content.</param>
    /// <param name="e">The wheel event data.</param>
    private void OnContentPointerWheelChanged(object sender, PointerRoutedEventArgs e) => _isWheelUsedByContent = e.Handled;

    /// <summary>Marks vertical wheel input as handled only when this viewer uses it.</summary>
    /// <param name="sender">The native scroll viewer, which has already seen the input.</param>
    /// <param name="e">The wheel event data, including the direction of travel.</param>
    private void OnScrollViewerPointerWheelChanged(object sender, PointerRoutedEventArgs e)
    {
        var scrollViewer = (ScrollViewer)sender;
        var isUsedByContent = _isWheelUsedByContent;
        _isWheelUsedByContent = false;
        var properties = e.GetCurrentPoint(scrollViewer).Properties;
        if (isUsedByContent || properties.IsHorizontalMouseWheel)
        {
            return;
        }

        e.Handled = !ShouldPassWheelToParent(
            scrollViewer.VerticalScrollBarVisibility == ScrollBarVisibility.Disabled,
            scrollViewer.ScrollableHeight,
            scrollViewer.VerticalOffset,
            properties.MouseWheelDelta,
            IsScrollSpillEnabled);
    }
}

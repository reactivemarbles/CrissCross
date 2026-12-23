// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays its content in a popup and raises events when the popup opens or closes.</summary>
[TemplatePart(Name = ElementPopup, Type = typeof(Popup))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class Flyout : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Property for <see cref="IsOpen"/>.</summary>
    public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
        nameof(IsOpen),
        typeof(bool),
        typeof(Flyout),
        new(false, static (d, _) => ((Flyout)d).UpdatePopup()));

    /// <summary>Property for <see cref="Placement"/>.</summary>
    public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
        nameof(Placement),
        typeof(PlacementMode),
        typeof(Flyout),
        new(PlacementMode.Top, static (d, _) => ((Flyout)d).UpdatePopup()));

    /// <summary>The template part name for the popup.</summary>
    private const string ElementPopup = "PART_Popup";

    /// <summary>The popup found in the active template, if any.</summary>
    private Popup? _popup;

    /// <summary>Initializes a new instance of the <see cref="Flyout"/> class.</summary>
    public Flyout()
    {
        DefaultStyleKey = typeof(Flyout);
        Loaded += OnLoaded;
    }

    /// <summary>Occurs when the template popup opens.</summary>
    public event EventHandler<RoutedEventArgs>? Opened;

    /// <summary>Occurs after the template popup closes and the flyout resets its open state.</summary>
    public event EventHandler<RoutedEventArgs>? Closed;

    /// <summary>Gets or sets a value indicating whether a <see cref="Flyout" /> is visible.</summary>
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Gets or sets where the popup opens. The default is above the flyout.</summary>
    /// <remarks>The system chooses the side for <see cref="PlacementMode.Mouse"/>, and when a side has no space.</remarks>
    public PlacementMode Placement
    {
        get => (PlacementMode)GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, IsOpen = {IsOpen}";

    /// <summary>Opens the flyout.</summary>
    public void Show() => IsOpen = true;

    /// <summary>Closes the flyout.</summary>
    public void Hide() => IsOpen = false;

    /// <summary>Gets the popup placement for a side of the flyout.</summary>
    /// <param name="placement">The side.</param>
    /// <returns>The placement of the popup, centered on that side.</returns>
    internal static PopupPlacementMode GetPopupPlacement(PlacementMode placement) => placement switch
    {
        PlacementMode.Top => PopupPlacementMode.Top,
        PlacementMode.Bottom => PopupPlacementMode.Bottom,
        PlacementMode.Left => PopupPlacementMode.Left,
        PlacementMode.Right => PopupPlacementMode.Right,
        _ => PopupPlacementMode.Auto,
    };

    /// <summary>Connects the popup of the new template.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _popup?.Opened -= OnPopupOpened;
        _popup?.Closed -= OnPopupClosed;
        _popup = GetTemplateChild(ElementPopup) as Popup;
        _popup?.Opened += OnPopupOpened;
        _popup?.Closed += OnPopupClosed;
        UpdatePopup();
    }

    /// <summary>Raises the <see cref="Opened"/> event.</summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnPopupOpened(RoutedEventArgs e) => Opened?.Invoke(this, e);

    /// <summary>Resets the open state and raises the <see cref="Closed"/> event.</summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnPopupClosed(RoutedEventArgs e)
    {
        Hide();
        Closed?.Invoke(this, e);
    }

    /// <summary>Opens the popup if the flyout was opened before it was shown.</summary>
    /// <param name="sender">The flyout.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnLoaded(object sender, RoutedEventArgs e) => UpdatePopup();

    /// <summary>Applies the placement and the open state. A popup can open only inside a loaded window.</summary>
    private void UpdatePopup()
    {
        if (_popup is not { } popup)
        {
            return;
        }

        popup.PlacementTarget = this;
        popup.DesiredPlacement = GetPopupPlacement(Placement);
        popup.IsOpen = IsOpen && IsLoaded;
    }

    /// <summary>Reports the opened popup.</summary>
    /// <param name="sender">The popup that opened.</param>
    /// <param name="e">The original event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPopupOpened(object? sender, object e) => OnPopupOpened(new());

    /// <summary>Reports the closed popup.</summary>
    /// <param name="sender">The popup that closed.</param>
    /// <param name="e">The original event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPopupClosed(object? sender, object e) => OnPopupClosed(new());
}

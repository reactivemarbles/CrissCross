// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>An application bar, which is a bar of controls with a left group and a right group that you can show and hide.</summary>
[System.Diagnostics.DebuggerDisplay("AppBar: {AppBarEnabled}")]
public class AppBar : TemplatedControl
{
    /// <summary>Identifies the <see cref="AppBarEnabled"/> styled property. The default value is <see langword="true"/>.</summary>
    public static readonly StyledProperty<bool> AppBarEnabledProperty = AvaloniaProperty.Register<AppBar, bool>(
        nameof(AppBarEnabled),
        true);

    /// <summary>Identifies the <see cref="AppBarIsSticky"/> styled property. The default value is <see langword="false"/>.</summary>
    public static readonly StyledProperty<bool> AppBarIsStickyProperty = AvaloniaProperty.Register<AppBar, bool>(
        nameof(AppBarIsSticky));

    /// <summary>Identifies the <see cref="AppBarLeft"/> styled property.</summary>
    public static readonly StyledProperty<ObservableCollection<Control>> AppBarLeftProperty = AvaloniaProperty.Register<
        AppBar,
        ObservableCollection<Control>
    >(nameof(AppBarLeft));

    /// <summary>Identifies the <see cref="AppBarRight"/> styled property.</summary>
    public static readonly StyledProperty<ObservableCollection<Control>> AppBarRightProperty =
        AvaloniaProperty.Register<AppBar, ObservableCollection<Control>>(nameof(AppBarRight));

    /// <summary>Identifies the <see cref="AppBarHeight"/> styled property. The default value is 88 device-independent pixels.</summary>
    public static readonly StyledProperty<double> AppBarHeightProperty = AvaloniaProperty.Register<AppBar, double>(
        nameof(AppBarHeight),
        88.0);

    /// <summary>Identifies the <see cref="IsOpen"/> styled property. The default value is <see langword="false"/>.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty = AvaloniaProperty.Register<AppBar, bool>(
        nameof(IsOpen));

    /// <summary>The window that reports clicks outside the bar, while the bar is in one.</summary>
    private TopLevel? _topLevel;

    /// <summary>Initializes a new instance of the <see cref="AppBar"/> class. The left and right content collections start empty.</summary>
    public AppBar()
    {
        _ = SetValue(AppBarLeftProperty, new());
        _ = SetValue(AppBarRightProperty, new());
    }

    /// <summary>Gets or sets a value indicating whether the application bar can be shown. The default is <see langword="true"/>.</summary>
    public bool AppBarEnabled
    {
        get => GetValue(AppBarEnabledProperty);
        set => SetValue(AppBarEnabledProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether only your code closes the application bar. Otherwise a click outside the bar closes it too. The default is <see langword="false"/>.</summary>
    public bool AppBarIsSticky
    {
        get => GetValue(AppBarIsStickyProperty);
        set => SetValue(AppBarIsStickyProperty, value);
    }

    /// <summary>Gets the controls shown on the left side of the application bar. Add controls to this collection.</summary>
    public ObservableCollection<Control> AppBarLeft
    {
        get => GetValue(AppBarLeftProperty);
    }

    /// <summary>Gets the controls shown on the right side of the application bar. Add controls to this collection.</summary>
    public ObservableCollection<Control> AppBarRight
    {
        get => GetValue(AppBarRightProperty);
    }

    /// <summary>Gets or sets the height of the application bar when open, in device-independent pixels. The default is 88.</summary>
    public double AppBarHeight
    {
        get => GetValue(AppBarHeightProperty);
        set => SetValue(AppBarHeightProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the application bar is open.</summary>
    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Shows the application bar and sets <see cref="AppBarIsSticky"/> to <see langword="false"/>. A disabled bar is hidden instead.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ShowAppBar() => ShowAppBar(false);

    /// <summary>Shows the application bar and chooses whether it is sticky. If <see cref="AppBarEnabled"/> is <see langword="false"/>, the bar is hidden instead.</summary>
    /// <param name="isSticky"><see langword="true"/> to keep the bar open until your code closes it.</param>
    public void ShowAppBar(bool isSticky)
    {
        if (!AppBarEnabled)
        {
            HideAppBar();
            return;
        }

        AppBarIsSticky = isSticky;
        IsOpen = true;
    }

    /// <summary>Hides the application bar by setting <see cref="IsOpen"/> to <see langword="false"/>, even when the bar is sticky.</summary>
    public void HideAppBar() => IsOpen = false;

    /// <inheritdoc/>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _topLevel = TopLevel.GetTopLevel(this);
        _topLevel?.AddHandler(PointerPressedEvent, OnWindowPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    /// <inheritdoc/>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _topLevel?.RemoveHandler(PointerPressedEvent, OnWindowPressed);
        _topLevel = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>Closes a bar that is not sticky when the user clicks outside it. A right click does not close it.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event data.</param>
    private void OnWindowPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!IsOpen || AppBarIsSticky || e.GetCurrentPoint(null).Properties.IsRightButtonPressed || Owns(e.Source as ILogical))
        {
            return;
        }

        SetCurrentValue(IsOpenProperty, false);
    }

    /// <summary>Checks whether an element is the bar or is inside it, including in a popup that the bar opened.</summary>
    /// <param name="element">The element.</param>
    /// <returns><see langword="true"/> when the element belongs to the bar.</returns>
    private bool Owns(ILogical? element) => ReferenceEquals(element, this) || (element is not null && this.IsLogicalAncestorOf(element));
}

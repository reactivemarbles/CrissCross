// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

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

    /// <summary>Records whether the pointer is currently over the application bar.</summary>
    private bool _isPointerOver;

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

    /// <summary>Gets or sets a value indicating whether the application bar stays open until your code closes it. The default is <see langword="false"/>.</summary>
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
    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        _isPointerOver = true;
    }

    /// <inheritdoc/>
    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _isPointerOver = false;
    }

    /// <inheritdoc/>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (_isPointerOver || !IsOpen || AppBarIsSticky)
        {
            return;
        }

        HideAppBar();
    }
}

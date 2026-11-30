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

/// <summary>Provides the AppBar member.</summary>
[System.Diagnostics.DebuggerDisplay("AppBar: {AppBarEnabled}")]
public class AppBar : TemplatedControl
{
    /// <summary>Property for <see cref="AppBarEnabled"/>.</summary>
    public static readonly StyledProperty<bool> AppBarEnabledProperty = AvaloniaProperty.Register<AppBar, bool>(
        nameof(AppBarEnabled),
        true);

    /// <summary>Property for <see cref="AppBarIsSticky"/>.</summary>
    public static readonly StyledProperty<bool> AppBarIsStickyProperty = AvaloniaProperty.Register<AppBar, bool>(
        nameof(AppBarIsSticky));

    /// <summary>Property for <see cref="AppBarLeft"/>.</summary>
    public static readonly StyledProperty<ObservableCollection<Control>> AppBarLeftProperty = AvaloniaProperty.Register<
        AppBar,
        ObservableCollection<Control>
    >(nameof(AppBarLeft));

    /// <summary>Property for <see cref="AppBarRight"/>.</summary>
    public static readonly StyledProperty<ObservableCollection<Control>> AppBarRightProperty =
        AvaloniaProperty.Register<AppBar, ObservableCollection<Control>>(nameof(AppBarRight));

    /// <summary>Property for <see cref="AppBarHeight"/>.</summary>
    public static readonly StyledProperty<double> AppBarHeightProperty = AvaloniaProperty.Register<AppBar, double>(
        nameof(AppBarHeight),
        88.0);

    /// <summary>Property for <see cref="IsOpen"/>.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty = AvaloniaProperty.Register<AppBar, bool>(
        nameof(IsOpen));

    /// <summary>Provides the _isPointerOver member.</summary>
    private bool _isPointerOver;

    /// <summary>Initializes a new instance of the <see cref="AppBar"/> class.</summary>
    public AppBar()
    {
        _ = SetValue(AppBarLeftProperty, new());
        _ = SetValue(AppBarRightProperty, new());
    }

    /// <summary>Gets or sets a value indicating whether the application bar is enabled.</summary>
    public bool AppBarEnabled
    {
        get => GetValue(AppBarEnabledProperty);
        set => SetValue(AppBarEnabledProperty, value);
    }

    /// <summary>Gets or sets whether the application bar stays open until explicitly closed.</summary>
    public bool AppBarIsSticky
    {
        get => GetValue(AppBarIsStickyProperty);
        set => SetValue(AppBarIsStickyProperty, value);
    }

    /// <summary>Gets the left-aligned content items.</summary>
    public ObservableCollection<Control> AppBarLeft
    {
        get => GetValue(AppBarLeftProperty);
    }

    /// <summary>Gets the right-aligned content items.</summary>
    public ObservableCollection<Control> AppBarRight
    {
        get => GetValue(AppBarRightProperty);
    }

    /// <summary>Gets or sets the height of the application bar when expanded.</summary>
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

    /// <summary>Shows the application bar.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ShowAppBar() => ShowAppBar(false);

    /// <summary>Shows the application bar.</summary>
    /// <param name="isSticky">If set to <c>true</c>, the bar stays open until explicitly closed.</param>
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

    /// <summary>Hides the application bar.</summary>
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

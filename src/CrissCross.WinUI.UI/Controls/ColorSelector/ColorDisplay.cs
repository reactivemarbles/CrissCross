// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Input;
using ButtonBase = Microsoft.UI.Xaml.Controls.Primitives.ButtonBase;
using CornerRadius = Microsoft.UI.Xaml.CornerRadius;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Shows the selected and secondary colors, with an optional hint color the user can apply.</summary>
/// <remarks>The inherited corner radius rounds both swatches. The hint swatch uses half of it.</remarks>
/// <seealso cref="DualPickerControlBase" />
[TemplatePart(Name = SwapButtonPart, Type = typeof(ButtonBase))]
[TemplatePart(Name = HintColorPart, Type = typeof(Microsoft.UI.Xaml.Controls.Grid))]
[TemplateVisualState(Name = HintVisibleState, GroupName = "HintStates")]
[TemplateVisualState(Name = HintHiddenState, GroupName = "HintStates")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ColorDisplay : DualPickerControlBase
{
    /// <summary>The name of the button that exchanges the colors.</summary>
    private const string SwapButtonPart = "PART_SwapButton";

    /// <summary>The name of the hint swatch.</summary>
    private const string HintColorPart = "PART_HintColor";

    /// <summary>The state that shows the hint swatch.</summary>
    private const string HintVisibleState = "HintVisible";

    /// <summary>The state that hides the hint swatch.</summary>
    private const string HintHiddenState = "HintHidden";

    /// <summary>The part of the corner radius that the hint swatch uses.</summary>
    private const double Half = 0.5D;

    /// <summary>The swap button in the current template.</summary>
    private ButtonBase? _swapButton;

    /// <summary>The hint swatch in the current template.</summary>
    private Microsoft.UI.Xaml.Controls.Grid? _hint;

    /// <summary>Initializes a new instance of the <see cref="ColorDisplay"/> class.</summary>
    public ColorDisplay()
    {
        DefaultStyleKey = typeof(ColorDisplay);
        _ = RegisterPropertyChangedCallback(CornerRadiusProperty, static (d, _) => ((ColorDisplay)d).UpdateHintCorners());
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Halves each corner of a radius.</summary>
    /// <param name="radius">The radius of the large swatches.</param>
    /// <returns>The radius of the hint swatch.</returns>
    internal static CornerRadius GetHintCorners(CornerRadius radius) =>
        new(radius.TopLeft * Half, radius.TopRight * Half, radius.BottomRight * Half, radius.BottomLeft * Half);

    /// <summary>Exchanges the main and secondary color states when the swap button is clicked.</summary>
    /// <param name="sender">The swap button.</param>
    /// <param name="e">The click notification. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void SwapButton_Click(object sender, RoutedEventArgs e) => SwapColors();

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) => base.MeasureOverride(SquareLayout.Constrain(availableSize));

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize) => SquareLayout.Arrange(this, finalSize);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_swapButton is not null)
        {
            _swapButton.Click -= SwapButton_Click;
        }

        if (_hint is not null)
        {
            _hint.PointerPressed -= OnHintPressed;
        }

        _swapButton = GetTemplateChild(SwapButtonPart) as ButtonBase;
        _hint = GetTemplateChild(HintColorPart) as Microsoft.UI.Xaml.Controls.Grid;
        if (_swapButton is not null)
        {
            _swapButton.Click += SwapButton_Click;
        }

        if (_hint is not null)
        {
            _hint.PointerPressed += OnHintPressed;
        }

        UpdateHintCorners();
        OnUseHintColorChanged();
    }

    /// <inheritdoc />
    protected override void OnUseHintColorChanged() =>
        _ = VisualStateManager.GoToState(this, UseHintColor ? HintVisibleState : HintHiddenState, false);

    /// <summary>Rounds the hint swatch to match the large swatches.</summary>
    private void UpdateHintCorners()
    {
        if (_hint is null)
        {
            return;
        }

        _hint.CornerRadius = GetHintCorners(CornerRadius);
    }

    /// <summary>Copies the hint color to the main color. A right or middle button does nothing.</summary>
    /// <param name="sender">The hint swatch.</param>
    /// <param name="e">The pointer data that tells which button is down.</param>
    private void OnHintPressed(object sender, PointerRoutedEventArgs e)
    {
        if (!e.GetCurrentPoint(_hint).Properties.IsLeftButtonPressed)
        {
            return;
        }

        SetMainColorFromHintColor();
        e.Handled = true;
    }
}

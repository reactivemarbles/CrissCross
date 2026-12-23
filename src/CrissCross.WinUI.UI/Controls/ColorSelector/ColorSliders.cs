// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Edits the components of a color on sliders and in text boxes, as RGB, HSV or HSL.</summary>
/// <seealso cref="PickerControlBase" />
[TemplatePart(Name = SelectorPart, Type = typeof(SelectorBar))]
[TemplateVisualState(Name = RgbState, GroupName = "ColorModelStates")]
[TemplateVisualState(Name = HsvState, GroupName = "ColorModelStates")]
[TemplateVisualState(Name = HslState, GroupName = "ColorModelStates")]
[TemplateVisualState(Name = AlphaVisibleState, GroupName = "AlphaStates")]
[TemplateVisualState(Name = AlphaHiddenState, GroupName = "AlphaStates")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ColorSliders : PickerControlBase
{
    /// <summary>Property for <see cref="SmallChange"/>.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(ColorSliders),
        new(1.0));

    /// <summary>Property for <see cref="ShowAlpha"/>.</summary>
    public static readonly DependencyProperty ShowAlphaProperty = DependencyProperty.Register(
        nameof(ShowAlpha),
        typeof(bool),
        typeof(ColorSliders),
        new(true, static (d, _) => ((ColorSliders)d).UpdateAlphaState()));

    /// <summary>The name of the color model tabs in the template.</summary>
    private const string SelectorPart = "PART_Selector";

    /// <summary>The state that shows red, green and blue.</summary>
    private const string RgbState = "Rgb";

    /// <summary>The state that shows hue, saturation and value.</summary>
    private const string HsvState = "Hsv";

    /// <summary>The state that shows hue, saturation and lightness.</summary>
    private const string HslState = "Hsl";

    /// <summary>The state that shows the opacity.</summary>
    private const string AlphaVisibleState = "AlphaVisible";

    /// <summary>The state that hides the opacity.</summary>
    private const string AlphaHiddenState = "AlphaHidden";

    /// <summary>The index of the HSV tab.</summary>
    private const int HsvTabIndex = 1;

    /// <summary>The index of the HSL tab.</summary>
    private const int HslTabIndex = 2;

    /// <summary>The color model tabs in the current template.</summary>
    private SelectorBar? _selector;

    /// <summary>Initializes a new instance of the <see cref="ColorSliders"/> class.</summary>
    public ColorSliders() => DefaultStyleKey = typeof(ColorSliders);

    /// <summary>Gets or sets the step of an arrow key or a wheel notch, in the units of each slider. The default is 1.</summary>
    public double SmallChange
    {
        get => (double)GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can see and edit the opacity. The default is true.</summary>
    public bool ShowAlpha
    {
        get => (bool)GetValue(ShowAlphaProperty);
        set => SetValue(ShowAlphaProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Finds the state that shows the sliders of a tab.</summary>
    /// <param name="tabIndex">The index of the tab. An index without a tab shows the first color model.</param>
    /// <returns>The name of the state.</returns>
    internal static string GetModelState(int tabIndex) => tabIndex switch
    {
        HsvTabIndex => HsvState,
        HslTabIndex => HslState,
        _ => RgbState,
    };

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_selector is not null)
        {
            _selector.SelectionChanged -= OnSelectionChanged;
        }

        _selector = GetTemplateChild(SelectorPart) as SelectorBar;
        if (_selector is not null)
        {
            _selector.SelectedItem ??= _selector.Items.Count > 0 ? _selector.Items[0] : null;
            _selector.SelectionChanged += OnSelectionChanged;
        }

        UpdateModelState();
        UpdateAlphaState();
    }

    /// <summary>Shows the sliders of the tab that the user selects.</summary>
    /// <param name="sender">The tabs.</param>
    /// <param name="args">The selection data. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnSelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args) => UpdateModelState();

    /// <summary>Shows the sliders of the selected tab.</summary>
    private void UpdateModelState()
    {
        var index = _selector?.SelectedItem is { } item ? _selector.Items.IndexOf(item) : 0;
        _ = VisualStateManager.GoToState(this, GetModelState(index), false);
    }

    /// <summary>Shows or hides the opacity.</summary>
    private void UpdateAlphaState() =>
        _ = VisualStateManager.GoToState(this, ShowAlpha ? AlphaVisibleState : AlphaHiddenState, false);
}

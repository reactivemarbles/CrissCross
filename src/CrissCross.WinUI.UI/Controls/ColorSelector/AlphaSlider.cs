// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Edits the opacity of a color on a slider that previews it.</summary>
/// <seealso cref="PickerControlBase" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class AlphaSlider : PickerControlBase
{
    /// <summary>Property for <see cref="SmallChange"/>.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(AlphaSlider),
        new(1.0));

    /// <summary>Initializes a new instance of the <see cref="AlphaSlider"/> class.</summary>
    public AlphaSlider() => DefaultStyleKey = typeof(AlphaSlider);

    /// <summary>Gets or sets the step of an arrow key or a wheel notch, on a scale from 0 to 255. The default is 1.</summary>
    public double SmallChange
    {
        get => (double)GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}

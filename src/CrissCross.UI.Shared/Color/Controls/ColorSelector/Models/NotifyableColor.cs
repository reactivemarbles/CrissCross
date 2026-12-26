// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Exposes stored color components in the units used by the picker. It reports changes to bindings.</summary>
/// <param name="colorStateStorage">The store that supplies the color and receives updates.</param>
/// <remarks>
/// On WinUI, writing a component that is already set does nothing, so two bindings that follow each other come to rest.
/// Call <see cref="UpdateEverything"/> with the prior state when the underlying store changes outside a picker.
/// </remarks>
/// <seealso cref="RxObject" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#if CRISSCROSS_WINUI
[WinRT.GeneratedBindableCustomProperty]
public partial class NotifyableColor(IColorStateStorage colorStateStorage) : RxObject
#else
public class NotifyableColor(IColorStateStorage colorStateStorage) : RxObject
#endif
{
    /// <summary>The scale used to convert normalized color channels to byte channel values.</summary>
    private const double ColorChannelScale = byte.MaxValue;

    /// <summary>The scale used to convert normalized saturation, value, and lightness to percentages.</summary>
    private const double PercentageScale = 100D;

    /// <summary>Gets or sets opacity without changing the color itself.</summary>
    /// <value>Opacity from 0 (transparent) to 255 (opaque).</value>
    public double A
    {
        get => colorStateStorage.ColorState.A * ColorChannelScale;
        set
        {
            var state = colorStateStorage.ColorState;
#if CRISSCROSS_WINUI
            if (DoubleComparison.AreClose(state.A, value / ColorChannelScale))
            {
                return;
            }
#endif

            state.A = value / ColorChannelScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the red intensity in the backing store.</summary>
    /// <value>Red intensity from 0 to 255.</value>
    public double RGB_R
    {
        get => colorStateStorage.ColorState.RGB_R * ColorChannelScale;
        set
        {
            var state = colorStateStorage.ColorState;
#if CRISSCROSS_WINUI
            if (DoubleComparison.AreClose(state.RGB_R, value / ColorChannelScale))
            {
                return;
            }
#endif

            state.RGB_R = value / ColorChannelScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the green intensity in the backing store.</summary>
    /// <value>Green intensity from 0 to 255.</value>
    public double RGB_G
    {
        get => colorStateStorage.ColorState.RGB_G * ColorChannelScale;
        set
        {
            var state = colorStateStorage.ColorState;
#if CRISSCROSS_WINUI
            if (DoubleComparison.AreClose(state.RGB_G, value / ColorChannelScale))
            {
                return;
            }
#endif

            state.RGB_G = value / ColorChannelScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the blue intensity in the backing store.</summary>
    /// <value>Blue intensity from 0 to 255.</value>
    public double RGB_B
    {
        get => colorStateStorage.ColorState.RGB_B * ColorChannelScale;
        set
        {
            var state = colorStateStorage.ColorState;
#if CRISSCROSS_WINUI
            if (DoubleComparison.AreClose(state.RGB_B, value / ColorChannelScale))
            {
                return;
            }
#endif

            state.RGB_B = value / ColorChannelScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets hue in the hue, saturation, and value (HSV) model.</summary>
    /// <value>The hue angle in degrees.</value>
    public double HSV_H
    {
        get => colorStateStorage.ColorState.HSV_H;
        set
        {
            var state = colorStateStorage.ColorState;
#if CRISSCROSS_WINUI
            if (DoubleComparison.AreClose(state.HSV_H, value))
            {
                return;
            }
#endif

            state.HSV_H = value;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the HSV saturation in the backing store.</summary>
    /// <value>Saturation as a percentage from 0 to 100.</value>
    public double HSV_S
    {
        get => colorStateStorage.ColorState.HSV_S * PercentageScale;
        set
        {
            var state = colorStateStorage.ColorState;
#if CRISSCROSS_WINUI
            if (DoubleComparison.AreClose(state.HSV_S, value / PercentageScale))
            {
                return;
            }
#endif

            state.HSV_S = value / PercentageScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the HSV brightness in the backing store.</summary>
    /// <value>Brightness as a percentage from 0 to 100.</value>
    public double HSV_V
    {
        get => colorStateStorage.ColorState.HSV_V * PercentageScale;
        set
        {
            var state = colorStateStorage.ColorState;
#if CRISSCROSS_WINUI
            if (DoubleComparison.AreClose(state.HSV_V, value / PercentageScale))
            {
                return;
            }
#endif

            state.HSV_V = value / PercentageScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets hue in the hue, saturation, and lightness (HSL) model.</summary>
    /// <value>The hue angle in degrees.</value>
    public double HSL_H
    {
        get => colorStateStorage.ColorState.HSL_H;
        set
        {
            var state = colorStateStorage.ColorState;
#if CRISSCROSS_WINUI
            if (DoubleComparison.AreClose(state.HSL_H, value))
            {
                return;
            }
#endif

            state.HSL_H = value;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the HSL saturation in the backing store.</summary>
    /// <value>Saturation as a percentage from 0 to 100.</value>
    public double HSL_S
    {
        get => colorStateStorage.ColorState.HSL_S * PercentageScale;
        set
        {
            var state = colorStateStorage.ColorState;
#if CRISSCROSS_WINUI
            if (DoubleComparison.AreClose(state.HSL_S, value / PercentageScale))
            {
                return;
            }
#endif

            state.HSL_S = value / PercentageScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the HSL lightness in the backing store.</summary>
    /// <value>Lightness from 0% (black) to 100% (white).</value>
    public double HSL_L
    {
        get => colorStateStorage.ColorState.HSL_L * PercentageScale;
        set
        {
            var state = colorStateStorage.ColorState;
#if CRISSCROSS_WINUI
            if (DoubleComparison.AreClose(state.HSL_L, value / PercentageScale))
            {
                return;
            }
#endif

            state.HSL_L = value / PercentageScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Notifies bindings about each component that differs from the prior state.</summary>
    /// <param name="oldValue">The state before the change. The method compares it with the state's current stored components.</param>
    public void UpdateEverything(ColorState oldValue)
    {
        var currentValue = colorStateStorage.ColorState;
        RaiseIfChanged(currentValue.A, oldValue.A, nameof(A));
        RaiseIfChanged(currentValue.RGB_R, oldValue.RGB_R, nameof(RGB_R));
        RaiseIfChanged(currentValue.RGB_G, oldValue.RGB_G, nameof(RGB_G));
        RaiseIfChanged(currentValue.RGB_B, oldValue.RGB_B, nameof(RGB_B));
        RaiseIfChanged(currentValue.HSV_H, oldValue.HSV_H, nameof(HSV_H));
        RaiseIfChanged(currentValue.HSV_S, oldValue.HSV_S, nameof(HSV_S));
        RaiseIfChanged(currentValue.HSV_V, oldValue.HSV_V, nameof(HSV_V));
        RaiseIfChanged(currentValue.HSL_H, oldValue.HSL_H, nameof(HSL_H));
        RaiseIfChanged(currentValue.HSL_S, oldValue.HSL_S, nameof(HSL_S));
        RaiseIfChanged(currentValue.HSL_L, oldValue.HSL_L, nameof(HSL_L));
    }

    /// <summary>Raises a property change unless both component readings are close enough to match.</summary>
    /// <param name="currentValue">The component reading from the current state.</param>
    /// <param name="oldValue">The corresponding component reading before the change.</param>
    /// <param name="propertyName">The binding property to report.</param>
    private void RaiseIfChanged(double currentValue, double oldValue, string propertyName)
    {
        if (DoubleComparison.AreClose(currentValue, oldValue))
        {
            return;
        }

        ((IReactiveObject)this).RaisePropertyChanged(new(propertyName));
    }
}

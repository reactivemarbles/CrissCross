// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Contains the shared gauge dependency properties.</summary>
public sealed partial class CircularGauge
{
    /// <summary>The detection time out property.</summary>
    public static readonly DependencyProperty DetectionTimeOutProperty = DependencyProperty.Register(
        nameof(DetectionTimeOut),
        typeof(int),
        typeof(CircularGauge),
        new(1));

    /// <summary>The detect value or error property.</summary>
    public static readonly DependencyProperty DetectValueOrErrorProperty = DependencyProperty.Register(
        nameof(DetectValueOrError),
        typeof(bool),
        typeof(CircularGauge),
        new(false, OnDetectValueOrErrorPropertyChanged));

    /// <summary>Dependency property to Get/Set the Dial Text Font Size.</summary>
    public static readonly DependencyProperty DialTextFontSizeProperty = DependencyProperty.Register(
        nameof(DialTextFontSize),
        typeof(double),
        typeof(CircularGauge),
        new(14D));

    /// <summary>The value text font size property.</summary>
    public static readonly DependencyProperty ValueTextFontSizeProperty = DependencyProperty.Register(
        nameof(ValueTextFontSize),
        typeof(double),
        typeof(CircularGauge),
        new(14D));

    /// <summary>Dependency property to Get/Set the Dial Text Offset.</summary>
    public static readonly DependencyProperty DialTextOffsetProperty = DependencyProperty.Register(
        nameof(DialTextOffset),
        typeof(double),
        typeof(CircularGauge),
        new(-40D));

    /// <summary>Dependency property to Get/Set the Dial Text.</summary>
    public static readonly DependencyProperty DialTextProperty = DependencyProperty.Register(
        nameof(DialText),
        typeof(string),
        typeof(CircularGauge),
        new("CrissCross"));

    /// <summary>The display alignment property.</summary>
    public static readonly DependencyProperty DisplayAlignmentProperty = DependencyProperty.Register(
        nameof(DisplayAlignment),
        typeof(TextAlignment),
        typeof(CircularGauge),
        new(TextAlignment.Center));

    /// <summary>The display border colour property.</summary>
    public static readonly DependencyProperty DisplayBorderColourProperty = DependencyProperty.Register(
        nameof(DisplayBorderColour),
        typeof(Brush),
        typeof(CircularGauge),
        new(null));

    /// <summary>The display value property.</summary>
    public static readonly DependencyProperty DisplayValueProperty = DependencyProperty.Register(
        nameof(DisplayValue),
        typeof(Visibility),
        typeof(CircularGauge),
        new(Visibility.Visible));

    /// <summary>The error property.</summary>
    public static readonly DependencyProperty ErrorProperty = DependencyProperty.Register(
        nameof(Error),
        typeof(bool),
        typeof(CircularGauge),
        new(false));

    /// <summary>Dependency property to Get/Set the image offset.</summary>
    public static readonly DependencyProperty ImageOffsetProperty = DependencyProperty.Register(
        nameof(ImageOffset),
        typeof(double),
        typeof(CircularGauge),
        new(-50D));

    /// <summary>Dependency property to Get/Set the image Size.</summary>
    public static readonly DependencyProperty ImageSizeProperty = DependencyProperty.Register(
        nameof(ImageSize),
        typeof(Size),
        typeof(CircularGauge),
        new(new Size(40, 50)));

    /// <summary>Dependency property to Get/Set the Pointer cap Radius.</summary>
    public static readonly DependencyProperty PointerCapRadiusProperty = DependencyProperty.Register(
        nameof(PointerCapRadius),
        typeof(double),
        typeof(CircularGauge),
        new(35D));

    /// <summary>Dependency property to Get/Set the Pointer Thickness.</summary>
    public static readonly DependencyProperty PointerThicknessProperty = DependencyProperty.Register(
        nameof(PointerThickness),
        typeof(double),
        typeof(CircularGauge),
        new(16D));

    /// <summary>Dependency property to Get/Set the range indicator light offset.</summary>
    public static readonly DependencyProperty RangeIndicatorLightOffsetProperty = DependencyProperty.Register(
        nameof(RangeIndicatorLightOffset),
        typeof(double),
        typeof(CircularGauge),
        new(80D));

    /// <summary>Dependency property to Get/Set the Range Indicator light Radius.</summary>
    public static readonly DependencyProperty RangeIndicatorLightRadiusProperty = DependencyProperty.Register(
        nameof(RangeIndicatorLightRadius),
        typeof(double),
        typeof(CircularGauge),
        new(10D));

    /// <summary>The range indicator light visible property.</summary>
    public static readonly DependencyProperty RangeIndicatorLightVisibleProperty = DependencyProperty.Register(
        nameof(RangeIndicatorLightVisible),
        typeof(Visibility),
        typeof(CircularGauge),
        new(Visibility.Visible));

    /// <summary>Identifies the property that resets the pointer to the start of the scale when the template loads.</summary>
    public static readonly DependencyProperty ResetPointerOnStartUpProperty = DependencyProperty.Register(
        nameof(ResetPointerOnStartUp),
        typeof(bool),
        typeof(CircularGauge),
        new(true));

    /// <summary>The show error property.</summary>
    public static readonly DependencyProperty ShowErrorProperty = DependencyProperty.Register(
        nameof(ShowError),
        typeof(Visibility),
        typeof(CircularGauge),
        new(Visibility.Collapsed));

    /// <summary>The unit property.</summary>
    public static readonly DependencyProperty UnitProperty = DependencyProperty.Register(
        nameof(Unit),
        typeof(string),
        typeof(CircularGauge),
        new(string.Empty));

    /// <summary>The value background property.</summary>
    public static readonly DependencyProperty ValueBackgroundProperty = DependencyProperty.Register(
        nameof(ValueBackground),
        typeof(Brush),
        typeof(CircularGauge),
        new(null));

    /// <summary>Dependency property to Get/Set the value.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(CircularGauge),
        new(0D, OnValuePropertyChanged));
}

// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents the base class for an icon UI element.</summary>
[System.Diagnostics.DebuggerDisplay("IconElement: {Foreground}")]
public class IconElement : Control
{
    /// <summary>Property for <see cref="Foreground"/>.</summary>
    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<IconElement>();

    /// <summary>Provides the IconElement member.</summary>
    static IconElement() => FocusableProperty.OverrideDefaultValue<IconElement>(false);

    /// <summary>Gets or sets the foreground brush.</summary>
    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>Provides the Coerce member.</summary>
    /// <param name="o">The dependency object.</param>
    /// <param name="baseValue">The value to be coerced.</param>
    /// <returns>An IconElement, either directly or derived from an IconSourceElement.</returns>
    /// <exception cref="ArgumentException">An argument is not valid.</exception>
    public static object? Coerce(AvaloniaObject o, object? baseValue) =>
        baseValue switch
        {
            IconSourceElement iconSourceElement => iconSourceElement.CreateIconElement(),
            IconElement or null => baseValue,
            _ => throw new ArgumentException(
                message: $"Expected either '{typeof(IconSourceElement)}' or '{typeof(IconElement)}' "
                    + $"but got '{baseValue.GetType()}'.",
                paramName: nameof(baseValue)),
        };
}

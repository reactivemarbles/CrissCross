// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a control that allows numeric input with increment/decrement buttons.</summary>
[System.Diagnostics.DebuggerDisplay("NumberBox: {CornerRadius}")]
public class NumberBox : NumericUpDown
{
    /// <summary>Property for <see cref="CornerRadius"/>.</summary>
    public static new readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        AvaloniaProperty.Register<NumberBox, CornerRadius>(nameof(CornerRadius));

    /// <summary>Gets or sets the corner radius.</summary>
    public new CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }
}

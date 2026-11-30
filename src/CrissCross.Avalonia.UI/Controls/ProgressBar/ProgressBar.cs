// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a control that indicates progress by displaying a bar.</summary>
[System.Diagnostics.DebuggerDisplay("ProgressBar: {CornerRadius}")]
public class ProgressBar : global::Avalonia.Controls.ProgressBar
{
    /// <summary>Property for <see cref="CornerRadius"/>.</summary>
    public static new readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        AvaloniaProperty.Register<ProgressBar, CornerRadius>(nameof(CornerRadius));

    /// <summary>Gets or sets the corner radius.</summary>
    public new CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }
}

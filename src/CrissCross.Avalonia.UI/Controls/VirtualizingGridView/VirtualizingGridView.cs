// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Layout;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Simple control that displays a grid of items.</summary>
[System.Diagnostics.DebuggerDisplay("VirtualizingGridView: {Orientation}")]
public class VirtualizingGridView : global::Avalonia.Controls.ListBox
{
    /// <summary>Property for <see cref="Orientation"/>.</summary>
    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<
        VirtualizingGridView,
        Orientation
    >(nameof(Orientation), Orientation.Vertical);

    /// <summary>Gets or sets the orientation.</summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }
}

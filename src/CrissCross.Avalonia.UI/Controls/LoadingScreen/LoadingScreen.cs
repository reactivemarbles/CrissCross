// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a loading screen overlay control.</summary>
[System.Diagnostics.DebuggerDisplay("LoadingScreen: {IsLoading}")]
public class LoadingScreen : TemplatedControl
{
    /// <summary>Property for <see cref="IsLoading"/>.</summary>
    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<LoadingScreen, bool>(nameof(IsLoading), false);

    /// <summary>Gets or sets a value indicating whether the loading screen is visible.</summary>
    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }
}

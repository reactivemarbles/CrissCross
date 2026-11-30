// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Specifies identifiers to indicate the return value of a <see cref="ContentDialog"/>.</summary>
public enum ContentDialogResult
{
    /// <summary>No button was tapped.</summary>
    None = 0,

    /// <summary>The primary button was tapped by the user.</summary>
    Primary = 1,

    /// <summary>The secondary button was tapped by the user.</summary>
    Secondary = 2,
}

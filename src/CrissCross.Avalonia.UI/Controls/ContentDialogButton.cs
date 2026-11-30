// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Defines constants that specify the default button on a <see cref="ContentDialog"/>.</summary>
public enum ContentDialogButton
{
    /// <summary>The primary button is the default.</summary>
    Primary = 0,

    /// <summary>The secondary button is the default.</summary>
    Secondary = 1,

    /// <summary>The close button is the default.</summary>
    Close = 2,
}

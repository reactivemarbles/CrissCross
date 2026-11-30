// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Disabled State.</summary>
public enum DisabledState
{
    /// <summary>The ignore.</summary>
    Ignore = 0,

    /// <summary>The un checked.</summary>
    UnChecked = 1,

    /// <summary>The checked.</summary>
    Checked = 2,
}

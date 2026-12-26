// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Tells what a column header is used for.</summary>
public enum GridViewColumnHeaderRole
{
    /// <summary>The header labels a column.</summary>
    Normal = 0,

    /// <summary>The header follows the pointer while its column is moved.</summary>
    Floating = 1,

    /// <summary>The header fills the space after the last column.</summary>
    Padding = 2,
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Selects what a <see cref="NumberBox"/> does with text that is not a number.</summary>
public enum NumberBoxValidationMode
{
    /// <summary>Invalid input is replaced by the text of the current value.</summary>
    InvalidInputOverwritten = 0,

    /// <summary>Invalid input stays in the box, and the value does not change.</summary>
    Disabled = 1,
}

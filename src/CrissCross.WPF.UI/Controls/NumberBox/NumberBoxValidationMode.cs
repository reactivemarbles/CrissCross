// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Identifies the requested policy for invalid input in a number box.</summary>
/// <remarks>The built-in number box validation does not use this setting to choose its behavior.</remarks>
public enum NumberBoxValidationMode
{
    /// <summary>Requests that invalid input be replaced by the displayed value.</summary>
    InvalidInputOverwritten = 0,

    /// <summary>Requests that invalid input be left alone.</summary>
    Disabled = 1,
}

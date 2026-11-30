// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Describes the visual and validation state of a form field container.</summary>
public enum FormFieldState
{
    /// <summary>The field is in its default state.</summary>
    Normal = 0,

    /// <summary>The field currently has input focus.</summary>
    Focused = 1,

    /// <summary>The field value has passed validation.</summary>
    Valid = 2,

    /// <summary>The field has non-blocking validation warnings.</summary>
    Warning = 3,

    /// <summary>The field has blocking validation errors.</summary>
    Invalid = 4,

    /// <summary>The field has validation work in progress.</summary>
    Pending = 5,
}

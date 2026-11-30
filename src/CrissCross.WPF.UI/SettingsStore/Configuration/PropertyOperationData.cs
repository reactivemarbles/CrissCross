// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <summary>Describes a property value before the settings store saves or restores it.</summary>
/// <param name="Property">The storage name of the tracked property.</param>
/// <param name="Value">The property value that the operation will save or restore.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="PropertyOperationData"/> class.
/// </remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed record PropertyOperationData(string Property, object? Value)
{
    /// <summary>Gets a value indicating whether to cancel this property operation.</summary>
    public bool Cancel { get; init; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}

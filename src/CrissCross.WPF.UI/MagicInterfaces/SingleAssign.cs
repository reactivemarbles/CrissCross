// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using System.Threading;
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Accepts one assignment and ignores all later attempts to replace it.</summary>
/// <typeparam name="T">The type of value to hold.</typeparam>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class SingleAssign<T>
{
    /// <summary>Tracks whether an assignment has already claimed the slot.</summary>
    private int _assigned;

    /// <summary>Gets the assigned value, or the default for <typeparamref name="T"/> before assignment.</summary>
    public T? Value { get; private set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Stores the value if no earlier call has claimed the slot.</summary>
    /// <param name="value">The value to store. A null value still counts as an assignment.</param>
    public void Assign(T? value)
    {
        if (Interlocked.Exchange(ref _assigned, 1) != 0)
        {
            return;
        }

        Value = value;
    }
}

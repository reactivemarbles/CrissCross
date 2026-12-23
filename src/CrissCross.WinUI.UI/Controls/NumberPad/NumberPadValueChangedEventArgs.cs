// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Describes a change of a number that a <see cref="NumberPad"/> can edit.</summary>
/// <param name="userChanged"><c>true</c> if the user changed the value; otherwise, <c>false</c>.</param>
/// <param name="value">The numerical reading after the change.</param>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class NumberPadValueChangedEventArgs(bool userChanged, double value) : EventArgs
{
    /// <summary>Gets a value indicating whether the value was changed by the user.</summary>
    public bool UserChanged { get; } = userChanged;

    /// <summary>Gets the numerical reading after the change.</summary>
    public double Value { get; } = value;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}

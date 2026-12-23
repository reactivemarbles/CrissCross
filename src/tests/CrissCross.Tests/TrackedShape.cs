// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.WPF.UI.Configuration.Attributes;

namespace CrissCross.Tests;

/// <summary>A base type whose settings its derived types inherit.</summary>
[System.Diagnostics.DebuggerDisplay("TrackedShape: {Title}")]
public class TrackedShape
{
    /// <summary>Ends tracking.</summary>
    [StopTrackingOn]
    public event EventHandler? Closed;

    /// <summary>Gets or sets a setting without a default.</summary>
    [Trackable]
    public string? Title { get; set; }

    /// <summary>Raises <see cref="Closed"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Close() => Closed?.Invoke(this, EventArgs.Empty);
}

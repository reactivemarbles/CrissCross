// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;
using CrissCross.WPF.UI.Configuration.Attributes;

namespace CrissCross.Tests;

/// <summary>A type with every kind of member that the settings generator supports.</summary>
[System.Diagnostics.DebuggerDisplay("TrackedWindow: {Id}")]
public sealed class TrackedWindow : TrackedShape
{
    /// <summary>The identifier.</summary>
    internal const int Identifier = 7;

    /// <summary>The default width.</summary>
    private const double DefaultWidth = 1.5;

    /// <summary>The default count.</summary>
    private const long DefaultCount = 5;

    /// <summary>Saves the settings.</summary>
    [PersistOn]
    public event EventHandler<CancelEventArgs>? Moved;

    /// <summary>Gets the identifier.</summary>
    [TrackingId]
    public int Id { get; } = Identifier;

    /// <summary>Gets or sets a fractional setting.</summary>
    [Trackable]
    [DefaultValue(DefaultWidth)]
    public double Width { get; set; }

    /// <summary>Gets or sets a 64-bit setting.</summary>
    [Trackable]
    [DefaultValue(DefaultCount)]
    public long Count { get; set; }

    /// <summary>Gets an enum setting that only this assembly can change.</summary>
    [Trackable]
    [DefaultValue(TrackedLayout.Narrow)]
    public TrackedLayout Layout { get; internal set; }

    /// <summary>Gets or sets a setting whose default is null.</summary>
    [Trackable]
    [DefaultValue(null)]
    public int? Optional { get; set; }

    /// <summary>Gets or sets a value that is not saved.</summary>
    public int Untracked { get; set; }

    /// <summary>Raises <see cref="Moved"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Move() => Moved?.Invoke(this, new());
}

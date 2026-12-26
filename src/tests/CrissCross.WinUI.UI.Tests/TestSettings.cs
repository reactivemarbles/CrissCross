// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration.Attributes;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Configuration.Attributes;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>An object whose settings are saved, described by attributes.</summary>
/// <param name="id">The identifier.</param>
[System.Diagnostics.DebuggerDisplay("TestSettings: {Id}")]
public class TestSettings(string id)
{
    /// <summary>The width that is used when none is saved.</summary>
    internal const double DefaultWidth = 1.5;

    /// <summary>Saves the settings.</summary>
    [PersistOn]
    public event EventHandler? Changed;

    /// <summary>Ends the tracking.</summary>
    [StopTrackingOn]
    public event EventHandler? Closed;

    /// <summary>Gets the identifier.</summary>
    [TrackingId]
    public string Id { get; } = id;

    /// <summary>Gets or sets a setting with a default.</summary>
    [Trackable]
    [DefaultValue(DefaultWidth)]
    public double Width { get; set; }

    /// <summary>Gets or sets a setting without a default.</summary>
    [Trackable]
    public int Count { get; set; }

    /// <summary>Gets or sets an enum setting.</summary>
    [Trackable]
    public DayOfWeek Day { get; set; }

    /// <summary>Gets or sets a value that is not saved.</summary>
    public int Untracked { get; set; }

    /// <summary>Reports a change.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Change() => Changed?.Invoke(this, EventArgs.Empty);

    /// <summary>Reports the end.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Close() => Closed?.Invoke(this, EventArgs.Empty);
}

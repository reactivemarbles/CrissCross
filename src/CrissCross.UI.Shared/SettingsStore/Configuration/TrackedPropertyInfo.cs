// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Configuration;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <summary>Describes how to read, write and restore a tracked property.</summary>
/// <param name="Getter">Reads the current property value from the tracked object.</param>
/// <param name="Setter">Writes a property value to the tracked object.</param>
/// <param name="IsDefaultSpecified">Whether a default was supplied, even if that default is null.</param>
/// <param name="DefaultValue">The value to restore when no saved value exists and a default was supplied.</param>
#if CRISSCROSS_WINUI
[System.Diagnostics.DebuggerDisplay("TrackedPropertyInfo: {ToString(),nq}")]
#else
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public sealed record TrackedPropertyInfo(
    Func<object, object?>? Getter,
    Action<object, object?>? Setter,
    bool IsDefaultSpecified,
    object? DefaultValue)
{
    /// <summary>Initializes a new instance of the <see cref="TrackedPropertyInfo"/> class.</summary>
    /// <param name="getter">Reads the property from the tracked object.</param>
    /// <param name="setter">Writes the property on the tracked object.</param>
    internal TrackedPropertyInfo(Func<object, object?>? getter, Action<object, object?>? setter)
        : this(getter, setter, false, null) { }

    /// <summary>Initializes a new instance of the <see cref="TrackedPropertyInfo"/> class.</summary>
    /// <param name="getter">Reads the property from the tracked object.</param>
    /// <param name="setter">Writes the property on the tracked object.</param>
    /// <param name="defaultValue">The value to restore when the settings store has no saved value.</param>
    internal TrackedPropertyInfo(Func<object, object?>? getter, Action<object, object?>? setter, object? defaultValue)
        : this(getter, setter, true, defaultValue) { }
#if !CRISSCROSS_WINUI

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
#endif
}

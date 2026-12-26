// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Identifies the target type for a tracking configuration.</summary>
/// <typeparam name="T">The tracked type.</typeparam>
#if CRISSCROSS_WINUI
[System.Diagnostics.DebuggerDisplay("TrackingRequest: {TargetType}")]
#else
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public sealed class TrackingRequest<T>
{
    /// <summary>Gets the tracked runtime type.</summary>
    public Type TargetType => typeof(T);
#if !CRISSCROSS_WINUI

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
#endif
}

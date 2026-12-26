// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration.Attributes;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Configuration.Attributes;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration.Attributes;
#else
namespace CrissCross.WPF.UI.Configuration.Attributes;
#endif

/// <summary>Represents StopTrackingOnAttribute.</summary>
/// <seealso cref="Attribute" />
[AttributeUsage(AttributeTargets.Event)]
#if !CRISSCROSS_WINUI
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public sealed class StopTrackingOnAttribute : Attribute
#if CRISSCROSS_WINUI
{}
#else
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
#endif

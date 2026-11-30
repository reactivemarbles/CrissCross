// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Reports a failure while loading or drawing an animated GIF.</summary>
/// <param name="source">The image or brush associated with the failure.</param>
/// <param name="exception">The exception that caused the failure.</param>
/// <param name="kind">The stage at which the animation failed.</param>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class AnimationErrorEventArgs(object source, Exception exception, AnimationErrorKind kind) : RoutedEventArgs(AnimationBehavior.ErrorEvent, source)
{
    /// <summary>Gets the exception that caused the failure.</summary>
    public Exception Exception { get; } = exception;

    /// <summary>Gets the stage of the animation that failed, such as loading or rendering.</summary>
    public AnimationErrorKind Kind { get; } = kind;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}

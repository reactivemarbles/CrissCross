// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Stops a change that a control makes to itself from starting the same change again.</summary>
internal sealed class ChangeGate
{
    /// <summary>One while a change runs, and zero otherwise.</summary>
    private int _isRunning;

    /// <summary>Gets a value indicating whether a change runs.</summary>
    internal bool IsRunning => Volatile.Read(ref _isRunning) != 0;

    /// <summary>Starts a change.</summary>
    /// <returns><see langword="true"/> when the change can run. The caller must then call <see cref="Exit"/>.</returns>
    internal bool TryEnter() => Interlocked.Exchange(ref _isRunning, 1) == 0;

    /// <summary>Ends the change.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Exit() => Interlocked.Exchange(ref _isRunning, 0);
}

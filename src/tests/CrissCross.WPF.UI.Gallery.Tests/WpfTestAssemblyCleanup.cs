// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.WPF.UI.Gallery.Tests;

/// <summary>Releases the shared WPF runtime after the test assembly completes.</summary>
public static class WpfTestAssemblyCleanup
{
    /// <summary>Stops the gallery application and the dispatcher that owns its resources.</summary>
    /// <returns>The shutdown task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [After(HookType.Assembly)]
    public static Task Shutdown() => WpfTestDispatcher.ShutdownAsync();
}

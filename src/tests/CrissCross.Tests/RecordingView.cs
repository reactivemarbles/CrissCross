// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Tests;

/// <summary>A view that can opt in to navigation callbacks.</summary>
internal sealed class RecordingView : IViewFor, INotifiyNavigation
{
    /// <inheritdoc/>
    public object? ViewModel { get; set; }

    /// <inheritdoc/>
    public bool ISetupNavigatedTo { get; set; }

    /// <inheritdoc/>
    public bool ISetupNavigatedFrom { get; set; }

    /// <inheritdoc/>
    public bool ISetupNavigating { get; set; }

    /// <inheritdoc/>
    public CompositeDisposable CleanUp { get; } = [];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => CleanUp.Dispose();
}

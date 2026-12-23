// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ContentPresenter = Microsoft.UI.Xaml.Controls.ContentPresenter;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A dialog service that records the dialog to show and answers at once.</summary>
[System.Diagnostics.DebuggerDisplay("TestContentDialogService: {Shown}")]
internal sealed class TestContentDialogService : IContentDialogService
{
    /// <summary>Gets the last dialog.</summary>
    internal ContentDialog? Shown { get; private set; }

    /// <inheritdoc />
    public void SetContentPresenter(ContentPresenter contentPresenter) => throw new NotSupportedException();

    /// <inheritdoc />
    public ContentPresenter GetContentPresenter() => throw new NotSupportedException();

    /// <inheritdoc />
    public Task<ContentDialogResult> ShowAsync(ContentDialog dialog, CancellationToken cancellationToken)
    {
        Shown = dialog;
        return Task.FromResult(ContentDialogResult.Primary);
    }
}

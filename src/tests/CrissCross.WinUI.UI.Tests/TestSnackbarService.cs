// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using IconElement = Microsoft.UI.Xaml.Controls.IconElement;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A snackbar service that records the message to show.</summary>
[System.Diagnostics.DebuggerDisplay("TestSnackbarService: {Shown}")]
internal sealed class TestSnackbarService : ISnackbarService
{
    /// <inheritdoc />
    public TimeSpan DefaultTimeOut { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>Gets the title, text, appearance and duration of the last message.</summary>
    internal (string Title, string Message, ControlAppearance Appearance, TimeSpan Timeout)? Shown { get; private set; }

    /// <inheritdoc />
    public void SetSnackbarPresenter(SnackbarPresenter contentPresenter) => throw new NotSupportedException();

    /// <inheritdoc />
    public SnackbarPresenter GetSnackbarPresenter() => throw new NotSupportedException();

    /// <inheritdoc />
    public void Show(string title, string message, ControlAppearance appearance, IconElement? icon, TimeSpan timeout) =>
        Shown = (title, message, appearance, timeout);
}

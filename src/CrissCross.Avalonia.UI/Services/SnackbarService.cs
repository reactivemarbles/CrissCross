// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>A service that provides methods related to displaying the <see cref="Snackbar"/>.</summary>
[System.Diagnostics.DebuggerDisplay("SnackbarService: {DefaultTimeOut}")]
public class SnackbarService : ISnackbarService
{
    /// <summary>The initial default timeout, in seconds.</summary>
    private const int DefaultTimeoutSeconds = 5;

    /// <summary>The presenter that displays snackbars, or <see langword="null"/> until one is set.</summary>
    private SnackbarPresenter? _presenter;

    /// <summary>The snackbar that every call reuses, or <see langword="null"/> before the first call.</summary>
    private Snackbar? _snackbar;

    /// <inheritdoc />
    public TimeSpan DefaultTimeOut { get; set; } = TimeSpan.FromSeconds(DefaultTimeoutSeconds);

    /// <inheritdoc />
    public void SetSnackbarPresenter(SnackbarPresenter contentPresenter) => _presenter = contentPresenter;

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">No snackbar presenter has been set.</exception>
    public SnackbarPresenter GetSnackbarPresenter() =>
        _presenter ?? throw new InvalidOperationException("The SnackbarPresenter has not been set.");

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException">No snackbar presenter has been set.</exception>
    /// <remarks>
    /// The service reuses one snackbar and shows it at once, ahead of any queue. A zero <paramref name="timeout"/> uses <see cref="DefaultTimeOut"/>.
    /// </remarks>
    public void Show(
        string title,
        string message,
        ControlAppearance appearance,
        IconElement? icon,
        TimeSpan timeout)
    {
        if (_presenter is null)
        {
            throw new ArgumentNullException("The SnackbarPresenter didn't set previously.");
        }

        _snackbar ??= new Snackbar(_presenter);

        _snackbar.Title = title;
        _snackbar.Content = message;
        _snackbar.Appearance = appearance;
        _snackbar.Icon = icon;
        _snackbar.Timeout = timeout.TotalSeconds == 0 ? DefaultTimeOut : timeout;

        _snackbar.Show(true);
    }
}

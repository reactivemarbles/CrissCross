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

/// <summary>Shows brief messages in a configured <see cref="SnackbarPresenter"/>.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class SnackbarService : ISnackbarService
{
    /// <summary>Provides the default snackbar timeout in seconds.</summary>
    private const double DefaultTimeoutSeconds = 5D;

    /// <summary>Holds the presenter used to create the snackbar.</summary>
    private SnackbarPresenter? _presenter;

    /// <summary>Holds the snackbar reused for subsequent messages.</summary>
    private Snackbar? _snackbar;

#if CRISSCROSS_WINUI
    /// <summary>The presenter that the reused snackbar belongs to.</summary>
    private SnackbarPresenter? _snackbarPresenter;
#endif

    /// <inheritdoc />
    public TimeSpan DefaultTimeOut { get; set; } = TimeSpan.FromSeconds(DefaultTimeoutSeconds);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    public void SetSnackbarPresenter(SnackbarPresenter contentPresenter) => _presenter = contentPresenter;

    /// <inheritdoc />
    public SnackbarPresenter GetSnackbarPresenter() =>
        _presenter ?? throw new InvalidOperationException("The SnackbarPresenter was not set previously.");

    /// <inheritdoc />
    public void Show(string title, string message, ControlAppearance appearance, IconElement? icon, TimeSpan timeout)
    {
#if CRISSCROSS_WINUI
        var presenter = GetSnackbarPresenter();
        if (_snackbar is null || !ReferenceEquals(_snackbarPresenter, presenter))
        {
            _snackbar = new(presenter);
            _snackbarPresenter = presenter;
        }

        _snackbar.SetValue(Snackbar.TitleProperty, title);
        _snackbar.SetValue(Microsoft.UI.Xaml.Controls.ContentControl.ContentProperty, message);
        _snackbar.SetValue(Snackbar.AppearanceProperty, appearance);
        _snackbar.SetValue(Snackbar.IconProperty, icon);
        _snackbar.SetValue(Snackbar.TimeoutProperty, timeout == TimeSpan.Zero ? DefaultTimeOut : timeout);
#else
        var presenter =
            _presenter ?? throw new InvalidOperationException("The SnackbarPresenter was not set previously.");

        _snackbar ??= new Snackbar(presenter);

        _snackbar.SetCurrentValue(Snackbar.TitleProperty, title);
        _snackbar.SetCurrentValue(System.Windows.Controls.ContentControl.ContentProperty, message);
        _snackbar.SetCurrentValue(Snackbar.AppearanceProperty, appearance);
        _snackbar.SetCurrentValue(Snackbar.IconProperty, icon);
        _snackbar.SetCurrentValue(Snackbar.TimeoutProperty, timeout.TotalSeconds == 0 ? DefaultTimeOut : timeout);
#endif

        _snackbar.Show(true);
    }
}

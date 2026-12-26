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

/// <summary>Displays brief messages through the application's shared snackbar presenter.</summary>
public interface ISnackbarService
{
    /// <summary>Gets or sets how long a snackbar stays visible when no custom timeout applies.</summary>
    /// <value>The default duration. <see cref="SnackbarService"/> starts with five seconds.</value>
    TimeSpan DefaultTimeOut { get; set; }

    /// <summary>Sets the presenter where the service displays snackbar messages.</summary>
    /// <param name="contentPresenter">The snackbar presenter in the application's visual tree.</param>
    void SetSnackbarPresenter(SnackbarPresenter contentPresenter);

    /// <summary>Gets the presenter currently configured for snackbar messages.</summary>
    /// <returns>The presenter that hosts the snackbar, not the snackbar itself.</returns>
    SnackbarPresenter GetSnackbarPresenter();

    /// <summary>Shows a snackbar message, replacing any message already visible.</summary>
    /// <param name="title">The heading above the message.</param>
    /// <param name="message">The text shown in the snackbar body.</param>
    /// <param name="appearance">The visual style for the message.</param>
    /// <param name="icon">The icon to show beside the text, or <see langword="null"/> for no icon.</param>
    /// <param name="timeout">How long the message stays visible. Pass zero to use the default duration.</param>
    /// <remarks>If a snackbar is visible, the service hides it before presenting the new message.</remarks>
    void Show(string title, string message, ControlAppearance appearance, IconElement? icon, TimeSpan timeout);
}

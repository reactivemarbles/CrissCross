// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if CRISSCROSS_WINUI
using ContentControl = Microsoft.UI.Xaml.Controls.ContentControl;
#else
using System.Windows.Controls;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Extensions;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Builds standard dialogs and shows them through a content dialog service.</summary>
public static class ContentDialogServiceExtensions
{
    /// <summary>Adds shortcuts for common dialogs.</summary>
    /// <param name="dialogService">The service that hosts the dialogs.</param>
    extension(IContentDialogService dialogService)
    {
        /// <summary>Shows an alert with a close button.</summary>
        /// <param name="title">The heading shown above the message.</param>
        /// <param name="message">The text shown in the dialog body.</param>
        /// <param name="closeButtonText">The label for the close button.</param>
        /// <returns>A task whose result indicates how the dialog closed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<ContentDialogResult> ShowAlertAsync(string title, string message, string closeButtonText) =>
            dialogService.ShowAlertAsync(title, message, closeButtonText, CancellationToken.None);

        /// <summary>Shows an alert with a close button and lets the caller request cancellation.</summary>
        /// <param name="title">The heading shown above the message.</param>
        /// <param name="message">The text shown in the dialog body.</param>
        /// <param name="closeButtonText">The label for the close button.</param>
        /// <param name="cancellationToken">The token passed to the service to cancel the dialog.</param>
        /// <returns>A task whose result indicates how the dialog closed.</returns>
        public Task<ContentDialogResult> ShowAlertAsync(
            string title,
            string message,
            string closeButtonText,
            CancellationToken cancellationToken)
        {
            ArgumentExceptionHelper.ThrowIfNull(dialogService);

            var dialog = new ContentDialog();

#if CRISSCROSS_WINUI
            dialog.SetValue(ContentDialog.TitleProperty, title);
            dialog.SetValue(ContentControl.ContentProperty, message);
            dialog.SetValue(ContentDialog.CloseButtonTextProperty, closeButtonText);
#else
            dialog.SetCurrentValue(ContentDialog.TitleProperty, title);
            dialog.SetCurrentValue(ContentControl.ContentProperty, message);
            dialog.SetCurrentValue(ContentDialog.CloseButtonTextProperty, closeButtonText);
#endif

            return dialogService.ShowAsync(dialog, cancellationToken);
        }

        /// <summary>Shows a dialog with the supplied heading, content, and button labels.</summary>
        /// <param name="options">The values to copy to the dialog.</param>
        /// <returns>A task whose result indicates how the dialog closed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<ContentDialogResult> ShowSimpleDialogAsync(SimpleContentDialogCreateOptions options) =>
            dialogService.ShowSimpleDialogAsync(options, CancellationToken.None);

        /// <summary>Shows a configured dialog and lets the caller request cancellation.</summary>
        /// <param name="options">The heading, content, and button labels to copy to the dialog.</param>
        /// <param name="cancellationToken">The token passed to the service to cancel the dialog.</param>
        /// <returns>A task whose result indicates how the dialog closed.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="options"/> or the dialog service is null.</exception>
        public Task<ContentDialogResult> ShowSimpleDialogAsync(
            SimpleContentDialogCreateOptions options,
            CancellationToken cancellationToken)
        {
            ArgumentExceptionHelper.ThrowIfNull(dialogService);

            ArgumentExceptionHelper.ThrowIfNull(options);

            var dialog = new ContentDialog
            {
                Title = options.Title,
                Content = options.Content,
                CloseButtonText = options.CloseButtonText,
                PrimaryButtonText = options.PrimaryButtonText,
                SecondaryButtonText = options.SecondaryButtonText,
            };

            return dialogService.ShowAsync(dialog, cancellationToken);
        }
    }
}

// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Content Dialog Service Extensions.</summary>
public static class ContentDialogServiceExtensions
{
    /// <summary>Provides extension members.</summary>
    /// <param name="dialogService">The dialogService value.</param>
    extension(IContentDialogService dialogService)
    {
        /// <summary>Shows the simple alert-like dialog.</summary>
        /// <param name="title">The title.</param>
        /// <param name="message">The message.</param>
        /// <param name="closeButtonText">The close button text.</param>
        /// <returns>Result of the life cycle of the <see cref="ContentDialog"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<ContentDialogResult> ShowAlertAsync(string title, string message, string closeButtonText) =>
            dialogService.ShowAlertAsync(title, message, closeButtonText, CancellationToken.None);

        /// <summary>Shows an alert asynchronously.</summary>
        /// <param name="title">The title.</param>
        /// <param name="message">The message.</param>
        /// <param name="closeButtonText">The close button text.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>Result of the life cycle of the <see cref="ContentDialog"/>.</returns>
        public Task<ContentDialogResult> ShowAlertAsync(
            string title,
            string message,
            string closeButtonText,
            CancellationToken cancellationToken)
        {
            ThrowHelper.ThrowIfNull(dialogService, nameof(dialogService));

            var dialog = new ContentDialog();

            dialog.SetCurrentValue(ContentDialog.TitleProperty, title);
            dialog.SetCurrentValue(ContentControl.ContentProperty, message);
            dialog.SetCurrentValue(ContentDialog.CloseButtonTextProperty, closeButtonText);

            return dialogService.ShowAsync(dialog, cancellationToken);
        }

        /// <summary>Shows simple dialog.</summary>
        /// <param name="options">Set of parameters of the basic dialog box.</param>
        /// <returns>Result of the life cycle of the <see cref="ContentDialog"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<ContentDialogResult> ShowSimpleDialogAsync(SimpleContentDialogCreateOptions options) =>
            dialogService.ShowSimpleDialogAsync(options, CancellationToken.None);

        /// <summary>Shows a simple dialog asynchronously.</summary>
        /// <param name="options">The dialog options.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>Result of the life cycle of the <see cref="ContentDialog"/>.</returns>
        public Task<ContentDialogResult> ShowSimpleDialogAsync(
            SimpleContentDialogCreateOptions options,
            CancellationToken cancellationToken)
        {
            ThrowHelper.ThrowIfNull(dialogService, nameof(dialogService));

            ThrowHelper.ThrowIfNull(options, nameof(options));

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

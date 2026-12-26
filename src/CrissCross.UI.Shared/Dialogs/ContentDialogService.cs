// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using ContentPresenter = Microsoft.UI.Xaml.Controls.ContentPresenter;
#else
using System.Windows.Controls;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Shows <see cref="ContentDialog"/> instances inside a configured content presenter.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ContentPresenter x:Name="RootContentDialogPresenter" Grid.Row="0" /&gt;
/// </code>
/// <code lang="csharp">
/// IContentDialogService contentDialogService = new ContentDialogService();
/// contentDialogService.SetContentPresenter(RootContentDialogPresenter);
/// await contentDialogService.ShowAsync(
///     new ContentDialog(){
///         Title = "CrissCross Dialog?",
///         Content = "Async Dialog!",
///         PrimaryButtonText = "Save",
///         SecondaryButtonText = "Don't Save",
///         CloseButtonText = "Cancel"
///     },
///     cancellationToken
/// );
/// </code>
/// </example>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ContentDialogService : IContentDialogService
{
#if CRISSCROSS_WINUI
    /// <summary>The error for a service without a presenter.</summary>
    private const string NoPresenterMessage = "Set the ContentPresenter before showing a dialog.";
#endif

    /// <summary>The presenter that hosts dialogs for this service.</summary>
    private ContentPresenter? _contentPresenter;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc/>
    public void SetContentPresenter(ContentPresenter contentPresenter) => _contentPresenter = contentPresenter;

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">A WinUI service has no configured presenter.</exception>
    /// <exception cref="ArgumentNullException">A WPF service has no configured presenter.</exception>
    public ContentPresenter GetContentPresenter() =>
#if CRISSCROSS_WINUI
        _contentPresenter ?? throw new InvalidOperationException(NoPresenterMessage);
#else
        _contentPresenter switch
        {
            null => throw new ArgumentNullException("The ContentPresenter didn't set previously."),
            _ => _contentPresenter,
        };
#endif

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException">The service has no configured presenter or <paramref name="dialog"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The dialog specifies a different presenter from the one configured for this service.</exception>
    public Task<ContentDialogResult> ShowAsync(ContentDialog dialog, CancellationToken cancellationToken)
    {
#if CRISSCROSS_WINUI
        ArgumentExceptionHelper.ThrowIfNull(dialog);

        var presenter = GetContentPresenter();
        dialog.ContentPresenter ??= presenter;
#else
        if (_contentPresenter is null)
        {
            throw new ArgumentNullException("The ContentPresenter didn't set previously.");
        }

        ArgumentExceptionHelper.ThrowIfNull(dialog);

        dialog.ContentPresenter ??= _contentPresenter;

        var presenter = _contentPresenter;
#endif

        if (!ReferenceEquals(dialog.ContentPresenter, presenter))
        {
            throw new InvalidOperationException("The ContentPresenter is not the same as the previously set.");
        }

        return dialog.ShowAsync(cancellationToken);
    }
}

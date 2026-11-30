// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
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
    /// <summary>The presenter that hosts dialogs for this service.</summary>
    private ContentPresenter? _contentPresenter;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc/>
    public void SetContentPresenter(ContentPresenter contentPresenter) => _contentPresenter = contentPresenter;

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException">The service has no configured presenter.</exception>
    public ContentPresenter GetContentPresenter() =>
        _contentPresenter switch
        {
            null => throw new ArgumentNullException("The ContentPresenter didn't set previously."),
            _ => _contentPresenter,
        };

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException">The service has no configured presenter or <paramref name="dialog"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The dialog specifies a different presenter from the one configured for this service.</exception>
    public Task<ContentDialogResult> ShowAsync(ContentDialog dialog, CancellationToken cancellationToken)
    {
        if (_contentPresenter is null)
        {
            throw new ArgumentNullException("The ContentPresenter didn't set previously.");
        }

        ThrowHelper.ThrowIfNull(dialog, nameof(dialog));

        dialog.ContentPresenter ??= _contentPresenter;

        if (!ReferenceEquals(dialog.ContentPresenter, _contentPresenter))
        {
            throw new InvalidOperationException("The ContentPresenter is not the same as the previously set.");
        }

        return dialog.ShowAsync(cancellationToken);
    }
}

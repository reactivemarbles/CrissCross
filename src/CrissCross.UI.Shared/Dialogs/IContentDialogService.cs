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

/// <summary>Shows content dialogs in a presenter supplied by the application.</summary>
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
public interface IContentDialogService
{
    /// <summary>Sets the presenter that hosts dialogs for this service.</summary>
    /// <param name="contentPresenter">The content presenter in the application's visual tree.</param>
    void SetContentPresenter(ContentPresenter contentPresenter);

    /// <summary>Gets the presenter currently configured to host dialogs.</summary>
    /// <returns>The content presenter used to display dialogs.</returns>
    ContentPresenter GetContentPresenter();

    /// <summary>Shows a dialog in the configured presenter.</summary>
    /// <param name="dialog">The dialog to display.</param>
    /// <param name="cancellationToken">The token passed to the dialog to cancel the operation.</param>
    /// <returns>A task whose result indicates how the dialog closed.</returns>
    Task<ContentDialogResult> ShowAsync(ContentDialog dialog, CancellationToken cancellationToken);
}

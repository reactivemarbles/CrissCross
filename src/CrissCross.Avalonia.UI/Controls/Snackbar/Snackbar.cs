// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A snackbar is a short message that tells the user about a task the app has done or will do.</summary>
/// <remarks>
/// A <see cref="SnackbarPresenter"/> displays the snackbar. Create the snackbar with a presenter before you call <see cref="Show()"/>.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("Snackbar: {IsCloseButtonEnabled}")]
public class Snackbar : global::Avalonia.Controls.ContentControl
{
    /// <summary>Identifies the <see cref="IsCloseButtonEnabled"/> styled property. The default is <see langword="true"/>.</summary>
    public static readonly StyledProperty<bool> IsCloseButtonEnabledProperty = AvaloniaProperty.Register<
        Snackbar,
        bool
    >(nameof(IsCloseButtonEnabled), true);

    /// <summary>Identifies the <see cref="IsShown"/> styled property. The default is <see langword="false"/>.</summary>
    public static readonly StyledProperty<bool> IsShownProperty = AvaloniaProperty.Register<Snackbar, bool>(
        nameof(IsShown),
        false);

    /// <summary>Identifies the <see cref="Timeout"/> styled property. The default is 2 seconds.</summary>
    public static readonly StyledProperty<TimeSpan> TimeoutProperty = AvaloniaProperty.Register<Snackbar, TimeSpan>(
        nameof(Timeout),
        TimeSpan.FromSeconds(2));

    /// <summary>Identifies the <see cref="Title"/> styled property. The default is <see langword="null"/>.</summary>
    public static readonly StyledProperty<object?> TitleProperty = AvaloniaProperty.Register<Snackbar, object?>(
        nameof(Title));

    /// <summary>Identifies the <see cref="Icon"/> styled property. The default is <see langword="null"/>.</summary>
    public static readonly StyledProperty<IconElement?> IconProperty = AvaloniaProperty.Register<
        Snackbar,
        IconElement?
    >(nameof(Icon));

    /// <summary>Identifies the <see cref="Appearance"/> styled property. The default is <see cref="ControlAppearance.Secondary"/>.</summary>
    public static readonly StyledProperty<ControlAppearance> AppearanceProperty = AvaloniaProperty.Register<
        Snackbar,
        ControlAppearance
    >(nameof(Appearance), ControlAppearance.Secondary);

    /// <summary>Identifies the <see cref="ContentForeground"/> styled property. The default is <see langword="null"/>.</summary>
    public static readonly StyledProperty<IBrush?> ContentForegroundProperty = AvaloniaProperty.Register<
        Snackbar,
        IBrush?
    >(nameof(ContentForeground));

    /// <summary>The presenter that displays this snackbar, or <see langword="null"/> when none was supplied.</summary>
    private readonly SnackbarPresenter? _presenter;

    /// <summary>Initializes a new instance of the <see cref="Snackbar"/> class. This snackbar has no presenter, so it cannot be shown with <see cref="Show()"/>.</summary>
    public Snackbar() { }

    /// <summary>Initializes a new instance of the <see cref="Snackbar"/> class.</summary>
    /// <param name="presenter">The presenter that displays and hides this snackbar.</param>
    public Snackbar(SnackbarPresenter presenter) => _presenter = presenter;

    /// <summary>Gets or sets a value indicating whether the close button is enabled.</summary>
    public bool IsCloseButtonEnabled
    {
        get => GetValue(IsCloseButtonEnabledProperty);
        set => SetValue(IsCloseButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the snackbar is shown.</summary>
    public bool IsShown
    {
        get => GetValue(IsShownProperty);
        set => SetValue(IsShownProperty, value);
    }

    /// <summary>Gets or sets how long the presenter keeps the snackbar on screen before it hides it. The default is 2 seconds.</summary>
    public TimeSpan Timeout
    {
        get => GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <summary>Gets or sets the title content of the snackbar. <see langword="null"/> means no title is set.</summary>
    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the icon of the snackbar. <see langword="null"/> means no icon is set.</summary>
    public IconElement? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the visual style of the snackbar. The default is <see cref="ControlAppearance.Secondary"/>.</summary>
    public ControlAppearance Appearance
    {
        get => GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Gets or sets the brush for the foreground of the snackbar content.</summary>
    public IBrush? ContentForeground
    {
        get => GetValue(ContentForegroundProperty);
        set => SetValue(ContentForegroundProperty, value);
    }

    /// <summary>Adds the snackbar to the presenter's queue. It appears after any snackbars ahead of it.</summary>
    /// <exception cref="InvalidOperationException">The snackbar was created without a presenter.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Show() => Show(false);

    /// <summary>Shows the snackbar, either at once or through the presenter's queue. This method does not wait for the snackbar to close.</summary>
    /// <param name="immediately"><c>true</c> hides the current snackbar and shows this one at once; <c>false</c> adds this one to the queue.</param>
    /// <exception cref="InvalidOperationException">The snackbar was created without a presenter.</exception>
    public virtual void Show(bool immediately)
    {
        if (_presenter is null)
        {
            throw new InvalidOperationException("SnackbarPresenter is not set.");
        }

        if (immediately)
        {
            _ = _presenter.ImmediatelyDisplayAsync(this);
        }
        else
        {
            _presenter.AddToQueue(this);
        }
    }

    /// <summary>
    /// Hides the snackbar that the presenter is currently showing, which may be a different snackbar from this one.
    /// Nothing happens when this snackbar has no presenter or the presenter shows nothing.
    /// </summary>
    /// <returns>A task that completes when the snackbar is hidden.</returns>
    public virtual async Task HideAsync()
    {
        if (_presenter is null)
        {
            return;
        }

        await _presenter.HideCurrentAsync();
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a short app notification near the bottom of its window.</summary>
[DebuggerDisplay("Snackbar: {Title}")]
public partial class Snackbar : ContentControl, IAppearanceControl, IIconControl
{
    /// <summary>Property for <see cref="IsCloseButtonEnabled"/>.</summary>
    public static readonly DependencyProperty IsCloseButtonEnabledProperty = DependencyProperty.Register(
        nameof(IsCloseButtonEnabled),
        typeof(bool),
        typeof(Snackbar),
        new(true, static (d, _) => ((Snackbar)d).UpdateStates()));

    /// <summary>Property for <see cref="SlideTransform"/>.</summary>
    public static readonly DependencyProperty SlideTransformProperty = DependencyProperty.Register(
        nameof(SlideTransform),
        typeof(TranslateTransform),
        typeof(Snackbar),
        new(null));

    /// <summary>Property for <see cref="IsShown"/>.</summary>
    public static readonly DependencyProperty IsShownProperty = DependencyProperty.Register(
        nameof(IsShown),
        typeof(bool),
        typeof(Snackbar),
        new(false, static (d, e) => ((Snackbar)d).OnIsShownChanged((bool)e.NewValue)));

    /// <summary>Property for <see cref="Timeout"/>.</summary>
    public static readonly DependencyProperty TimeoutProperty = DependencyProperty.Register(
        nameof(Timeout),
        typeof(TimeSpan),
        typeof(Snackbar),
        new(TimeSpan.FromSeconds(2)));

    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(object),
        typeof(Snackbar),
        new(null));

    /// <summary>Property for <see cref="TitleTemplate"/>.</summary>
    public static readonly DependencyProperty TitleTemplateProperty = DependencyProperty.Register(
        nameof(TitleTemplate),
        typeof(DataTemplate),
        typeof(Snackbar),
        new(null));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(Snackbar),
        new(null, static (d, _) => ((Snackbar)d).UpdateStates()));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(ControlAppearance),
        typeof(Snackbar),
        new(ControlAppearance.Secondary, static (d, e) => ((Snackbar)d).GetBrushes().Apply((ControlAppearance)e.NewValue)));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(Snackbar),
        new(null));

    /// <summary>Property for <see cref="ContentForeground"/>.</summary>
    public static readonly DependencyProperty ContentForegroundProperty = DependencyProperty.Register(
        nameof(ContentForeground),
        typeof(Brush),
        typeof(Snackbar),
        new(null));

    /// <summary>The brushes of the appearance.</summary>
    private AppearanceBrushes? _brushes;

    /// <summary>Initializes a new instance of the <see cref="Snackbar" /> class.</summary>
    /// <param name="presenter">The presenter that schedules and displays this notification.</param>
    public Snackbar(SnackbarPresenter presenter)
    {
        ArgumentExceptionHelper.ThrowIfNull(presenter);

        DefaultStyleKey = typeof(Snackbar);
        Presenter = presenter;
        SlideTransform = new();

        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create(Hide));
    }

    /// <summary>Occurs when the snackbar is hidden.</summary>
    public event EventHandler<RoutedEventArgs>? Closed;

    /// <summary>Occurs when the snackbar is shown.</summary>
    public event EventHandler<RoutedEventArgs>? Opened;

    /// <summary>Gets or sets whether the Snackbar close button should be visible.</summary>
    public bool IsCloseButtonEnabled
    {
        get => (bool)GetValue(IsCloseButtonEnabledProperty);
        set => SetValue(IsCloseButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets the transform the template uses for the slide animation.</summary>
    public TranslateTransform SlideTransform
    {
        get => (TranslateTransform)GetValue(SlideTransformProperty);
        set => SetValue(SlideTransformProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the notification is shown.</summary>
    public bool IsShown
    {
        get => (bool)GetValue(IsShownProperty);
        set => SetValue(IsShownProperty, value);
    }

    /// <summary>Gets or sets how long the notification is shown. The default is two seconds.</summary>
    public TimeSpan Timeout
    {
        get => (TimeSpan)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <summary>Gets or sets the title of the <see cref="Snackbar"/>.</summary>
    public object Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the title template of the <see cref="Snackbar"/>.</summary>
    public DataTemplate TitleTemplate
    {
        get => (DataTemplate)GetValue(TitleTemplateProperty);
        set => SetValue(TitleTemplateProperty, value);
    }

    /// <summary>Gets or sets displayed <see cref="IconElement" />.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public IconElement? Icon
    {
        get => (IconElement)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <inheritdoc />
    [Bindable(true)]
    [Category("Appearance")]
    public ControlAppearance Appearance
    {
        get => (ControlAppearance)GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Gets or sets foreground of the <see cref="ContentControl.Content"/>.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public Brush ContentForeground
    {
        get => (Brush)GetValue(ContentForegroundProperty);
        set => SetValue(ContentForegroundProperty, value);
    }

    /// <summary>Gets the command that asks the presenter to hide the current notification.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets the presenter that manages this notification's display and queue position.</summary>
    protected SnackbarPresenter Presenter { get; }

    /// <summary>Adds this notification to the presenter's queue.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public virtual void Show() => Show(false);

    /// <summary>Queues this notification or starts replacing the one on screen.</summary>
    /// <param name="immediately"><c>true</c> to replace the current notification; otherwise, <c>false</c> to queue.</param>
    public virtual void Show(bool immediately)
    {
        if (immediately)
        {
            _ = Presenter.ImmediatelyDisplay(this);
        }
        else
        {
            Presenter.AddToQue(this);
        }
    }

    /// <summary>Adds this notification to the presenter's queue.</summary>
    /// <returns>A task that ends once the notification is queued, not when it is shown.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public virtual Task ShowAsync() => ShowAsync(false);

    /// <summary>Queues the notification or displays it before resuming the queue.</summary>
    /// <param name="immediately"><c>true</c> to replace the current notification; otherwise, <c>false</c> to queue.</param>
    /// <returns>A task that ends after queueing, or after immediate display and subsequent queue processing.</returns>
    public virtual async Task ShowAsync(bool immediately)
    {
        if (immediately)
        {
            await Presenter.ImmediatelyDisplay(this).ConfigureAwait(true);
        }
        else
        {
            Presenter.AddToQue(this);
        }
    }

    /// <summary>Gets the resource key of a brush in an appearance.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <param name="property">The brush property.</param>
    /// <returns>The key, or <see langword="null"/> when the appearance keeps the brush of the style.</returns>
    internal static string? GetBrushKey(ControlAppearance appearance, DependencyProperty property)
    {
        var isBackground = property == BackgroundProperty;
        var isTitle = property == ForegroundProperty;
        if (appearance == ControlAppearance.Secondary || (appearance == ControlAppearance.Transparent && !isBackground))
        {
            return null;
        }

        return appearance switch
        {
            ControlAppearance.Primary when isBackground => "SystemAccentColorSecondaryBrush",
            ControlAppearance.Primary => isTitle ? "TextOnAccentFillColorPrimaryBrush" : "TextOnAccentFillColorSecondaryBrush",
            _ when isBackground => $"SnackBarAppearance{appearance}Background",
            ControlAppearance.Light => isTitle ? "SnackBarAppearanceLightForeground" : "SnackBarAppearanceLightContentForeground",

            // The colored appearances share the light text of the dark appearance.
            _ => isTitle ? "SnackBarAppearanceDarkForeground" : "SnackBarAppearanceDarkContentForeground",
        };
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
        if (!IsShown)
        {
            return;
        }

        _ = VisualStateManager.GoToState(this, "Shown", false);
    }

    /// <summary>Hides the <see cref="Snackbar"/>.</summary>
    protected virtual void Hide() => _ = Presenter.HideCurrent();

    /// <summary>Raises <see cref="Opened"/>.</summary>
    protected virtual void OnOpened() => Opened?.Invoke(this, new());

    /// <summary>Raises <see cref="Closed"/>.</summary>
    protected virtual void OnClosed() => Closed?.Invoke(this, new());

    /// <summary>Gets the brushes of the appearance.</summary>
    /// <returns>The brushes.</returns>
    private AppearanceBrushes GetBrushes() =>
        _brushes ??= new(this, GetBrushKey, BackgroundProperty, ForegroundProperty, ContentForegroundProperty);

    /// <summary>Starts the slide animation and raises the matching event.</summary>
    /// <param name="isShown">Whether the notification is shown.</param>
    private void OnIsShownChanged(bool isShown)
    {
        _ = VisualStateManager.GoToState(this, isShown ? "Shown" : "Hidden", true);
        if (isShown)
        {
            OnOpened();
            return;
        }

        OnClosed();
    }

    /// <summary>Shows or hides the icon and the close button.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, Icon is null ? IconStates.NoIcon : IconStates.IconAndContent, false);
        _ = VisualStateManager.GoToState(this, IsCloseButtonEnabled ? "CloseButtonVisible" : "CloseButtonCollapsed", false);
    }
}

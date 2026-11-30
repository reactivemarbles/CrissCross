// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a short app notification near the bottom of its window.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class Snackbar : ContentControl, IAppearanceControl, IIconControl
{
    /// <summary>Property for <see cref="IsCloseButtonEnabled"/>.</summary>
    public static readonly DependencyProperty IsCloseButtonEnabledProperty = DependencyProperty.Register(
        nameof(IsCloseButtonEnabled),
        typeof(bool),
        typeof(Snackbar),
        new(true));

    /// <summary>Property for <see cref="SlideTransform"/>.</summary>
    public static readonly DependencyProperty SlideTransformProperty = DependencyProperty.Register(
        nameof(SlideTransform),
        typeof(TranslateTransform),
        typeof(Snackbar),
        new(new TranslateTransform()));

    /// <summary>Property for <see cref="IsShown"/>.</summary>
    public static readonly DependencyProperty IsShownProperty = DependencyProperty.Register(
        nameof(IsShown),
        typeof(bool),
        typeof(Snackbar),
        new(false));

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
        new(null, null, IconSourceElementConverter.ConvertToIconElement));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(ControlAppearance),
        typeof(Snackbar),
        new(ControlAppearance.Secondary));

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
        new FrameworkPropertyMetadata(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits));

    /// <summary>Property for <see cref="Opened"/>.</summary>
    public static readonly RoutedEvent OpenedEvent = EventManager.RegisterRoutedEvent(
        nameof(Opened),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(Snackbar));

    /// <summary>Property for <see cref="Closed"/>.</summary>
    public static readonly RoutedEvent ClosedEvent = EventManager.RegisterRoutedEvent(
        nameof(Closed),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(Snackbar));

    /// <summary>Initializes a new instance of the <see cref="Snackbar" /> class.</summary>
    /// <param name="presenter">The presenter that schedules and displays this notification.</param>
    public Snackbar(SnackbarPresenter presenter)
    {
        Presenter = presenter;

        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create(Hide));
    }

    /// <summary>Occurs when the snackbar is about to close.</summary>
    public event EventHandler<RoutedEventArgs> Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    /// <summary>Occurs when the snackbar is about to open.</summary>
    public event EventHandler<RoutedEventArgs> Opened
    {
        add => AddHandler(OpenedEvent, value);
        remove => RemoveHandler(OpenedEvent, value);
    }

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
    /// <remarks>Setting the CLR property raises the matching event. Setting the dependency property directly does not.</remarks>
    public bool IsShown
    {
        get => (bool)GetValue(IsShownProperty);
        set
        {
            SetValue(IsShownProperty, value);

            if (value)
            {
                OnOpened();
            }
            else
            {
                OnClosed();
            }
        }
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

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Adds this notification to the presenter's queue.</summary>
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
    public virtual Task ShowAsync() => ShowAsync(false);

    /// <summary>Queues the notification or displays it before resuming the queue.</summary>
    /// <param name="immediately"><c>true</c> to replace the current notification; otherwise, <c>false</c> to queue.</param>
    /// <returns>A task that ends after queueing, or after immediate display and subsequent queue processing.</returns>
    public virtual async Task ShowAsync(bool immediately)
    {
        if (immediately)
        {
            await Presenter.ImmediatelyDisplay(this);
        }
        else
        {
            Presenter.AddToQue(this);
        }
    }

    /// <summary>Hides the <see cref="Snackbar"/>.</summary>
    protected virtual void Hide() => _ = Presenter.HideCurrent();

    /// <summary>This virtual method is called when Snackbar is opening and it raises the Opened event.</summary>
    protected virtual void OnOpened() => RaiseEvent(new(OpenedEvent, this));

    /// <summary>This virtual method is called when Snackbar is closing and it raises the Closed event.</summary>
    protected virtual void OnClosed() => RaiseEvent(new(ClosedEvent, this));
}

// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a dialog over part of a WPF window without opening a separate window.</summary>
/// <remarks>Give the dialog a content presenter to host it. When the dialog closes, the presenter is cleared rather than restored to its prior content.</remarks>
/// <example>
/// <code lang="xml">
/// &lt;ContentPresenter x:Name="RootContentDialogPresenter" Grid.Row="0" /&gt;
/// </code>
/// <code lang="csharp">
/// var contentDialog = new ContentDialog(RootContentDialogPresenter);
/// contentDialog.SetCurrentValue(ContentDialog.TitleProperty, "Hello World");
/// contentDialog.SetCurrentValue(ContentControl.ContentProperty, "This is a message");
/// contentDialog.SetCurrentValue(ContentDialog.CloseButtonTextProperty, "Close this dialog");
/// await contentDialog.ShowAsync(cancellationToken);
/// </code>
/// <code lang="csharp">
/// using CrissCross.WPF.UI.Extensions;
/// var contentDialogService = new ContentDialogService();
/// contentDialogService.SetContentPresenter(RootContentDialogPresenter);
/// await contentDialogService.ShowSimpleDialogAsync(
///     new SimpleContentDialogCreateOptions
///     {
///         Title = "Save changes?",
///         Content = "Choose what to do with your changes.",
///         PrimaryButtonText = "Save",
///         SecondaryButtonText = "Discard",
///         CloseButtonText = "Cancel"
///     },
///     cancellationToken);
/// </code>
/// </example>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ContentDialog : ContentControl
{
    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(object),
        typeof(ContentDialog),
        new(null));

    /// <summary>Property for <see cref="TitleTemplate"/>.</summary>
    public static readonly DependencyProperty TitleTemplateProperty = DependencyProperty.Register(
        nameof(TitleTemplate),
        typeof(DataTemplate),
        typeof(ContentDialog),
        new(null));

    /// <summary>Property for <see cref="DialogWidth"/>.</summary>
    public static readonly DependencyProperty DialogWidthProperty = DependencyProperty.Register(
        nameof(DialogWidth),
        typeof(double),
        typeof(ContentDialog),
        new(double.PositiveInfinity));

    /// <summary>Property for <see cref="DialogHeight"/>.</summary>
    public static readonly DependencyProperty DialogHeightProperty = DependencyProperty.Register(
        nameof(DialogHeight),
        typeof(double),
        typeof(ContentDialog),
        new(double.PositiveInfinity));

    /// <summary>Property for <see cref="DialogMaxWidth"/>.</summary>
    public static readonly DependencyProperty DialogMaxWidthProperty = DependencyProperty.Register(
        nameof(DialogMaxWidth),
        typeof(double),
        typeof(ContentDialog),
        new(double.PositiveInfinity));

    /// <summary>Property for <see cref="DialogMaxHeight"/>.</summary>
    public static readonly DependencyProperty DialogMaxHeightProperty = DependencyProperty.Register(
        nameof(DialogMaxHeight),
        typeof(double),
        typeof(ContentDialog),
        new(double.PositiveInfinity));

    /// <summary>Property for <see cref="DialogMargin"/>.</summary>
    public static readonly DependencyProperty DialogMarginProperty = DependencyProperty.Register(
        nameof(DialogMargin),
        typeof(Thickness),
        typeof(ContentDialog));

    /// <summary>Property for <see cref="PrimaryButtonText"/>.</summary>
    public static readonly DependencyProperty PrimaryButtonTextProperty = DependencyProperty.Register(
        nameof(PrimaryButtonText),
        typeof(string),
        typeof(ContentDialog),
        new(string.Empty));

    /// <summary>Property for <see cref="SecondaryButtonText"/>.</summary>
    public static readonly DependencyProperty SecondaryButtonTextProperty = DependencyProperty.Register(
        nameof(SecondaryButtonText),
        typeof(string),
        typeof(ContentDialog),
        new(string.Empty));

    /// <summary>Property for <see cref="CloseButtonText"/>.</summary>
    public static readonly DependencyProperty CloseButtonTextProperty = DependencyProperty.Register(
        nameof(CloseButtonText),
        typeof(string),
        typeof(ContentDialog),
        new("Close"));

    /// <summary>Property for <see cref="PrimaryButtonIcon"/>.</summary>
    public static readonly DependencyProperty PrimaryButtonIconProperty = DependencyProperty.Register(
        nameof(PrimaryButtonIcon),
        typeof(IconElement),
        typeof(ContentDialog),
        new(null));

    /// <summary>Property for <see cref="SecondaryButtonIcon"/>.</summary>
    public static readonly DependencyProperty SecondaryButtonIconProperty = DependencyProperty.Register(
        nameof(SecondaryButtonIcon),
        typeof(IconElement),
        typeof(ContentDialog),
        new(null));

    /// <summary>Property for <see cref="CloseButtonIcon"/>.</summary>
    public static readonly DependencyProperty CloseButtonIconProperty = DependencyProperty.Register(
        nameof(CloseButtonIcon),
        typeof(IconElement),
        typeof(ContentDialog),
        new(null));

    /// <summary>Property for <see cref="IsPrimaryButtonEnabled"/>.</summary>
    public static readonly DependencyProperty IsPrimaryButtonEnabledProperty = DependencyProperty.Register(
        nameof(IsPrimaryButtonEnabled),
        typeof(bool),
        typeof(ContentDialog),
        new(true));

    /// <summary>Property for <see cref="IsSecondaryButtonEnabled"/>.</summary>
    public static readonly DependencyProperty IsSecondaryButtonEnabledProperty = DependencyProperty.Register(
        nameof(IsSecondaryButtonEnabled),
        typeof(bool),
        typeof(ContentDialog),
        new(true));

    /// <summary>Property for <see cref="PrimaryButtonAppearance"/>.</summary>
    public static readonly DependencyProperty PrimaryButtonAppearanceProperty = DependencyProperty.Register(
        nameof(PrimaryButtonAppearance),
        typeof(ControlAppearance),
        typeof(ContentDialog),
        new(ControlAppearance.Primary));

    /// <summary>Property for <see cref="SecondaryButtonAppearance"/>.</summary>
    public static readonly DependencyProperty SecondaryButtonAppearanceProperty = DependencyProperty.Register(
        nameof(SecondaryButtonAppearance),
        typeof(ControlAppearance),
        typeof(ContentDialog),
        new(ControlAppearance.Secondary));

    /// <summary>Property for <see cref="CloseButtonAppearance"/>.</summary>
    public static readonly DependencyProperty CloseButtonAppearanceProperty = DependencyProperty.Register(
        nameof(CloseButtonAppearance),
        typeof(ControlAppearance),
        typeof(ContentDialog),
        new(ControlAppearance.Secondary));

    /// <summary>Property for <see cref="DefaultButton"/>.</summary>
    public static readonly DependencyProperty DefaultButtonProperty = DependencyProperty.Register(
        nameof(DefaultButton),
        typeof(ContentDialogButton),
        typeof(ContentDialog),
        new(ContentDialogButton.Primary));

    /// <summary>Property for <see cref="IsFooterVisible"/>.</summary>
    public static readonly DependencyProperty IsFooterVisibleProperty = DependencyProperty.Register(
        nameof(IsFooterVisible),
        typeof(bool),
        typeof(ContentDialog),
        new(true));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(ContentDialog),
        new(null));

    /// <summary>Identifies the <see cref="Opened"/> routed event.</summary>
    public static readonly RoutedEvent OpenedEvent = EventManager.RegisterRoutedEvent(
        nameof(Opened),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(ContentDialog));

    /// <summary>Identifies the <see cref="Closing"/> routed event.</summary>
    public static readonly RoutedEvent ClosingEvent = EventManager.RegisterRoutedEvent(
        nameof(Closing),
        RoutingStrategy.Bubble,
        typeof(EventHandler<ContentDialogClosingEventArgs>),
        typeof(ContentDialog));

    /// <summary>Identifies the <see cref="Closed"/> routed event.</summary>
    public static readonly RoutedEvent ClosedEvent = EventManager.RegisterRoutedEvent(
        nameof(Closed),
        RoutingStrategy.Bubble,
        typeof(EventHandler<ContentDialogClosedEventArgs>),
        typeof(ContentDialog));

    /// <summary>Identifies the <see cref="ButtonClicked"/> routed event.</summary>
    public static readonly RoutedEvent ButtonClickedEvent = EventManager.RegisterRoutedEvent(
        nameof(ButtonClicked),
        RoutingStrategy.Bubble,
        typeof(EventHandler<ContentDialogButtonClickEventArgs>),
        typeof(ContentDialog));

    /// <summary>Initializes a new instance of the <see cref="ContentDialog"/> class.</summary>
    /// <remarks>Set <see cref="ContentPresenter"/> before showing the dialog.</remarks>
    public ContentDialog()
    {
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<ContentDialogButton>(OnButtonClick));

        Loaded += static (sender, _) =>
        {
            ((ContentDialog)sender).OnLoaded();
        };
    }

    /// <summary>Initializes a new instance of the <see cref="ContentDialog"/> class.</summary>
    /// <param name="contentPresenter">The presenter that hosts the dialog. Showing the dialog replaces the presenter's content.</param>
    public ContentDialog(ContentPresenter contentPresenter)
    {
        ContentPresenter = contentPresenter;

        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<ContentDialogButton>(OnButtonClick));

        Loaded += static (sender, _) =>
        {
            ((ContentDialog)sender).OnLoaded();
        };
    }

    /// <summary>Occurs after the dialog loads and requests focus.</summary>
    public event EventHandler<RoutedEventArgs> Opened
    {
        add => AddHandler(OpenedEvent, value);
        remove => RemoveHandler(OpenedEvent, value);
    }

    /// <summary>Occurs when a button or a call to <see cref="Hide()"/> requests that the dialog close.</summary>
    /// <remarks>Set the event's cancel flag to keep the dialog open. Cancellation of the show task does not raise this event.</remarks>
    public event EventHandler<ContentDialogClosingEventArgs> Closing
    {
        add => AddHandler(ClosingEvent, value);
        remove => RemoveHandler(ClosingEvent, value);
    }

    /// <summary>Occurs after the dialog clears its presenter, including when the show task is canceled.</summary>
    public event EventHandler<ContentDialogClosedEventArgs> Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    /// <summary>Occurs when the user activates a dialog button, before the dialog requests to close.</summary>
    public event EventHandler<ContentDialogButtonClickEventArgs> ButtonClicked
    {
        add => AddHandler(ButtonClickedEvent, value);
        remove => RemoveHandler(ButtonClickedEvent, value);
    }

    /// <summary>Gets or sets the content shown in the dialog header.</summary>
    /// <value>The title content, or null to leave it unset.</value>
    public object Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the template that renders the title content.</summary>
    /// <value>The title template, or null to use normal WPF content presentation.</value>
    public DataTemplate TitleTemplate
    {
        get => (DataTemplate)GetValue(TitleTemplateProperty);
        set => SetValue(TitleTemplateProperty, value);
    }

    /// <summary>Gets or sets the width that the default template uses for the dialog body.</summary>
    /// <value>The width in device-independent units. Layout calculates this width when it measures the dialog.</value>
    public double DialogWidth
    {
        get => (double)GetValue(DialogWidthProperty);
        set => SetValue(DialogWidthProperty, value);
    }

    /// <summary>Gets or sets the height that the default template uses for the dialog body.</summary>
    /// <value>The height in device-independent units. Layout calculates this height when it measures the dialog.</value>
    public double DialogHeight
    {
        get => (double)GetValue(DialogHeightProperty);
        set => SetValue(DialogHeightProperty, value);
    }

    /// <summary>Gets or sets the width limit used when laying out the dialog.</summary>
    /// <value>The limit in device-independent units, or positive infinity for no limit.</value>
    public double DialogMaxWidth
    {
        get => (double)GetValue(DialogMaxWidthProperty);
        set => SetValue(DialogMaxWidthProperty, value);
    }

    /// <summary>Gets or sets the height limit used when laying out the dialog.</summary>
    /// <value>The limit in device-independent units, or positive infinity for no limit.</value>
    public double DialogMaxHeight
    {
        get => (double)GetValue(DialogMaxHeightProperty);
        set => SetValue(DialogMaxHeightProperty, value);
    }

    /// <summary>Gets or sets the space around the dialog.</summary>
    /// <value>The margin on each side in device-independent units.</value>
    public Thickness DialogMargin
    {
        get => (Thickness)GetValue(DialogMarginProperty);
        set => SetValue(DialogMarginProperty, value);
    }

    /// <summary>Gets or sets the text to display on the primary button.</summary>
    /// <value>The label. An empty string hides the button in the default template.</value>
    public string PrimaryButtonText
    {
        get => (string)GetValue(PrimaryButtonTextProperty);
        set => SetValue(PrimaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text to display on the secondary button.</summary>
    /// <value>The label. An empty string hides the button in the default template.</value>
    public string SecondaryButtonText
    {
        get => (string)GetValue(SecondaryButtonTextProperty);
        set => SetValue(SecondaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text to display on the close button.</summary>
    /// <value>The label. The default is <c>Close</c>.</value>
    public string CloseButtonText
    {
        get => (string)GetValue(CloseButtonTextProperty);
        set => SetValue(CloseButtonTextProperty, value);
    }

    /// <summary>Gets or sets the icon on the primary button, or null for no icon.</summary>
    public IconElement? PrimaryButtonIcon
    {
        get => (IconElement)GetValue(PrimaryButtonIconProperty);
        set => SetValue(PrimaryButtonIconProperty, value);
    }

    /// <summary>Gets or sets the icon on the secondary button, or null for no icon.</summary>
    public IconElement? SecondaryButtonIcon
    {
        get => (IconElement)GetValue(SecondaryButtonIconProperty);
        set => SetValue(SecondaryButtonIconProperty, value);
    }

    /// <summary>Gets or sets the icon on the close button, or null for no icon.</summary>
    public IconElement? CloseButtonIcon
    {
        get => (IconElement)GetValue(CloseButtonIconProperty);
        set => SetValue(CloseButtonIconProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can activate the primary button.</summary>
    /// <value>True to enable the button. The default is true.</value>
    public bool IsPrimaryButtonEnabled
    {
        get => (bool)GetValue(IsPrimaryButtonEnabledProperty);
        set => SetValue(IsPrimaryButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can activate the secondary button.</summary>
    /// <value>True to enable the button. The default is true.</value>
    public bool IsSecondaryButtonEnabled
    {
        get => (bool)GetValue(IsSecondaryButtonEnabledProperty);
        set => SetValue(IsSecondaryButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets the theme appearance of the primary button.</summary>
    /// <value>The appearance. The default is <see cref="ControlAppearance.Primary"/>.</value>
    public ControlAppearance PrimaryButtonAppearance
    {
        get => (ControlAppearance)GetValue(PrimaryButtonAppearanceProperty);
        set => SetValue(PrimaryButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets the theme appearance of the secondary button.</summary>
    /// <value>The appearance. The default is <see cref="ControlAppearance.Secondary"/>.</value>
    public ControlAppearance SecondaryButtonAppearance
    {
        get => (ControlAppearance)GetValue(SecondaryButtonAppearanceProperty);
        set => SetValue(SecondaryButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets the theme appearance of the close button.</summary>
    /// <value>The appearance. The default is <see cref="ControlAppearance.Secondary"/>.</value>
    public ControlAppearance CloseButtonAppearance
    {
        get => (ControlAppearance)GetValue(CloseButtonAppearanceProperty);
        set => SetValue(CloseButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets which button acts as the default action when the user presses Enter.</summary>
    /// <value>The default action. It starts as <see cref="ContentDialogButton.Primary"/>.</value>
    public ContentDialogButton DefaultButton
    {
        get => (ContentDialogButton)GetValue(DefaultButtonProperty);
        set => SetValue(DefaultButtonProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to display the dialog footer and its buttons.</summary>
    /// <value>True to show the footer. The default is true.</value>
    public bool IsFooterVisible
    {
        get => (bool)GetValue(IsFooterVisibleProperty);
        set => SetValue(IsFooterVisibleProperty, value);
    }

    /// <summary>Gets the command the template uses to report which dialog button the user activates.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets or sets the presenter where the dialog appears.</summary>
    /// <value>The host for the dialog, or null when no presenter has been assigned.</value>
    public ContentPresenter? ContentPresenter { get; set; }

    /// <summary>Gets or sets the completion source for the current show operation.</summary>
    protected TaskCompletionSource<ContentDialogResult>? Tcs { get; set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Shows the dialog until a close request succeeds.</summary>
    /// <returns>A task that supplies the result of the successful close request.</returns>
    /// <exception cref="InvalidOperationException">The dialog has no presenter.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<ContentDialogResult> ShowAsync() => ShowAsync(CancellationToken.None);

    /// <summary>Shows the dialog until a close request succeeds or the caller cancels it.</summary>
    /// <param name="cancellationToken">Cancels the wait and clears the dialog from the presenter.</param>
    /// <returns>A task that supplies the result of the successful close request.</returns>
    /// <exception cref="InvalidOperationException">The dialog has no presenter.</exception>
    /// <exception cref="OperationCanceledException">The caller cancels the operation. The dialog reports a closed result of none to event handlers.</exception>
    public async Task<ContentDialogResult> ShowAsync(CancellationToken cancellationToken)
    {
        if (ContentPresenter is null)
        {
            throw new InvalidOperationException("ContentPresenter is not set");
        }

        Tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
        var tokenRegistration = cancellationToken.UnsafeRegister(
            o => Tcs.TrySetCanceled((CancellationToken)o!),
            cancellationToken);

        var result = ContentDialogResult.None;

        try
        {
            ContentPresenter.Content = this;
            result = await Tcs.Task;

            return result;
        }
        finally
        {
#if NET6_0_OR_GREATER
            await tokenRegistration.DisposeAsync();
#else
            tokenRegistration.Dispose();
#endif
            ContentPresenter.Content = null;
            OnClosed(result);
        }
    }

    /// <summary>Requests to close the dialog with no button result.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Hide() => Hide(ContentDialogResult.None);

    /// <summary>Requests to close the dialog. A closing event handler can keep it open.</summary>
    /// <param name="result">The result to return to the caller if the request succeeds.</param>
    public virtual void Hide(ContentDialogResult result)
    {
        var closingEventArgs = new ContentDialogClosingEventArgs(ClosingEvent, this) { Result = result };

        RaiseEvent(closingEventArgs);

        if (closingEventArgs.Cancel)
        {
            return;
        }

        Tcs?.TrySetResult(result);
    }

    /// <summary>Raises the closed event after removing the dialog from its presenter.</summary>
    /// <param name="result">The close outcome, or none if the show operation was canceled.</param>
    protected virtual void OnClosed(ContentDialogResult result)
    {
        var closedEventArgs = new ContentDialogClosedEventArgs(ClosedEvent, this) { Result = result };

        RaiseEvent(closedEventArgs);
    }

    /// <summary>Reports the button click. It then requests to close with the corresponding result.</summary>
    /// <param name="button">The button activated by the user. Close maps to a result of none.</param>
    protected virtual void OnButtonClick(ContentDialogButton button)
    {
        var buttonClickEventArgs = new ContentDialogButtonClickEventArgs(ButtonClickedEvent, this) { Button = button };

        RaiseEvent(buttonClickEventArgs);

        var result = button switch
        {
            ContentDialogButton.Primary => ContentDialogResult.Primary,
            ContentDialogButton.Secondary => ContentDialogResult.Secondary,
            _ => ContentDialogResult.None,
        };

        Hide(result);
    }

    /// <summary>Measures the dialog's template and fits its body within the layout limits.</summary>
    /// <param name="constraint">The available width and height in device-independent units.</param>
    /// <returns>The size requested by the template root before applying the dialog's size limits.</returns>
    protected override Size MeasureOverride(Size constraint)
    {
        var rootElement = (UIElement)GetVisualChild(0)!;

        rootElement.Measure(constraint);
        var desiredSize = rootElement.DesiredSize;

        var newSize = GetNewDialogSize(desiredSize);

        DialogHeight = newSize.Height;
        DialogWidth = newSize.Width;

        ResizeWidth(rootElement);
        ResizeHeight(rootElement);

        return desiredSize;
    }

    /// <summary>Requests keyboard focus and raises the opened event when the dialog loads.</summary>
    protected virtual void OnLoaded()
    {
        _ = Focus();

        RaiseEvent(new(OpenedEvent));
    }

    /// <summary>Subtracts the outside margin from the measured size and adds the inside padding.</summary>
    /// <param name="desiredSize">The size requested by the template root.</param>
    /// <returns>The adjusted width and height of the dialog body.</returns>
    private Size GetNewDialogSize(Size desiredSize)
    {
        var paddingWidth = Padding.Left + Padding.Right;
        var paddingHeight = Padding.Top + Padding.Bottom;

        var marginHeight = DialogMargin.Bottom + DialogMargin.Top;

        var width = desiredSize.Width - (DialogMargin.Left + DialogMargin.Right) + paddingWidth;
        var height = desiredSize.Height - marginHeight + paddingHeight;

        return new(width, height);
    }

    /// <summary>Limits the width and updates the height to match the content after it reflows.</summary>
    /// <param name="element">The template root to lay out at the new width.</param>
    private void ResizeWidth(UIElement element)
    {
        if (DialogWidth <= DialogMaxWidth)
        {
            return;
        }

        DialogWidth = DialogMaxWidth;
        element.UpdateLayout();

        DialogHeight = element.DesiredSize.Height;

        if (DialogHeight <= DialogMaxHeight)
        {
            return;
        }

        DialogMaxHeight = DialogHeight;
    }

    /// <summary>Limits the height and updates the width to match the content after it reflows.</summary>
    /// <param name="element">The template root to lay out at the new height.</param>
    private void ResizeHeight(UIElement element)
    {
        if (DialogHeight <= DialogMaxHeight)
        {
            return;
        }

        DialogHeight = DialogMaxHeight;
        element.UpdateLayout();

        DialogWidth = element.DesiredSize.Width;

        if (DialogWidth <= DialogMaxWidth)
        {
            return;
        }

        DialogMaxWidth = DialogWidth;
    }
}

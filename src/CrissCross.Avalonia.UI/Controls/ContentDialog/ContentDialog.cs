// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A dialog that appears inside the application window, over the application's own content.</summary>
/// <remarks>
/// Set <see cref="ContentPresenter"/> to the element that will host the dialog, then call <c>ShowAsync</c>.
/// The returned task completes when the dialog is hidden with a result.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("ContentDialog: {Title}")]
public class ContentDialog : ContentControl
{
    /// <summary>Identifies the <see cref="Title"/> styled property.</summary>
    public static readonly StyledProperty<object?> TitleProperty = AvaloniaProperty.Register<ContentDialog, object?>(
        nameof(Title));

    /// <summary>Identifies the <see cref="TitleTemplate"/> styled property.</summary>
    public static readonly StyledProperty<IDataTemplate?> TitleTemplateProperty = AvaloniaProperty.Register<
        ContentDialog,
        IDataTemplate?
    >(nameof(TitleTemplate));

    /// <summary>Identifies the <see cref="PrimaryButtonText"/> styled property.</summary>
    public static readonly StyledProperty<string> PrimaryButtonTextProperty = AvaloniaProperty.Register<
        ContentDialog,
        string
    >(nameof(PrimaryButtonText), string.Empty);

    /// <summary>Identifies the <see cref="SecondaryButtonText"/> styled property.</summary>
    public static readonly StyledProperty<string> SecondaryButtonTextProperty = AvaloniaProperty.Register<
        ContentDialog,
        string
    >(nameof(SecondaryButtonText), string.Empty);

    /// <summary>Identifies the <see cref="CloseButtonText"/> styled property.</summary>
    public static readonly StyledProperty<string> CloseButtonTextProperty = AvaloniaProperty.Register<
        ContentDialog,
        string
    >(nameof(CloseButtonText), "Close");

    /// <summary>Identifies the <see cref="PrimaryButtonCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> PrimaryButtonCommandProperty = AvaloniaProperty.Register<
        ContentDialog,
        ICommand?
    >(nameof(PrimaryButtonCommand));

    /// <summary>Identifies the <see cref="SecondaryButtonCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> SecondaryButtonCommandProperty = AvaloniaProperty.Register<
        ContentDialog,
        ICommand?
    >(nameof(SecondaryButtonCommand));

    /// <summary>Identifies the <see cref="CloseButtonCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> CloseButtonCommandProperty = AvaloniaProperty.Register<
        ContentDialog,
        ICommand?
    >(nameof(CloseButtonCommand));

    /// <summary>Identifies the <see cref="IsPrimaryButtonEnabled"/> styled property.</summary>
    public static readonly StyledProperty<bool> IsPrimaryButtonEnabledProperty = AvaloniaProperty.Register<
        ContentDialog,
        bool
    >(nameof(IsPrimaryButtonEnabled), true);

    /// <summary>Identifies the <see cref="IsSecondaryButtonEnabled"/> styled property.</summary>
    public static readonly StyledProperty<bool> IsSecondaryButtonEnabledProperty = AvaloniaProperty.Register<
        ContentDialog,
        bool
    >(nameof(IsSecondaryButtonEnabled), true);

    /// <summary>Identifies the <see cref="DefaultButton"/> styled property.</summary>
    public static readonly StyledProperty<ContentDialogButton> DefaultButtonProperty = AvaloniaProperty.Register<
        ContentDialog,
        ContentDialogButton
    >(nameof(DefaultButton), ContentDialogButton.Primary);

    /// <summary>Identifies the <see cref="PrimaryButtonAppearance"/> styled property.</summary>
    public static readonly StyledProperty<ControlAppearance> PrimaryButtonAppearanceProperty =
        AvaloniaProperty.Register<ContentDialog, ControlAppearance>(
            nameof(PrimaryButtonAppearance),
            ControlAppearance.Primary);

    /// <summary>Identifies the <see cref="SecondaryButtonAppearance"/> styled property.</summary>
    public static readonly StyledProperty<ControlAppearance> SecondaryButtonAppearanceProperty =
        AvaloniaProperty.Register<ContentDialog, ControlAppearance>(
            nameof(SecondaryButtonAppearance),
            ControlAppearance.Secondary);

    /// <summary>Identifies the <see cref="CloseButtonAppearance"/> styled property.</summary>
    public static readonly StyledProperty<ControlAppearance> CloseButtonAppearanceProperty = AvaloniaProperty.Register<
        ContentDialog,
        ControlAppearance
    >(nameof(CloseButtonAppearance), ControlAppearance.Secondary);

    /// <summary>Identifies the <see cref="DialogWidth"/> styled property.</summary>
    public static readonly StyledProperty<double> DialogWidthProperty = AvaloniaProperty.Register<
        ContentDialog,
        double
    >(nameof(DialogWidth), double.PositiveInfinity);

    /// <summary>Identifies the <see cref="DialogHeight"/> styled property.</summary>
    public static readonly StyledProperty<double> DialogHeightProperty = AvaloniaProperty.Register<
        ContentDialog,
        double
    >(nameof(DialogHeight), double.PositiveInfinity);

    /// <summary>Identifies the <see cref="DialogMaxWidth"/> styled property.</summary>
    public static readonly StyledProperty<double> DialogMaxWidthProperty = AvaloniaProperty.Register<
        ContentDialog,
        double
    >(nameof(DialogMaxWidth), double.PositiveInfinity);

    /// <summary>Identifies the <see cref="DialogMaxHeight"/> styled property.</summary>
    public static readonly StyledProperty<double> DialogMaxHeightProperty = AvaloniaProperty.Register<
        ContentDialog,
        double
    >(nameof(DialogMaxHeight), double.PositiveInfinity);

    /// <summary>Identifies the <see cref="DialogMargin"/> styled property.</summary>
    public static readonly StyledProperty<Thickness> DialogMarginProperty = AvaloniaProperty.Register<
        ContentDialog,
        Thickness
    >(nameof(DialogMargin), default);

    /// <summary>Identifies the <see cref="IsFooterVisible"/> styled property.</summary>
    public static readonly StyledProperty<bool> IsFooterVisibleProperty = AvaloniaProperty.Register<
        ContentDialog,
        bool
    >(nameof(IsFooterVisible), true);

    /// <summary>Identifies the <see cref="Opened"/> routed event, which bubbles up the element tree.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> OpenedEvent = RoutedEvent.Register<
        ContentDialog,
        RoutedEventArgs
    >(nameof(Opened), RoutingStrategies.Bubble);

    /// <summary>Identifies the <see cref="Closing"/> routed event, which bubbles up the element tree.</summary>
    public static readonly RoutedEvent<ContentDialogClosingEventArgs> ClosingEvent = RoutedEvent.Register<
        ContentDialog,
        ContentDialogClosingEventArgs
    >(nameof(Closing), RoutingStrategies.Bubble);

    /// <summary>Identifies the <see cref="Closed"/> routed event, which bubbles up the element tree.</summary>
    public static readonly RoutedEvent<ContentDialogClosedEventArgs> ClosedEvent = RoutedEvent.Register<
        ContentDialog,
        ContentDialogClosedEventArgs
    >(nameof(Closed), RoutingStrategies.Bubble);

    /// <summary>Identifies the <see cref="ButtonClicked"/> routed event, which bubbles up the element tree.</summary>
    public static readonly RoutedEvent<ContentDialogButtonClickEventArgs> ButtonClickedEvent = RoutedEvent.Register<
        ContentDialog,
        ContentDialogButtonClickEventArgs
    >(nameof(ButtonClicked), RoutingStrategies.Bubble);

    /// <summary>Completes the task returned by <c>ShowAsync</c> with the dialog result.</summary>
    private TaskCompletionSource<ContentDialogResult>? _tcs;

    /// <summary>Initializes a new instance of the <see cref="ContentDialog"/> class.</summary>
    public ContentDialog() => AddHandler(global::Avalonia.Controls.Button.ClickEvent, OnTemplateButtonClick);

    /// <summary>Occurs when <c>ShowAsync</c> has placed the dialog in the <see cref="ContentPresenter"/>.</summary>
    public event EventHandler<RoutedEventArgs>? Opened
    {
        add => AddHandler(OpenedEvent, value);
        remove => RemoveHandler(OpenedEvent, value);
    }

    /// <summary>Occurs after the dialog starts to close, but before it is closed. A handler can set <see cref="ContentDialogClosingEventArgs.Cancel"/> to keep the dialog open.</summary>
    public event EventHandler<ContentDialogClosingEventArgs>? Closing
    {
        add => AddHandler(ClosingEvent, value);
        remove => RemoveHandler(ClosingEvent, value);
    }

    /// <summary>Occurs after the dialog is closed.</summary>
    public event EventHandler<ContentDialogClosedEventArgs>? Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    /// <summary>Occurs after a button is clicked.</summary>
    public event EventHandler<ContentDialogButtonClickEventArgs>? ButtonClicked
    {
        add => AddHandler(ButtonClickedEvent, value);
        remove => RemoveHandler(ButtonClickedEvent, value);
    }

    /// <summary>Gets or sets the title of the dialog. This can be text or any other object. The default is null.</summary>
    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the data template used to display the <see cref="Title"/>. The default is null.</summary>
    public IDataTemplate? TitleTemplate
    {
        get => GetValue(TitleTemplateProperty);
        set => SetValue(TitleTemplateProperty, value);
    }

    /// <summary>Gets or sets the text to display on the primary button. The default is an empty string.</summary>
    public string PrimaryButtonText
    {
        get => GetValue(PrimaryButtonTextProperty);
        set => SetValue(PrimaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text to display on the secondary button. The default is an empty string.</summary>
    public string SecondaryButtonText
    {
        get => GetValue(SecondaryButtonTextProperty);
        set => SetValue(SecondaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text to display on the close button. The default is "Close".</summary>
    public string CloseButtonText
    {
        get => GetValue(CloseButtonTextProperty);
        set => SetValue(CloseButtonTextProperty, value);
    }

    /// <summary>Gets or sets the command for the primary button. The default is null. The code in this class does not run the command.</summary>
    public ICommand? PrimaryButtonCommand
    {
        get => GetValue(PrimaryButtonCommandProperty);
        set => SetValue(PrimaryButtonCommandProperty, value);
    }

    /// <summary>Gets or sets the command for the secondary button. The default is null. The code in this class does not run the command.</summary>
    public ICommand? SecondaryButtonCommand
    {
        get => GetValue(SecondaryButtonCommandProperty);
        set => SetValue(SecondaryButtonCommandProperty, value);
    }

    /// <summary>Gets or sets the command for the close button. The default is null. The code in this class does not run the command.</summary>
    public ICommand? CloseButtonCommand
    {
        get => GetValue(CloseButtonCommandProperty);
        set => SetValue(CloseButtonCommandProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the primary button is enabled. The default is true.</summary>
    public bool IsPrimaryButtonEnabled
    {
        get => GetValue(IsPrimaryButtonEnabledProperty);
        set => SetValue(IsPrimaryButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the secondary button is enabled. The default is true.</summary>
    public bool IsSecondaryButtonEnabled
    {
        get => GetValue(IsSecondaryButtonEnabledProperty);
        set => SetValue(IsSecondaryButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets which button on the dialog is the default action. The default is <see cref="ContentDialogButton.Primary"/>.</summary>
    public ContentDialogButton DefaultButton
    {
        get => GetValue(DefaultButtonProperty);
        set => SetValue(DefaultButtonProperty, value);
    }

    /// <summary>Gets or sets the visual style of the primary button. The default is <see cref="ControlAppearance.Primary"/>.</summary>
    public ControlAppearance PrimaryButtonAppearance
    {
        get => GetValue(PrimaryButtonAppearanceProperty);
        set => SetValue(PrimaryButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets the visual style of the secondary button. The default is <see cref="ControlAppearance.Secondary"/>.</summary>
    public ControlAppearance SecondaryButtonAppearance
    {
        get => GetValue(SecondaryButtonAppearanceProperty);
        set => SetValue(SecondaryButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets the visual style of the close button. The default is <see cref="ControlAppearance.Secondary"/>.</summary>
    public ControlAppearance CloseButtonAppearance
    {
        get => GetValue(CloseButtonAppearanceProperty);
        set => SetValue(CloseButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets the width of the dialog, in device-independent pixels. The default is positive infinity.</summary>
    public double DialogWidth
    {
        get => GetValue(DialogWidthProperty);
        set => SetValue(DialogWidthProperty, value);
    }

    /// <summary>Gets or sets the height of the dialog, in device-independent pixels. The default is positive infinity.</summary>
    public double DialogHeight
    {
        get => GetValue(DialogHeightProperty);
        set => SetValue(DialogHeightProperty, value);
    }

    /// <summary>Gets or sets the largest width of the dialog, in device-independent pixels. The default is positive infinity, which means no limit.</summary>
    public double DialogMaxWidth
    {
        get => GetValue(DialogMaxWidthProperty);
        set => SetValue(DialogMaxWidthProperty, value);
    }

    /// <summary>Gets or sets the largest height of the dialog, in device-independent pixels. The default is positive infinity, which means no limit.</summary>
    public double DialogMaxHeight
    {
        get => GetValue(DialogMaxHeightProperty);
        set => SetValue(DialogMaxHeightProperty, value);
    }

    /// <summary>Gets or sets the space around the outside of the dialog. The default is zero on all sides.</summary>
    public Thickness DialogMargin
    {
        get => GetValue(DialogMarginProperty);
        set => SetValue(DialogMarginProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the footer of the dialog is visible. The default is true.</summary>
    public bool IsFooterVisible
    {
        get => GetValue(IsFooterVisibleProperty);
        set => SetValue(IsFooterVisibleProperty, value);
    }

    /// <summary>Gets or sets the content presenter that hosts the dialog while it is shown. You must set this before calling <c>ShowAsync</c>.</summary>
    public ContentPresenter? ContentPresenter { get; set; }

    /// <summary>Shows the dialog in the <see cref="ContentPresenter"/> and waits for it to be hidden.</summary>
    /// <returns>A task that gives the result the dialog was hidden with.</returns>
    /// <exception cref="InvalidOperationException"><see cref="ContentPresenter"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<ContentDialogResult> ShowAsync() => ShowAsync(CancellationToken.None);

    /// <summary>
    /// Shows the dialog in the <see cref="ContentPresenter"/> and waits for it to be hidden.
    /// When the wait ends, the method clears the content of the presenter and calls <see cref="OnClosed"/>.
    /// </summary>
    /// <param name="cancellationToken">A token that cancels the wait. Cancelling also removes the dialog from the presenter.</param>
    /// <returns>A task that gives the result the dialog was hidden with.</returns>
    /// <exception cref="InvalidOperationException"><see cref="ContentPresenter"/> is null, or the dialog is already shown.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> is cancelled before the dialog is hidden.</exception>
    public async Task<ContentDialogResult> ShowAsync(CancellationToken cancellationToken)
    {
        var presenter = ContentPresenter ?? throw new InvalidOperationException("ContentPresenter is not set");
        if (_tcs is not null)
        {
            throw new InvalidOperationException("The dialog is already shown.");
        }

        cancellationToken.ThrowIfCancellationRequested();

        var completion = new TaskCompletionSource<ContentDialogResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        _tcs = completion;
        var tokenRegistration = cancellationToken.UnsafeRegister(
            o => completion.TrySetCanceled((CancellationToken)o!),
            cancellationToken);

        var result = ContentDialogResult.None;

        try
        {
            presenter.Content = this;
            RaiseEvent(new(OpenedEvent));
            result = await completion.Task;
            return result;
        }
        finally
        {
            await tokenRegistration.DisposeAsync();
            _tcs = null;
            presenter.Content = null;
            OnClosed(result);
        }
    }

    /// <summary>Asks the dialog to hide with the result <see cref="ContentDialogResult.None"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Hide() => Hide(ContentDialogResult.None);

    /// <summary>
    /// Asks the dialog to hide with the given result. The method raises <see cref="Closing"/> first.
    /// If a handler cancels the event, the dialog stays open.
    /// </summary>
    /// <param name="result">The result that the waiting <c>ShowAsync</c> task returns.</param>
    public virtual void Hide(ContentDialogResult result)
    {
        var closingEventArgs = new ContentDialogClosingEventArgs(result) { RoutedEvent = ClosingEvent };
        RaiseEvent(closingEventArgs);

        if (closingEventArgs.Cancel)
        {
            return;
        }

        _tcs?.TrySetResult(result);
    }

    /// <summary>Handles a button click. It raises <see cref="ButtonClicked"/> and then hides the dialog with the matching result.</summary>
    /// <param name="button">The button that was clicked. Any button other than primary or secondary gives <see cref="ContentDialogResult.None"/>.</param>
    protected virtual void OnButtonClick(ContentDialogButton button)
    {
        var buttonClickEventArgs = new ContentDialogButtonClickEventArgs(button) { RoutedEvent = ButtonClickedEvent };
        RaiseEvent(buttonClickEventArgs);

        var result = button switch
        {
            ContentDialogButton.Primary => ContentDialogResult.Primary,
            ContentDialogButton.Secondary => ContentDialogResult.Secondary,
            _ => ContentDialogResult.None,
        };

        Hide(result);
    }

    /// <summary>Runs after the dialog is closed and raises the <see cref="Closed"/> event.</summary>
    /// <param name="result">The result of the dialog. It is <see cref="ContentDialogResult.None"/> if the wait was cancelled.</param>
    protected virtual void OnClosed(ContentDialogResult result)
    {
        var closedEventArgs = new ContentDialogClosedEventArgs(result) { RoutedEvent = ClosedEvent };
        RaiseEvent(closedEventArgs);
    }

    /// <summary>Passes a click on one of the template's own buttons to <see cref="OnButtonClick"/>. Buttons in the content are ignored.</summary>
    /// <param name="sender">The dialog.</param>
    /// <param name="e">The click.</param>
    private void OnTemplateButtonClick(object? sender, RoutedEventArgs e)
    {
        if (e.Source is not Control source || !ReferenceEquals(source.TemplatedParent, this))
        {
            return;
        }

        switch (source.Name)
        {
            case "PART_PrimaryButton":
                {
                    OnButtonClick(ContentDialogButton.Primary);
                    break;
                }

            case "PART_SecondaryButton":
                {
                    OnButtonClick(ContentDialogButton.Secondary);
                    break;
                }

            case "PART_CloseButton":
                {
                    OnButtonClick(ContentDialogButton.Close);
                    break;
                }
        }
    }
}

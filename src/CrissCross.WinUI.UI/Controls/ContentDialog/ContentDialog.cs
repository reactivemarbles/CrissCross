// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a dialog over part of a WinUI window without opening a separate window.</summary>
/// <remarks>Give the dialog a content presenter to host it. When the dialog closes, the presenter is cleared rather than restored to its prior content.</remarks>
/// <example>
/// <code lang="xml">
/// &lt;ContentPresenter x:Name="RootContentDialogPresenter" Grid.Row="0" /&gt;
/// </code>
/// <code lang="csharp">
/// var contentDialog = new ContentDialog(RootContentDialogPresenter);
/// contentDialog.SetValue(ContentDialog.TitleProperty, "Hello World");
/// contentDialog.SetValue(ContentControl.ContentProperty, "This is a message");
/// contentDialog.SetValue(ContentDialog.CloseButtonTextProperty, "Close this dialog");
/// await contentDialog.ShowAsync(cancellationToken);
/// </code>
/// <code lang="csharp">
/// using CrissCross.WinUI.UI.Extensions;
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
[TemplatePart(Name = DialogButtons.PrimaryPart, Type = typeof(Button))]
[TemplatePart(Name = DialogButtons.SecondaryPart, Type = typeof(Button))]
[TemplatePart(Name = DialogButtons.ClosePart, Type = typeof(Button))]
[TemplatePart(Name = SmokePart, Type = typeof(UIElement))]
[TemplatePart(Name = DialogPart, Type = typeof(FrameworkElement))]
[TemplatePart(Name = FooterPart, Type = typeof(FrameworkElement))]
[DebuggerDisplay("ContentDialog: {Title}")]
public partial class ContentDialog : ContentControl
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
        typeof(ContentDialog),
        new(default(Thickness)));

    /// <summary>Property for <see cref="PrimaryButtonText"/>.</summary>
    public static readonly DependencyProperty PrimaryButtonTextProperty = DependencyProperty.Register(
        nameof(PrimaryButtonText),
        typeof(string),
        typeof(ContentDialog),
        new(string.Empty, static (d, _) => ((ContentDialog)d).UpdateFooter()));

    /// <summary>Property for <see cref="SecondaryButtonText"/>.</summary>
    public static readonly DependencyProperty SecondaryButtonTextProperty = DependencyProperty.Register(
        nameof(SecondaryButtonText),
        typeof(string),
        typeof(ContentDialog),
        new(string.Empty, static (d, _) => ((ContentDialog)d).UpdateFooter()));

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
        new(true, static (d, _) => ((ContentDialog)d).UpdateFooter()));

    /// <summary>Property for <see cref="IsSecondaryButtonEnabled"/>.</summary>
    public static readonly DependencyProperty IsSecondaryButtonEnabledProperty = DependencyProperty.Register(
        nameof(IsSecondaryButtonEnabled),
        typeof(bool),
        typeof(ContentDialog),
        new(true, static (d, _) => ((ContentDialog)d).UpdateFooter()));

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
        new(true, static (d, _) => ((ContentDialog)d).UpdateFooter()));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(ContentDialog),
        new(null));

    /// <summary>The name of the element that darkens the window in the template.</summary>
    private const string SmokePart = "PART_Smoke";

    /// <summary>The name of the dialog body in the template.</summary>
    private const string DialogPart = "PART_Dialog";

    /// <summary>The name of the footer in the template.</summary>
    private const string FooterPart = "PART_Footer";

    /// <summary>The body of the dialog.</summary>
    private FrameworkElement? _dialog;

    /// <summary>The buttons of the dialog.</summary>
    private DialogButtons? _buttons;

    /// <summary>Initializes a new instance of the <see cref="ContentDialog"/> class.</summary>
    public ContentDialog()
    {
        DefaultStyleKey = typeof(ContentDialog);
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<ContentDialogButton>(OnButtonClick));
        Loaded += static (sender, _) => ((ContentDialog)sender).OnLoaded();
    }

    /// <summary>Initializes a new instance of the <see cref="ContentDialog"/> class.</summary>
    /// <param name="contentPresenter">The presenter that shows the dialog.</param>
    public ContentDialog(ContentPresenter contentPresenter)
        : this() => ContentPresenter = contentPresenter;

    /// <summary>Occurs when the dialog is shown.</summary>
    public event EventHandler<RoutedEventArgs>? Opened;

    /// <summary>Occurs before the dialog closes. A handler can keep it open.</summary>
    public event EventHandler<ContentDialogClosingEventArgs>? Closing;

    /// <summary>Occurs when the dialog is closed.</summary>
    public event EventHandler<ContentDialogClosedEventArgs>? Closed;

    /// <summary>Occurs when a button of the dialog is clicked, before the dialog closes.</summary>
    public event EventHandler<ContentDialogButtonClickEventArgs>? ButtonClicked;

    /// <summary>Gets or sets the content shown in the dialog header.</summary>
    /// <value>The title content, or null to leave it unset.</value>
    public object Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the template that renders the title content.</summary>
    /// <value>The title template, or null to use normal WinUI content presentation.</value>
    public DataTemplate TitleTemplate
    {
        get => (DataTemplate)GetValue(TitleTemplateProperty);
        set => SetValue(TitleTemplateProperty, value);
    }

    /// <summary>Gets the width of the dialog body on screen.</summary>
    public double DialogWidth
    {
        get => (double)GetValue(DialogWidthProperty);
        private set => SetValue(DialogWidthProperty, value);
    }

    /// <summary>Gets the height of the dialog body on screen.</summary>
    public double DialogHeight
    {
        get => (double)GetValue(DialogHeightProperty);
        private set => SetValue(DialogHeightProperty, value);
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

    /// <summary>Gets a value indicating whether the footer has a primary button.</summary>
    private bool HasPrimaryButton => DialogButtons.IsShown(IsPrimaryButtonEnabled, PrimaryButtonText);

    /// <summary>Gets a value indicating whether the footer has a secondary button.</summary>
    private bool HasSecondaryButton => DialogButtons.IsShown(IsSecondaryButtonEnabled, SecondaryButtonText);

    /// <summary>Shows the dialog until a close request succeeds.</summary>
    /// <returns>A task that supplies the result of the successful close request.</returns>
    /// <exception cref="InvalidOperationException">The dialog has no presenter or is already open.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<ContentDialogResult> ShowAsync() => ShowAsync(CancellationToken.None);

    /// <summary>Shows the dialog until a close request succeeds or the caller cancels it.</summary>
    /// <param name="cancellationToken">Cancels the wait and removes the dialog from the presenter.</param>
    /// <returns>A task that supplies the result of the successful close request.</returns>
    /// <exception cref="InvalidOperationException">The dialog has no presenter or is already open.</exception>
    /// <exception cref="OperationCanceledException">The caller cancels the operation. <see cref="Closed"/> then reports no result.</exception>
    public async Task<ContentDialogResult> ShowAsync(CancellationToken cancellationToken)
    {
        if (ContentPresenter is not { } presenter)
        {
            throw new InvalidOperationException("ContentPresenter is not set");
        }

        if (Tcs is { Task.IsCompleted: false })
        {
            throw new InvalidOperationException("The dialog is already open.");
        }

        var completion = new TaskCompletionSource<ContentDialogResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        Tcs = completion;
        var registration = cancellationToken.UnsafeRegister(
            static (state, token) => ((TaskCompletionSource<ContentDialogResult>)state!).TrySetCanceled(token),
            completion);
        var result = ContentDialogResult.None;

        try
        {
            presenter.Content = this;
            result = await completion.Task.ConfigureAwait(true);

            return result;
        }
        finally
        {
            await registration.DisposeAsync().ConfigureAwait(true);
            if (ReferenceEquals(presenter.Content, this))
            {
                presenter.Content = null;
            }

            OnClosed(result);
        }
    }

    /// <summary>Requests to close the dialog with no button result.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Hide() => Hide(ContentDialogResult.None);

    /// <summary>Requests to close the dialog. A handler of <see cref="Closing"/> can keep it open.</summary>
    /// <param name="result">The result to return to the caller if the request succeeds.</param>
    public virtual void Hide(ContentDialogResult result)
    {
        var closing = new ContentDialogClosingEventArgs { Result = result };
        Closing?.Invoke(this, closing);
        if (closing.Cancel)
        {
            return;
        }

        _ = Tcs?.TrySetResult(result);
    }

    /// <summary>Gets the result for a button.</summary>
    /// <param name="button">The button.</param>
    /// <returns>The result. The close button has none.</returns>
    internal static ContentDialogResult GetResult(ContentDialogButton button) => button switch
    {
        ContentDialogButton.Primary => ContentDialogResult.Primary,
        ContentDialogButton.Secondary => ContentDialogResult.Secondary,
        _ => ContentDialogResult.None,
    };

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _buttons?.Detach();
        _buttons = new(GetTemplateChild, RunButtonCommand);
        _buttons.Attach();

        if (_dialog is not null)
        {
            _dialog.SizeChanged -= OnDialogSizeChanged;
        }

        _dialog = GetTemplateChild(DialogPart) as FrameworkElement;
        if (_dialog is not null)
        {
            _dialog.SizeChanged += OnDialogSizeChanged;
            if (_dialog.Shadow is ThemeShadow shadow && GetTemplateChild(SmokePart) is UIElement smoke)
            {
                shadow.Receivers.Add(smoke);
            }
        }

        UpdateFooter();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyRoutedEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled)
        {
            return;
        }

        switch (e.Key)
        {
            case Windows.System.VirtualKey.Enter when IsAvailable(DefaultButton):
            {
                e.Handled = true;
                OnButtonClick(DefaultButton);
                break;
            }

            case Windows.System.VirtualKey.Escape:
            {
                e.Handled = true;
                OnButtonClick(ContentDialogButton.Close);
                break;
            }

            default:
            {
                break;
            }
        }
    }

    /// <summary>Raises <see cref="Closed"/> after the dialog left its presenter.</summary>
    /// <param name="result">The result, or none if the caller canceled the dialog.</param>
    protected virtual void OnClosed(ContentDialogResult result) =>
        Closed?.Invoke(this, new() { Result = result });

    /// <summary>Raises <see cref="ButtonClicked"/> and then requests to close with the result of the button.</summary>
    /// <param name="button">The clicked button.</param>
    protected virtual void OnButtonClick(ContentDialogButton button)
    {
        ButtonClicked?.Invoke(this, new() { Button = button });
        Hide(GetResult(button));
    }

    /// <summary>Moves the keyboard focus to the dialog and raises <see cref="Opened"/>.</summary>
    protected virtual void OnLoaded()
    {
        _ = Focus(FocusState.Programmatic);
        Opened?.Invoke(this, new());
    }

    /// <summary>Checks whether Enter can use a button.</summary>
    /// <param name="button">The button.</param>
    /// <returns><see langword="true"/> if the button is shown.</returns>
    private bool IsAvailable(ContentDialogButton button) => IsFooterVisible && button switch
    {
        ContentDialogButton.Primary => HasPrimaryButton,
        ContentDialogButton.Secondary => HasSecondaryButton,
        ContentDialogButton.Close => true,
        _ => false,
    };

    /// <summary>Runs the command with the clicked button.</summary>
    /// <param name="button">The clicked button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RunButtonCommand(ContentDialogButton button) => (TemplateButtonCommand as ICommand)?.Execute(button);

    /// <summary>Shows or hides the footer and its buttons.</summary>
    private void UpdateFooter()
    {
        if (GetTemplateChild(FooterPart) is FrameworkElement footer)
        {
            footer.Visibility = IsFooterVisible ? Visibility.Visible : Visibility.Collapsed;
        }

        _buttons?.Update(HasPrimaryButton, HasSecondaryButton);
    }

    /// <summary>Records the size of the dialog body.</summary>
    /// <param name="sender">The dialog body.</param>
    /// <param name="e">The new size.</param>
    private void OnDialogSizeChanged(object sender, SizeChangedEventArgs e)
    {
        DialogWidth = e.NewSize.Width;
        DialogHeight = e.NewSize.Height;
    }
}

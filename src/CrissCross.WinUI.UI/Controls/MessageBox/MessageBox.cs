// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Windowing;
using ReactiveUI;
using WinRT.Interop;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a message in its own window and reports which button closed it.</summary>
/// <remarks>A message box shows once. Create a new one for each message. Restyle it through <see cref="MessageBoxChrome"/>.</remarks>
[DebuggerDisplay("MessageBox: {Title}")]
public class MessageBox : Window
{
    /// <summary>The default largest width.</summary>
    private const double DefaultMaxWidth = 450;

    /// <summary>The space added to the width of the content.</summary>
    private const double HorizontalMargin = 24;

    /// <summary>The root of the content.</summary>
    private readonly MessageBoxChrome _chrome;

    /// <summary>The windows that do not accept input until the message box closes.</summary>
    private readonly List<nint> _blockedWindows = [];

    /// <summary>Whether the window was destroyed.</summary>
    private bool _isDestroyed;

    /// <summary>Initializes a new instance of the <see cref="MessageBox"/> class.</summary>
    /// <remarks>The window stays in front of other windows. Show it with <see cref="ShowDialogAsync()"/>.</remarks>
    public MessageBox()
        : this(new MessageBoxChrome())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="MessageBox"/> class.</summary>
    /// <param name="chrome">The root of the content.</param>
    protected MessageBox(MessageBoxChrome chrome)
        : base(chrome)
    {
        _chrome = chrome;
        _chrome.TemplateButtonCommand = ReactiveCommand.Create<MessageBoxButton>(OnButtonClick);
        _chrome.Loaded += OnChromeLoaded;

        HideTitleBar();
        AppWindow.IsShownInSwitchers = false;
        AppWindow.Closing += OnAppWindowClosing;
        AppWindow.Destroying += OnAppWindowDestroying;
        if (AppWindow.Presenter is not OverlappedPresenter presenter)
        {
            return;
        }

        presenter.IsAlwaysOnTop = true;
        presenter.IsResizable = false;
        presenter.IsMaximizable = false;
        presenter.IsMinimizable = false;
    }

    /// <summary>Gets or sets the message, which can be text or any object that <see cref="ContentTemplate"/> shows.</summary>
    /// <remarks>It is the same as <see cref="Window.Content"/>, which takes elements only.</remarks>
    public object? Message
    {
        get => _chrome.Content;
        set => _chrome.Content = value;
    }

    /// <summary>Gets or sets the template that shows the message.</summary>
    public DataTemplate? ContentTemplate
    {
        get => _chrome.ContentTemplate;
        set => _chrome.ContentTemplate = value;
    }

    /// <summary>Gets or sets the window to center on. Without one, the message box is centered on the screen.</summary>
    /// <value>The window that the message box stays in front of, or <see langword="null"/>.</value>
    public Microsoft.UI.Xaml.Window? Owner { get; set; }

    /// <summary>Gets or sets the largest width in effective pixels.</summary>
    /// <value>The limit. The default is 450.</value>
    public double MaxWidth { get; set; } = DefaultMaxWidth;

    /// <summary>Gets or sets the largest height in effective pixels.</summary>
    /// <value>The limit. By default there is none.</value>
    public double MaxHeight { get; set; } = double.PositiveInfinity;

    /// <summary>Gets or sets a value indicating whether the title appears in the title bar.</summary>
    /// <value>True to show the title. The default is true.</value>
    public bool ShowTitle
    {
        get => _chrome.ShowTitle;
        set => _chrome.ShowTitle = value;
    }

    /// <summary>Gets or sets the text to display on the primary button.</summary>
    /// <value>The label. The default is an empty string.</value>
    public string PrimaryButtonText
    {
        get => _chrome.PrimaryButtonText;
        set => _chrome.PrimaryButtonText = value;
    }

    /// <summary>Gets or sets the text to display on the secondary button.</summary>
    /// <value>The label. The default is an empty string.</value>
    public string SecondaryButtonText
    {
        get => _chrome.SecondaryButtonText;
        set => _chrome.SecondaryButtonText = value;
    }

    /// <summary>Gets or sets the text to display on the close button.</summary>
    /// <value>The label. The default is <c>Close</c>.</value>
    public string CloseButtonText
    {
        get => _chrome.CloseButtonText;
        set => _chrome.CloseButtonText = value;
    }

    /// <summary>Gets or sets the icon shown on the primary button, or null for no icon.</summary>
    public IconElement? PrimaryButtonIcon
    {
        get => _chrome.PrimaryButtonIcon;
        set => _chrome.PrimaryButtonIcon = value;
    }

    /// <summary>Gets or sets the icon shown on the secondary button, or null for no icon.</summary>
    public IconElement? SecondaryButtonIcon
    {
        get => _chrome.SecondaryButtonIcon;
        set => _chrome.SecondaryButtonIcon = value;
    }

    /// <summary>Gets or sets the icon shown on the close button, or null for no icon.</summary>
    public IconElement? CloseButtonIcon
    {
        get => _chrome.CloseButtonIcon;
        set => _chrome.CloseButtonIcon = value;
    }

    /// <summary>Gets or sets the <see cref="ControlAppearance"/> on the primary button.</summary>
    public ControlAppearance PrimaryButtonAppearance
    {
        get => _chrome.PrimaryButtonAppearance;
        set => _chrome.PrimaryButtonAppearance = value;
    }

    /// <summary>Gets or sets the <see cref="ControlAppearance"/> on the secondary button.</summary>
    public ControlAppearance SecondaryButtonAppearance
    {
        get => _chrome.SecondaryButtonAppearance;
        set => _chrome.SecondaryButtonAppearance = value;
    }

    /// <summary>Gets or sets the <see cref="ControlAppearance"/> on the close button.</summary>
    public ControlAppearance CloseButtonAppearance
    {
        get => _chrome.CloseButtonAppearance;
        set => _chrome.CloseButtonAppearance = value;
    }

    /// <summary>Gets or sets a value indicating whether the user can activate the secondary button.</summary>
    public bool IsSecondaryButtonEnabled
    {
        get => _chrome.IsSecondaryButtonEnabled;
        set => _chrome.IsSecondaryButtonEnabled = value;
    }

    /// <summary>Gets or sets a value indicating whether the user can activate the primary button.</summary>
    public bool IsPrimaryButtonEnabled
    {
        get => _chrome.IsPrimaryButtonEnabled;
        set => _chrome.IsPrimaryButtonEnabled = value;
    }

    /// <summary>Gets the command that takes the clicked button and closes the message box.</summary>
    public IReactiveCommand? TemplateButtonCommand => _chrome.TemplateButtonCommand;

    /// <summary>Gets or sets the completion source for the result.</summary>
    protected TaskCompletionSource<MessageBoxResult>? Tcs { get; set; }

    /// <summary>Does not show the message box, because its result would be lost.</summary>
    /// <exception cref="InvalidOperationException">Always. Use <see cref="ShowDialogAsync()"/> instead.</exception>
    public new void Activate() => throw new InvalidOperationException($"Use {nameof(ShowDialogAsync)} instead");

    /// <summary>Does not close the message box, because it would have no result.</summary>
    /// <exception cref="InvalidOperationException">Always. Cancel the token of <see cref="ShowDialogAsync(bool, CancellationToken)"/> instead.</exception>
    public new void Close() => throw new InvalidOperationException($"Cancel {nameof(ShowDialogAsync)} instead");

    /// <summary>Shows the message box and blocks the other windows of the application until it closes.</summary>
    /// <returns>A task that supplies the selected result, or none if the window closes without a selection.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<MessageBoxResult> ShowDialogAsync() => ShowDialogAsync(true, CancellationToken.None);

    /// <summary>Shows the message box and waits for its result.</summary>
    /// <param name="showAsDialog">True to block the other windows of the application until the box closes. False to keep them available.</param>
    /// <returns>A task that supplies the selected result, or none if the window closes without a selection.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<MessageBoxResult> ShowDialogAsync(bool showAsDialog) => ShowDialogAsync(showAsDialog, CancellationToken.None);

    /// <summary>Shows the message box and waits for its result.</summary>
    /// <param name="showAsDialog">True to block the other windows of the application until the box closes. False to keep them available.</param>
    /// <param name="cancellationToken">A token that closes the message box without a result.</param>
    /// <returns>A task that supplies the selected result, or none if the window closes without a selection.</returns>
    /// <exception cref="InvalidOperationException">The message box was shown before.</exception>
    /// <exception cref="OperationCanceledException">The caller cancels the message box.</exception>
    public async Task<MessageBoxResult> ShowDialogAsync(bool showAsDialog, CancellationToken cancellationToken)
    {
        if (Tcs is not null || _isDestroyed)
        {
            throw new InvalidOperationException("A message box can be shown only once.");
        }

        cancellationToken.ThrowIfCancellationRequested();
        var completion = new TaskCompletionSource<MessageBoxResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        Tcs = completion;
        var registration = cancellationToken.UnsafeRegister(
            static (state, token) => ((TaskCompletionSource<MessageBoxResult>)state!).TrySetCanceled(token),
            completion);

        try
        {
            _ = WindowBackdrop.ApplyBackdrop(this, WindowBackdropType.Mica);
            if (Owner is { } owner)
            {
                NativeMethods.SetOwner(WindowNative.GetWindowHandle(this), WindowNative.GetWindowHandle(owner));
            }

            if (showAsDialog)
            {
                BlockOtherWindows();
            }

            base.Activate();
            return await completion.Task.ConfigureAwait(true);
        }
        finally
        {
            await registration.DisposeAsync().ConfigureAwait(true);
            CloseWindow();
        }
    }

    /// <summary>Gets the result for a button.</summary>
    /// <param name="button">The button.</param>
    /// <returns>The result. The close button has none.</returns>
    internal static MessageBoxResult GetResult(MessageBoxButton button) => button switch
    {
        MessageBoxButton.Primary => MessageBoxResult.Primary,
        MessageBoxButton.Secondary => MessageBoxResult.Secondary,
        _ => MessageBoxResult.None,
    };

    /// <summary>Fits the message box to its content and centers it when it loads.</summary>
    protected virtual void OnLoaded()
    {
        ResizeToContentSize(_chrome);
        if (Owner?.AppWindow is not { } owner
            || owner.Presenter is not OverlappedPresenter { State: OverlappedPresenterState.Restored })
        {
            CenterWindowOnScreen();
            return;
        }

        AppWindow.Move(WindowPlacement.Center(
            new(owner.Position.X, owner.Position.Y, owner.Size.Width, owner.Size.Height),
            AppWindow.Size));
    }

    /// <summary>Resizes the message box to fit its content, within <see cref="MaxWidth"/> and <see cref="MaxHeight"/>.</summary>
    /// <param name="rootElement">The root of the content.</param>
    protected virtual void ResizeToContentSize(UIElement rootElement)
    {
        if (rootElement is null)
        {
            return;
        }

        rootElement.Measure(new(MaxWidth, MaxHeight));
        var desired = rootElement.DesiredSize;
        var scale = rootElement.XamlRoot?.RasterizationScale ?? 1;

        // The frame around the content depends on the version of Windows, so it is taken from the current sizes.
        var frame = AppWindow.Size;
        var client = AppWindow.ClientSize;
        AppWindow.Resize(new(
            WindowPlacement.ToPixels(Math.Min(desired.Width + HorizontalMargin, MaxWidth), scale) + frame.Width - client.Width,
            WindowPlacement.ToPixels(desired.Height, scale) + frame.Height - client.Height));
    }

    /// <summary>Reports no selection when the user closes the window without a button.</summary>
    /// <param name="e">The event data. If a handler cancels closing, the result stays open.</param>
    protected virtual void OnClosing(AppWindowClosingEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        if (e.Cancel)
        {
            return;
        }

        _ = Tcs?.TrySetResult(MessageBoxResult.None);
    }

    /// <summary>Centers the window on the usable part of its screen.</summary>
    protected virtual void CenterWindowOnScreen() =>
        AppWindow.Move(WindowPlacement.Center(
            DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary).WorkArea,
            AppWindow.Size));

    /// <summary>Reports the result of a button and closes the window.</summary>
    /// <param name="button">The clicked button. The close button has no result.</param>
    protected virtual void OnButtonClick(MessageBoxButton button)
    {
        _ = Tcs?.TrySetResult(GetResult(button));
        CloseWindow();
    }

    /// <summary>Fits the window to its content the first time the content loads.</summary>
    /// <param name="sender">The root of the content.</param>
    /// <param name="e">The event data.</param>
    private void OnChromeLoaded(object sender, RoutedEventArgs e)
    {
        _chrome.Loaded -= OnChromeLoaded;
        OnLoaded();
    }

    /// <summary>Handles the close button of the window.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="args">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnAppWindowClosing(AppWindow sender, AppWindowClosingEventArgs args) => OnClosing(args);

    /// <summary>Reports no selection if nothing else did, and returns to the other windows.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="args">The event data.</param>
    private void OnAppWindowDestroying(AppWindow sender, object args)
    {
        _isDestroyed = true;
        ReleaseOtherWindows();
        _ = Tcs?.TrySetResult(MessageBoxResult.None);
    }

    /// <summary>Closes the window unless that happened before.</summary>
    private void CloseWindow()
    {
        if (_isDestroyed)
        {
            return;
        }

        // The other windows must accept input before this one goes, or Windows activates another application.
        ReleaseOtherWindows();
        base.Close();
    }

    /// <summary>Stops input of the other windows of the application.</summary>
    private void BlockOtherWindows()
    {
        foreach (var window in UiApplication.Current.Windows)
        {
            if (ReferenceEquals(window, this))
            {
                continue;
            }

            var handle = WindowNative.GetWindowHandle(window);

            // A window that another message box blocks stays blocked until that one closes.
            if (NativeMethods.EnableWindow(handle, false))
            {
                continue;
            }

            _blockedWindows.Add(handle);
        }
    }

    /// <summary>Lets the blocked windows accept input again.</summary>
    private void ReleaseOtherWindows()
    {
        foreach (var handle in _blockedWindows)
        {
            _ = NativeMethods.EnableWindow(handle, true);
        }

        _blockedWindows.Clear();
    }
}

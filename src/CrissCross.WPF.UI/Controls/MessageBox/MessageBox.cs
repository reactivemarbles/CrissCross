// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a message in a WPF window and reports which button closed it.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(MessageBox), "MessageBox.bmp")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class MessageBox : System.Windows.Window
{
    /// <summary>Identifies the <see cref="ShowTitle"/> dependency property.</summary>
    public static readonly DependencyProperty ShowTitleProperty = DependencyProperty.Register(
        nameof(ShowTitle),
        typeof(bool),
        typeof(MessageBox),
        new(true));

    /// <summary>Identifies the <see cref="PrimaryButtonText"/> dependency property.</summary>
    public static readonly DependencyProperty PrimaryButtonTextProperty = DependencyProperty.Register(
        nameof(PrimaryButtonText),
        typeof(string),
        typeof(MessageBox),
        new(string.Empty));

    /// <summary>Identifies the <see cref="SecondaryButtonText"/> dependency property.</summary>
    public static readonly DependencyProperty SecondaryButtonTextProperty = DependencyProperty.Register(
        nameof(SecondaryButtonText),
        typeof(string),
        typeof(MessageBox),
        new(string.Empty));

    /// <summary>Identifies the <see cref="CloseButtonText"/> dependency property.</summary>
    public static readonly DependencyProperty CloseButtonTextProperty = DependencyProperty.Register(
        nameof(CloseButtonText),
        typeof(string),
        typeof(MessageBox),
        new("Close"));

    /// <summary>Identifies the <see cref="PrimaryButtonIcon"/> dependency property.</summary>
    public static readonly DependencyProperty PrimaryButtonIconProperty = DependencyProperty.Register(
        nameof(PrimaryButtonIcon),
        typeof(IconElement),
        typeof(MessageBox),
        new(null));

    /// <summary>Identifies the <see cref="SecondaryButtonIcon"/> dependency property.</summary>
    public static readonly DependencyProperty SecondaryButtonIconProperty = DependencyProperty.Register(
        nameof(SecondaryButtonIcon),
        typeof(IconElement),
        typeof(MessageBox),
        new(null));

    /// <summary>Identifies the <see cref="CloseButtonIcon"/> dependency property.</summary>
    public static readonly DependencyProperty CloseButtonIconProperty = DependencyProperty.Register(
        nameof(CloseButtonIcon),
        typeof(IconElement),
        typeof(MessageBox),
        new(null));

    /// <summary>Identifies the <see cref="PrimaryButtonAppearance"/> dependency property.</summary>
    public static readonly DependencyProperty PrimaryButtonAppearanceProperty = DependencyProperty.Register(
        nameof(PrimaryButtonAppearance),
        typeof(ControlAppearance),
        typeof(MessageBox),
        new(ControlAppearance.Primary));

    /// <summary>Identifies the <see cref="SecondaryButtonAppearance"/> dependency property.</summary>
    public static readonly DependencyProperty SecondaryButtonAppearanceProperty = DependencyProperty.Register(
        nameof(SecondaryButtonAppearance),
        typeof(ControlAppearance),
        typeof(MessageBox),
        new(ControlAppearance.Secondary));

    /// <summary>Identifies the <see cref="CloseButtonAppearance"/> dependency property.</summary>
    public static readonly DependencyProperty CloseButtonAppearanceProperty = DependencyProperty.Register(
        nameof(CloseButtonAppearance),
        typeof(ControlAppearance),
        typeof(MessageBox),
        new(ControlAppearance.Secondary));

    /// <summary>Identifies the <see cref="IsPrimaryButtonEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty IsPrimaryButtonEnabledProperty = DependencyProperty.Register(
        nameof(IsPrimaryButtonEnabled),
        typeof(bool),
        typeof(MessageBox),
        new(true));

    /// <summary>Identifies the <see cref="IsSecondaryButtonEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty IsSecondaryButtonEnabledProperty = DependencyProperty.Register(
        nameof(IsSecondaryButtonEnabled),
        typeof(bool),
        typeof(MessageBox),
        new(true));

    /// <summary>Identifies the <see cref="TemplateButtonCommand"/> dependency property.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(MessageBox),
        new(null));

    /// <summary>Divisor used to calculate centered window offsets.</summary>
    private const double CenterOffsetDivisor = 2.0;

    /// <summary>Multiplier used to apply symmetric horizontal margins.</summary>
    private const double HorizontalMarginMultiplier = 2.0;

    /// <summary>Initializes a new instance of the <see cref="MessageBox"/> class.</summary>
    /// <remarks>The window starts as topmost. Show it with one of the asynchronous dialog methods.</remarks>
    public MessageBox()
    {
        Topmost = true;
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<MessageBoxButton>(OnButtonClick));

        PreviewMouseDoubleClick += static (_, args) => args.Handled = true;

        Loaded += static (sender, _) =>
        {
            ((MessageBox)sender).OnLoaded();
        };
    }

    /// <summary>Gets or sets a value indicating whether the title appears in the title bar.</summary>
    /// <value>True to show the title. The default is true.</value>
    public bool ShowTitle
    {
        get => (bool)GetValue(ShowTitleProperty);
        set => SetValue(ShowTitleProperty, value);
    }

    /// <summary>Gets or sets the text to display on the primary button.</summary>
    /// <value>The label. The default is an empty string.</value>
    public string PrimaryButtonText
    {
        get => (string)GetValue(PrimaryButtonTextProperty);
        set => SetValue(PrimaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text to display on the secondary button.</summary>
    /// <value>The label. The default is an empty string.</value>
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

    /// <summary>Gets or sets the icon shown on the primary button, or null for no icon.</summary>
    public IconElement? PrimaryButtonIcon
    {
        get => (IconElement?)GetValue(PrimaryButtonIconProperty);
        set => SetValue(PrimaryButtonIconProperty, value);
    }

    /// <summary>Gets or sets the icon shown on the secondary button, or null for no icon.</summary>
    public IconElement? SecondaryButtonIcon
    {
        get => (IconElement?)GetValue(SecondaryButtonIconProperty);
        set => SetValue(SecondaryButtonIconProperty, value);
    }

    /// <summary>Gets or sets the icon shown on the close button, or null for no icon.</summary>
    public IconElement? CloseButtonIcon
    {
        get => (IconElement?)GetValue(CloseButtonIconProperty);
        set => SetValue(CloseButtonIconProperty, value);
    }

    /// <summary>Gets or sets the <see cref="ControlAppearance"/> on the primary button.</summary>
    public ControlAppearance PrimaryButtonAppearance
    {
        get => (ControlAppearance)GetValue(PrimaryButtonAppearanceProperty);
        set => SetValue(PrimaryButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets the <see cref="ControlAppearance"/> on the secondary button.</summary>
    public ControlAppearance SecondaryButtonAppearance
    {
        get => (ControlAppearance)GetValue(SecondaryButtonAppearanceProperty);
        set => SetValue(SecondaryButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets the <see cref="ControlAppearance"/> on the close button.</summary>
    public ControlAppearance CloseButtonAppearance
    {
        get => (ControlAppearance)GetValue(CloseButtonAppearanceProperty);
        set => SetValue(CloseButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can activate the secondary button.</summary>
    public bool IsSecondaryButtonEnabled
    {
        get => (bool)GetValue(IsSecondaryButtonEnabledProperty);
        set => SetValue(IsSecondaryButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can activate the primary button.</summary>
    public bool IsPrimaryButtonEnabled
    {
        get => (bool)GetValue(IsPrimaryButtonEnabledProperty);
        set => SetValue(IsPrimaryButtonEnabledProperty, value);
    }

    /// <summary>Gets the command that accepts a footer button selection and closes the window.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets or sets the completion source for the current message box result.</summary>
    protected TaskCompletionSource<MessageBoxResult>? Tcs { get; set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Prevents bypassing the asynchronous message-box workflow.</summary>
    /// <exception cref="InvalidOperationException">Use <see cref="ShowDialogAsync(bool, CancellationToken)" />
    /// instead.</exception>
    public new void Show() => throw new InvalidOperationException($"Use {nameof(ShowDialogAsync)} instead");

    /// <summary>Prevents bypassing the asynchronous message-box workflow.</summary>
    /// <returns>This method does not return.</returns>
    /// <exception cref="InvalidOperationException">Use <see cref="ShowDialogAsync(bool, CancellationToken)" />
    /// instead.</exception>
    public new bool? ShowDialog() => throw new InvalidOperationException($"Use {nameof(ShowDialogAsync)} instead");

    /// <summary>Prevents closing the message box without a result.</summary>
    /// <exception cref="InvalidOperationException">Close through the message-box result workflow instead.</exception>
    public new void Close() =>
        throw new InvalidOperationException($"Use {nameof(Close)} with MessageBoxResult instead");

    /// <summary>Displays the message box as a modal window.</summary>
    /// <returns>A task that supplies the selected result, or none if the window closes without a selection.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<MessageBoxResult> ShowDialogAsync() => ShowDialogAsync(true, CancellationToken.None);

    /// <summary>Shows the message box and waits for its result.</summary>
    /// <param name="showAsDialog">True to block interaction with other windows until the box closes. False to keep them available.</param>
    /// <returns>A task that supplies the selected result, or none if the window closes without a selection.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<MessageBoxResult> ShowDialogAsync(bool showAsDialog) =>
        ShowDialogAsync(showAsDialog, CancellationToken.None);

    /// <summary>Shows the message box and lets the caller cancel the wait for a result.</summary>
    /// <param name="showAsDialog">True to show a modal window. False to keep other windows available.</param>
    /// <param name="cancellationToken">A token that cancels the result task without closing the window.</param>
    /// <returns>A task that supplies the selected result, or none if the window closes without a selection.</returns>
    /// <exception cref="OperationCanceledException">The caller cancels the wait for the result.</exception>
    /// <remarks>In modal mode, WPF does not return from showing the window until it closes.</remarks>
    public async Task<MessageBoxResult> ShowDialogAsync(bool showAsDialog, CancellationToken cancellationToken)
    {
        Tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
        var tokenRegistration = cancellationToken.UnsafeRegister(
            o => Tcs.TrySetCanceled((CancellationToken)o!),
            cancellationToken);

        try
        {
            RemoveTitleBarAndApplyMica();

            if (showAsDialog)
            {
                _ = base.ShowDialog();
            }
            else
            {
                base.Show();
            }

            return await Tcs.Task;
        }
        finally
        {
#if NET6_0_OR_GREATER
            await tokenRegistration.DisposeAsync();
#else
            tokenRegistration.Dispose();
#endif
        }
    }

    /// <summary>Fits the message box to its contents and centers it when it loads.</summary>
    /// <exception cref="InvalidOperationException">The startup location is not one of the supported WPF settings.</exception>
    protected virtual void OnLoaded()
    {
        var rootElement = (UIElement)GetVisualChild(0)!;

        ResizeToContentSize(rootElement);

        if (WindowStartupLocation is WindowStartupLocation.Manual or WindowStartupLocation.CenterScreen)
        {
            CenterWindowOnScreen();
            return;
        }

        if (WindowStartupLocation == WindowStartupLocation.CenterOwner)
        {
            if (!CanCenterOverWPFOwner() || Owner.WindowState is WindowState.Maximized or WindowState.Minimized)
            {
                CenterWindowOnScreen();
            }
            else
            {
                CenterWindowOnOwner();
            }

            return;
        }

        throw new InvalidOperationException();
    }

    /// <summary>Resizes the MessageBox to fit the content's size, including margins.</summary>
    /// <param name="rootElement">The root element of the MessageBox.</param>
    protected virtual void ResizeToContentSize(UIElement rootElement)
    {
        if (rootElement is null)
        {
            return;
        }

        var desiredSize = rootElement.DesiredSize;

        // left and right margin
        const double margin = 12.0 * HorizontalMarginMultiplier;

        SetCurrentValue(WidthProperty, desiredSize.Width + margin);
        SetCurrentValue(HeightProperty, desiredSize.Height);

        ResizeWidth(rootElement);
        ResizeHeight(rootElement);
    }

    /// <summary>Reports no selection if the window closes without a button result.</summary>
    /// <param name="e">The closing event data. If a handler cancels closing, the result stays unchanged.</param>
    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);

        if (e?.Cancel == true)
        {
            return;
        }

        _ = Tcs?.TrySetResult(MessageBoxResult.None);
    }

    /// <summary>Centers the window within the primary screen.</summary>
    protected virtual void CenterWindowOnScreen()
    {
        var screenWidth = SystemParameters.PrimaryScreenWidth;
        var screenHeight = SystemParameters.PrimaryScreenHeight;

        SetCurrentValue(LeftProperty, (screenWidth / CenterOffsetDivisor) - (Width / CenterOffsetDivisor));
        SetCurrentValue(TopProperty, (screenHeight / CenterOffsetDivisor) - (Height / CenterOffsetDivisor));
    }

    /// <summary>Completes the result for the selected button, then asks WPF to close the window.</summary>
    /// <param name="button">The selected button. The close button produces no selection.</param>
    protected virtual void OnButtonClick(MessageBoxButton button)
    {
        var result = button switch
        {
            MessageBoxButton.Primary => MessageBoxResult.Primary,
            MessageBoxButton.Secondary => MessageBoxResult.Secondary,
            _ => MessageBoxResult.None,
        };

        _ = Tcs?.TrySetResult(result);
        base.Close();
    }

    /// <summary>Checks whether the owner has position and size information for centering.</summary>
    /// <returns>True when the owner's position is known and it has a presentation source or explicit dimensions.</returns>
    /// <remarks>Based on WPF's check at https://source.dot.net/#PresentationFramework/System/Windows/Window.cs,e679e433777b21b8.</remarks>
    private bool CanCenterOverWPFOwner()
    {
        var owner = Owner;
        return owner is not null
            && (PresentationSource.FromVisual(owner) is not null
                || (!double.IsNaN(owner.Width) && !double.IsNaN(owner.Height)))
            && !double.IsNaN(owner.Left)
            && !double.IsNaN(owner.Top);
    }

    /// <summary>Centers the message box inside its owner's bounds.</summary>
    private void CenterWindowOnOwner()
    {
        var left = Owner.Left + ((Owner.Width - Width) / CenterOffsetDivisor);
        var top = Owner.Top + ((Owner.Height - Height) / CenterOffsetDivisor);

        SetCurrentValue(LeftProperty, left);
        SetCurrentValue(TopProperty, top);
    }

    /// <summary>Requests removal of the standard title bar contents and applies the Mica system backdrop.</summary>
    private void RemoveTitleBarAndApplyMica()
    {
        _ = UnsafeNativeMethods.RemoveWindowTitlebarContents(this);
        _ = WindowBackdrop.ApplyBackdrop(this, WindowBackdropType.Mica);
    }

    /// <summary>Reduces the width to its limit and measures the height of the reflowed content.</summary>
    /// <param name="element">The template root to lay out at the new width.</param>
    private void ResizeWidth(UIElement element)
    {
        if (Width <= MaxWidth)
        {
            return;
        }

        SetCurrentValue(WidthProperty, MaxWidth);
        element.UpdateLayout();

        SetCurrentValue(HeightProperty, element.DesiredSize.Height);

        if (Height <= MaxHeight)
        {
            return;
        }

        SetCurrentValue(MaxHeightProperty, Height);
    }

    /// <summary>Reduces the height to its limit and measures the width of the reflowed content.</summary>
    /// <param name="element">The template root to lay out at the new height.</param>
    private void ResizeHeight(UIElement element)
    {
        if (Height <= MaxHeight)
        {
            return;
        }

        SetCurrentValue(HeightProperty, MaxHeight);
        element.UpdateLayout();

        SetCurrentValue(WidthProperty, element.DesiredSize.Width);

        if (Width <= MaxWidth)
        {
            return;
        }

        SetCurrentValue(MaxWidthProperty, Width);
    }
}

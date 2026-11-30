// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxResult = System.Windows.MessageBoxResult;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Shows message requests in a window overlay and returns a standard or custom button result.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class MessageBoxAsync : IListenForMessages
{
    /// <summary>Identifies the Buttons dependency property.</summary>
    public static readonly DependencyProperty ButtonsProperty;

    /// <summary>Minimum dialog button height.</summary>
    private const int DialogButtonMinHeight = 21;

    /// <summary>Minimum dialog button width.</summary>
    private const int DialogButtonMinWidth = 65;

    /// <summary>Left margin applied between dialog buttons.</summary>
    private const int DialogButtonLeftMargin = 4;

    /// <summary>Polling delay while waiting for a dialog result.</summary>
    private const int MessagePollingDelayMilliseconds = 100;

    /// <summary>Bottom margin applied to message content.</summary>
    private const int MessageContentBottomMargin = 8;

    /// <summary>Identifies the read-only Buttons dependency property.</summary>
    private static readonly DependencyPropertyKey ButtonsPropertyKey;

    /// <summary>Records the standard OK result.</summary>
    private readonly ReactiveCommand<Unit, MessageBoxResult>? _closeOkCommand;

    /// <summary>Records the result of the first custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom0Command;

    /// <summary>Records the result of the second custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom1Command;

    /// <summary>Records the result of the third custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom2Command;

    /// <summary>Records the result of the fourth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom3Command;

    /// <summary>Records the result of the fifth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom4Command;

    /// <summary>Records the result of the sixth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom5Command;

    /// <summary>Records the result of the seventh custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom6Command;

    /// <summary>Records the result of the eighth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom7Command;

    /// <summary>Records the result of the ninth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom8Command;

    /// <summary>Records the result of the tenth custom button.</summary>
    private readonly ReactiveCommand<Unit, CustomMessageBoxResult>? _custom9Command;

    /// <summary>Holds the custom button result while the request waits for a selection.</summary>
    private CustomMessageBoxResult _customMessageBoxResult;

    /// <summary>Holds the standard button result while the request waits for a selection.</summary>
    private MessageBoxResult _messageBoxResult;

    /// <summary>The reusable Cancel button, created on first use.</summary>
    private Button? _cancelButton;

    /// <summary>The reusable Close button, created on first use.</summary>
    private Button? _closeButton;

    /// <summary>The reusable No button, created on first use.</summary>
    private Button? _noButton;

    /// <summary>The reusable OK button, created on first use.</summary>
    private Button? _okbutton;

    /// <summary>The reusable Yes button, created on first use.</summary>
    private Button? _yesButton;

    /// <summary>Initializes static members of the <see cref="MessageBoxAsync" /> class.</summary>
    static MessageBoxAsync()
    {
        ButtonsPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(Buttons),
            typeof(ObservableCollection<Button>),
            typeof(MessageBoxAsync),
            new(null));
        ButtonsProperty = ButtonsPropertyKey.DependencyProperty;
    }

    /// <summary>Initializes a new instance of the <see cref="MessageBoxAsync"/> class.</summary>
    public MessageBoxAsync()
    {
        InitializeComponent();
        Visibility = Visibility.Collapsed;
        _closeOkCommand = ReactiveCommand.Create(() => _messageBoxResult = MessageBoxResult.OK);
        CloseTrueCommand = ReactiveCommand.Create(() => _messageBoxResult = MessageBoxResult.Yes);
        CloseFalseCommand = ReactiveCommand.Create(() => _messageBoxResult = MessageBoxResult.No);
        CloseCommand = ReactiveCommand.Create(() => _messageBoxResult = MessageBoxResult.Cancel);
        _custom0Command = ReactiveCommand.Create(() => _customMessageBoxResult = CustomMessageBoxResult.Custom0);
        _custom1Command = ReactiveCommand.Create(() => _customMessageBoxResult = CustomMessageBoxResult.Custom1);
        _custom2Command = ReactiveCommand.Create(() => _customMessageBoxResult = CustomMessageBoxResult.Custom2);
        _custom3Command = ReactiveCommand.Create(() => _customMessageBoxResult = CustomMessageBoxResult.Custom3);
        _custom4Command = ReactiveCommand.Create(() => _customMessageBoxResult = CustomMessageBoxResult.Custom4);
        _custom5Command = ReactiveCommand.Create(() => _customMessageBoxResult = CustomMessageBoxResult.Custom5);
        _custom6Command = ReactiveCommand.Create(() => _customMessageBoxResult = CustomMessageBoxResult.Custom6);
        _custom7Command = ReactiveCommand.Create(() => _customMessageBoxResult = CustomMessageBoxResult.Custom7);
        _custom8Command = ReactiveCommand.Create(() => _customMessageBoxResult = CustomMessageBoxResult.Custom8);
        _custom9Command = ReactiveCommand.Create(() => _customMessageBoxResult = CustomMessageBoxResult.Custom9);

        SetValue(ButtonsPropertyKey, new ObservableCollection<Button>([CloseButton]));
        ButtonsSource.ItemsSource = Buttons;
        Loaded += (_, _) =>
        {
            // Set up magic functions
            this.ListenForMessages(message => MessageBoxShow(message.Item1, message.Item2, message.Item3));
            this.ListenForCustomMessages(MessageBoxShow);
        };
    }

    /// <summary>Gets the live collection of buttons displayed by the overlay.</summary>
    public ObservableCollection<Button> Buttons => (ObservableCollection<Button>)GetValue(ButtonsProperty);

    /// <summary>Gets the command that answers the current standard request with Cancel.</summary>
    public ICommand CloseCommand { get; }

    /// <summary>Gets the command that answers the current standard request with No.</summary>
    public ICommand CloseFalseCommand { get; }

    /// <summary>Gets the command that answers the current standard request with Yes.</summary>
    public ICommand CloseTrueCommand { get; }

    /// <summary>Gets the Cancel button, which responds to Escape when shown.</summary>
    public Button CancelButton => _cancelButton ??= CreateDialogButton("Cancel", false, true, CloseCommand);

    /// <summary>Gets the default Close button. It reports Cancel.</summary>
    public Button CloseButton => _closeButton ??= CreateDialogButton("Close", true, false, CloseCommand);

    /// <summary>Gets the default Yes button for questions.</summary>
    public Button YesButton => _yesButton ??= CreateDialogButton("Yes", true, false, CloseTrueCommand);

    /// <summary>Gets the No button, which can act as the escape action.</summary>
    public Button NoButton => _noButton ??= CreateDialogButton("No", false, true, CloseFalseCommand);

    /// <summary>Gets the default OK button for acknowledgments.</summary>
    public Button OkButton => _okbutton ??= CreateDialogButton("Ok", true, false, _closeOkCommand);

    /// <summary>Gets the first custom button, which is also the default action.</summary>
    /// <value>Null until a request creates this button.</value>
    public Button? CustomButton0 { get; private set; }

    /// <summary>Gets the second custom button from the latest request to supply one.</summary>
    public Button? CustomButton1 { get; private set; }

    /// <summary>Gets the third custom button from the latest request to supply one.</summary>
    public Button? CustomButton2 { get; private set; }

    /// <summary>Gets the fourth custom button from the latest request to supply one.</summary>
    public Button? CustomButton3 { get; private set; }

    /// <summary>Gets the fifth custom button from the latest request to supply one.</summary>
    public Button? CustomButton4 { get; private set; }

    /// <summary>Gets the sixth custom button from the latest request to supply one.</summary>
    public Button? CustomButton5 { get; private set; }

    /// <summary>Gets the seventh custom button from the latest request to supply one.</summary>
    public Button? CustomButton6 { get; private set; }

    /// <summary>Gets the eighth custom button from the latest request to supply one.</summary>
    public Button? CustomButton7 { get; private set; }

    /// <summary>Gets the ninth custom button from the latest request to supply one.</summary>
    public Button? CustomButton8 { get; private set; }

    /// <summary>Gets the tenth custom button from the latest request to supply one.</summary>
    public Button? CustomButton9 { get; private set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Creates a message box button with consistent spacing and minimum size.</summary>
    /// <param name="content">The label shown on the button.</param>
    /// <param name="isDefault">True to make this the default action.</param>
    /// <param name="isCancel">True to use this button as the escape action.</param>
    /// <param name="command">The optional command to run when the button is activated.</param>
    /// <returns>The configured button.</returns>
    private static Button CreateDialogButton(string content, bool isDefault, bool isCancel, ICommand? command) =>
        new()
        {
            Content = content,
            Command = command,
            IsDefault = isDefault,
            IsCancel = isCancel,
            MinHeight = DialogButtonMinHeight,
            MinWidth = DialogButtonMinWidth,
            Margin = new(DialogButtonLeftMargin, 0, 0, 0),
        };

    /// <summary>Shows an overlay with custom buttons once the previous message is no longer visible.</summary>
    /// <param name="request">The title, formatted message, and button labels. Only the first ten labels are used.</param>
    /// <returns>A task that supplies the selected custom button result after the overlay hides.</returns>
    /// <exception cref="ArgumentException">The request does not supply any custom buttons.</exception>
    private async Task<CustomMessageBoxResult> MessageBoxShow(CustomMessageBoxRequest request)
    {
        if (request.Buttons.Count == 0)
        {
            throw new ArgumentException("At least one custom button is required.", nameof(request));
        }

        // If message box is already shown wait for it to be actioned
        while (Visibility == Visibility.Visible)
        {
            await Task.Delay(MessagePollingDelayMilliseconds).ConfigureAwait(true);
        }

        await Dispatcher.InvokeAsync(() =>
        {
            MessageTitle.Text = request.Title;
            MessageContent.Content = new BBCodeBlock { BBCode = request.BBCode, Margin = new(0, 0, 0, MessageContentBottomMargin), };
            Buttons.Clear();
            foreach (var button in GetButtons(request.Buttons))
            {
                Buttons.Add(button);
            }

            Visibility = Visibility.Visible;
        });

        // Reset the result
        _customMessageBoxResult = CustomMessageBoxResult.None;

        // Wait for response
        var customMessageBoxResult = GetCustomMessageBoxResult();
        while (customMessageBoxResult == CustomMessageBoxResult.None)
        {
            await Task.Delay(MessagePollingDelayMilliseconds).ConfigureAwait(true);
            customMessageBoxResult = GetCustomMessageBoxResult();
        }

        // Hide the message box and return the result.
        await Dispatcher.InvokeAsync(() => Visibility = Visibility.Collapsed);
        return customMessageBoxResult;
    }

    /// <summary>Shows an overlay with standard buttons once the previous message is no longer visible.</summary>
    /// <param name="bbcode">The text. Use BBCode to style the text.</param>
    /// <param name="title">The heading, or an empty string for no heading.</param>
    /// <param name="button">The standard set of buttons. By default, only OK is shown.</param>
    /// <returns>A task that supplies the standard button result after the overlay hides.</returns>
    private async Task<MessageBoxResult> MessageBoxShow(
        string bbcode,
        string title = "",
        MessageBoxButton button = MessageBoxButton.OK)
    {
        // If message box is already shown wait for it to be actioned
        while (Visibility == Visibility.Visible)
        {
            await Task.Delay(MessagePollingDelayMilliseconds).ConfigureAwait(true);
        }

        await Dispatcher.InvokeAsync(() =>
        {
            MessageTitle.Text = title;
            MessageContent.Content = new BBCodeBlock { BBCode = bbcode, Margin = new(0, 0, 0, MessageContentBottomMargin), };
            Buttons.Clear();
            foreach (var button in GetButtons(button))
            {
                Buttons.Add(button);
            }

            Visibility = Visibility.Visible;
        });

        // Reset the result
        _messageBoxResult = MessageBoxResult.None;

        // Wait for response
        var messageBoxResult = GetMessageBoxResult();
        while (messageBoxResult == MessageBoxResult.None)
        {
            await Task.Delay(MessagePollingDelayMilliseconds).ConfigureAwait(true);
            messageBoxResult = GetMessageBoxResult();
        }

        // hide the message box and return result
        await Dispatcher.InvokeAsync(() => Visibility = Visibility.Collapsed);
        return messageBoxResult;
    }

    /// <summary>Creates up to ten custom buttons and sets the first as the default action.</summary>
    /// <param name="buttonLabels">The labels in the order they should appear.</param>
    /// <returns>The buttons in display order, each linked to its corresponding custom result.</returns>
    private List<Button> GetButtons(IReadOnlyList<string> buttonLabels)
    {
        var result = new List<Button>();
        var buttonDefinitions = new (ICommand? Command, Action<Button> Assign)[]
        {
            (_custom0Command, button => CustomButton0 = button),
            (_custom1Command, button => CustomButton1 = button),
            (_custom2Command, button => CustomButton2 = button),
            (_custom3Command, button => CustomButton3 = button),
            (_custom4Command, button => CustomButton4 = button),
            (_custom5Command, button => CustomButton5 = button),
            (_custom6Command, button => CustomButton6 = button),
            (_custom7Command, button => CustomButton7 = button),
            (_custom8Command, button => CustomButton8 = button),
            (_custom9Command, button => CustomButton9 = button),
        };

        for (var index = 0; index < Math.Min(buttonLabels.Count, buttonDefinitions.Length); index++)
        {
            var (command, assign) = buttonDefinitions[index];
            var button = CreateDialogButton(buttonLabels[index], result.Count == 0, false, command);
            assign(button);
            result.Add(button);
        }

        return result;
    }

    /// <summary>Selects the reusable buttons for a standard message request.</summary>
    /// <param name="button">The set of buttons requested by the caller.</param>
    /// <returns>The buttons in display order.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The requested button set is not supported.</exception>
    private List<Button> GetButtons(MessageBoxButton button) =>
        button switch
        {
            MessageBoxButton.OK => [OkButton],
            MessageBoxButton.OKCancel => [OkButton, CancelButton],
            MessageBoxButton.YesNo => [YesButton, NoButton],
            MessageBoxButton.YesNoCancel => [YesButton, NoButton, CancelButton],
            _ => throw new ArgumentOutOfRangeException(nameof(button), button, null),
        };

    /// <summary>Gets the current custom message box result.</summary>
    /// <returns>The current custom message box result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private CustomMessageBoxResult GetCustomMessageBoxResult() => _customMessageBoxResult;

    /// <summary>Gets the current message box result.</summary>
    /// <returns>The current message box result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private MessageBoxResult GetMessageBoxResult() => _messageBoxResult;
}

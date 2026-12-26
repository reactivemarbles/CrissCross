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

/// <summary>Shows the title, the message and the buttons of a <see cref="MessageBox"/>.</summary>
/// <remarks>A <see cref="MessageBox"/> creates its own root. Style this type to change how all message boxes look.</remarks>
[TemplatePart(Name = DialogButtons.PrimaryPart, Type = typeof(Button))]
[TemplatePart(Name = DialogButtons.SecondaryPart, Type = typeof(Button))]
[TemplatePart(Name = DialogButtons.ClosePart, Type = typeof(Button))]
[TemplatePart(Name = TitlePart, Type = typeof(FrameworkElement))]
[DebuggerDisplay("MessageBoxChrome: {Title}")]
public partial class MessageBoxChrome : WindowChrome
{
    /// <summary>Property for <see cref="ShowTitle"/>.</summary>
    public static readonly DependencyProperty ShowTitleProperty = DependencyProperty.Register(
        nameof(ShowTitle),
        typeof(bool),
        typeof(MessageBoxChrome),
        new(true, static (d, _) => ((MessageBoxChrome)d).UpdateButtons()));

    /// <summary>Property for <see cref="PrimaryButtonText"/>.</summary>
    public static readonly DependencyProperty PrimaryButtonTextProperty = DependencyProperty.Register(
        nameof(PrimaryButtonText),
        typeof(string),
        typeof(MessageBoxChrome),
        new(string.Empty, static (d, _) => ((MessageBoxChrome)d).UpdateButtons()));

    /// <summary>Property for <see cref="SecondaryButtonText"/>.</summary>
    public static readonly DependencyProperty SecondaryButtonTextProperty = DependencyProperty.Register(
        nameof(SecondaryButtonText),
        typeof(string),
        typeof(MessageBoxChrome),
        new(string.Empty, static (d, _) => ((MessageBoxChrome)d).UpdateButtons()));

    /// <summary>Property for <see cref="CloseButtonText"/>.</summary>
    public static readonly DependencyProperty CloseButtonTextProperty = DependencyProperty.Register(
        nameof(CloseButtonText),
        typeof(string),
        typeof(MessageBoxChrome),
        new("Close"));

    /// <summary>Property for <see cref="PrimaryButtonIcon"/>.</summary>
    public static readonly DependencyProperty PrimaryButtonIconProperty = DependencyProperty.Register(
        nameof(PrimaryButtonIcon),
        typeof(IconElement),
        typeof(MessageBoxChrome),
        new(null));

    /// <summary>Property for <see cref="SecondaryButtonIcon"/>.</summary>
    public static readonly DependencyProperty SecondaryButtonIconProperty = DependencyProperty.Register(
        nameof(SecondaryButtonIcon),
        typeof(IconElement),
        typeof(MessageBoxChrome),
        new(null));

    /// <summary>Property for <see cref="CloseButtonIcon"/>.</summary>
    public static readonly DependencyProperty CloseButtonIconProperty = DependencyProperty.Register(
        nameof(CloseButtonIcon),
        typeof(IconElement),
        typeof(MessageBoxChrome),
        new(null));

    /// <summary>Property for <see cref="PrimaryButtonAppearance"/>.</summary>
    public static readonly DependencyProperty PrimaryButtonAppearanceProperty = DependencyProperty.Register(
        nameof(PrimaryButtonAppearance),
        typeof(ControlAppearance),
        typeof(MessageBoxChrome),
        new(ControlAppearance.Primary));

    /// <summary>Property for <see cref="SecondaryButtonAppearance"/>.</summary>
    public static readonly DependencyProperty SecondaryButtonAppearanceProperty = DependencyProperty.Register(
        nameof(SecondaryButtonAppearance),
        typeof(ControlAppearance),
        typeof(MessageBoxChrome),
        new(ControlAppearance.Secondary));

    /// <summary>Property for <see cref="CloseButtonAppearance"/>.</summary>
    public static readonly DependencyProperty CloseButtonAppearanceProperty = DependencyProperty.Register(
        nameof(CloseButtonAppearance),
        typeof(ControlAppearance),
        typeof(MessageBoxChrome),
        new(ControlAppearance.Secondary));

    /// <summary>Property for <see cref="IsPrimaryButtonEnabled"/>.</summary>
    public static readonly DependencyProperty IsPrimaryButtonEnabledProperty = DependencyProperty.Register(
        nameof(IsPrimaryButtonEnabled),
        typeof(bool),
        typeof(MessageBoxChrome),
        new(true, static (d, _) => ((MessageBoxChrome)d).UpdateButtons()));

    /// <summary>Property for <see cref="IsSecondaryButtonEnabled"/>.</summary>
    public static readonly DependencyProperty IsSecondaryButtonEnabledProperty = DependencyProperty.Register(
        nameof(IsSecondaryButtonEnabled),
        typeof(bool),
        typeof(MessageBoxChrome),
        new(true, static (d, _) => ((MessageBoxChrome)d).UpdateButtons()));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(MessageBoxChrome),
        new(null));

    /// <summary>The name of the title in the template.</summary>
    private const string TitlePart = "PART_Title";

    /// <summary>The buttons of the message box.</summary>
    private DialogButtons? _buttons;

    /// <summary>Initializes a new instance of the <see cref="MessageBoxChrome"/> class.</summary>
    public MessageBoxChrome() => DefaultStyleKey = typeof(MessageBoxChrome);

    /// <summary>Gets the command that takes the clicked button and closes the message box.</summary>
    public IReactiveCommand? TemplateButtonCommand
    {
        get => (IReactiveCommand?)GetValue(TemplateButtonCommandProperty);
        internal set => SetValue(TemplateButtonCommandProperty, value);
    }

    /// <summary>Gets a value indicating whether the primary button is shown.</summary>
    private bool HasPrimaryButton => DialogButtons.IsShown(IsPrimaryButtonEnabled, PrimaryButtonText);

    /// <summary>Gets the message box button for a button of the template.</summary>
    /// <param name="button">The button of the template.</param>
    /// <returns>The message box button.</returns>
    internal static MessageBoxButton GetButton(ContentDialogButton button) => button switch
    {
        ContentDialogButton.Primary => MessageBoxButton.Primary,
        ContentDialogButton.Secondary => MessageBoxButton.Secondary,
        _ => MessageBoxButton.Close,
    };

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _buttons?.Detach();
        _buttons = new(GetTemplateChild, RunButtonCommand);
        _buttons.Attach();
        UpdateButtons();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyRoutedEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled)
        {
            return;
        }

        if (e.Key == Windows.System.VirtualKey.Enter && HasPrimaryButton)
        {
            e.Handled = true;
            RunButtonCommand(ContentDialogButton.Primary);
            return;
        }

        if (e.Key != Windows.System.VirtualKey.Escape)
        {
            return;
        }

        e.Handled = true;
        RunButtonCommand(ContentDialogButton.Close);
    }

    /// <summary>Runs the command with the clicked button.</summary>
    /// <param name="button">The clicked button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RunButtonCommand(ContentDialogButton button) =>
        (TemplateButtonCommand as ICommand)?.Execute(GetButton(button));

    /// <summary>Shows or hides the title and the buttons.</summary>
    private void UpdateButtons()
    {
        if (GetTemplateChild(TitlePart) is FrameworkElement title)
        {
            title.Visibility = ShowTitle ? Visibility.Visible : Visibility.Collapsed;
        }

        _buttons?.Update(HasPrimaryButton, DialogButtons.IsShown(IsSecondaryButtonEnabled, SecondaryButtonText));
    }
}

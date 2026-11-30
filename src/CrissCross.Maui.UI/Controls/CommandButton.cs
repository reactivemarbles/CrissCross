// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>A button that holds the progress state of a command, such as idle or executing, for styles and templates to show.</summary>
[System.Diagnostics.DebuggerDisplay("CommandButton: {State}")]
public class CommandButton : Button
{
    /// <summary>Bindable property for <see cref="State"/>.</summary>
    public static readonly BindableProperty StateProperty = BindableProperty.Create(
        nameof(State),
        typeof(CommandButtonState),
        typeof(CommandButton),
        CommandButtonState.Idle);

    /// <summary>Bindable property for <see cref="IsExecuting"/>.</summary>
    public static readonly BindableProperty IsExecutingProperty = BindableProperty.Create(
        nameof(IsExecuting),
        typeof(bool),
        typeof(CommandButton),
        false,
        propertyChanged: static (bindable, _, newValue) => OnIsExecutingChanged(bindable, newValue));

    /// <summary>Bindable property for <see cref="Progress"/>.</summary>
    public static readonly BindableProperty ProgressProperty = BindableProperty.Create(
        nameof(Progress),
        typeof(double?),
        typeof(CommandButton));

    /// <summary>Bindable property for <see cref="ExecutingText"/>.</summary>
    public static readonly BindableProperty ExecutingTextProperty = BindableProperty.Create(
        nameof(ExecutingText),
        typeof(string),
        typeof(CommandButton),
        "Working...");

    /// <summary>Bindable property for <see cref="ErrorText"/>.</summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(CommandButton));

    /// <summary>Gets or sets the command state of the button. The default is <see cref="CommandButtonState.Idle"/>.</summary>
    public CommandButtonState State
    {
        get => (CommandButtonState)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the command is running. The default is <see langword="false"/>.</summary>
    /// <remarks>Setting <see langword="true"/> changes <see cref="State"/> to executing. Setting <see langword="false"/> changes an executing state back to idle.
    /// Other states stay as they are.</remarks>
    public bool IsExecuting
    {
        get => (bool)GetValue(IsExecutingProperty);
        set => SetValue(IsExecutingProperty, value);
    }

    /// <summary>Gets or sets how much of the command is done, from 0.0 to 1.0, or <see langword="null"/> when unknown.</summary>
    public double? Progress
    {
        get => (double?)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    /// <summary>Gets or sets the text for templates to show while a command runs. The default is "Working...".</summary>
    public string? ExecutingText
    {
        get => (string?)GetValue(ExecutingTextProperty);
        set => SetValue(ExecutingTextProperty, value);
    }

    /// <summary>Gets or sets the text for templates to show when a command fails, or <see langword="null"/> for none.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Updates the button state when the running flag changes.</summary>
    /// <param name="bindable">The button whose flag changed. Other object types are ignored.</param>
    /// <param name="newValue">The new flag value.</param>
    private static void OnIsExecutingChanged(BindableObject bindable, object newValue)
    {
        if (bindable is not CommandButton button)
        {
            return;
        }

        if (newValue is true)
        {
            button.SetValue(StateProperty, CommandButtonState.Executing);
            return;
        }

        if (button.State != CommandButtonState.Executing)
        {
            return;
        }

        button.SetValue(StateProperty, CommandButtonState.Idle);
    }
}

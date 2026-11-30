// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using ReactiveUI;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>
/// Shows a short feedback message with an optional title and a "Dismiss" button, built from standard MAUI views.
/// The snackbar starts hidden. It does not hide itself after a delay.
/// </summary>
[System.Diagnostics.DebuggerDisplay("Snackbar: {IsShown}")]
public class Snackbar : ContentView
{
    /// <summary>Bindable property for <see cref="IsShown"/>.</summary>
    public static readonly BindableProperty IsShownProperty = CreateProperty(nameof(IsShown), false);

    /// <summary>Bindable property for <see cref="IsCloseButtonEnabled"/>.</summary>
    public static readonly BindableProperty IsCloseButtonEnabledProperty = CreateProperty(nameof(IsCloseButtonEnabled), true);

    /// <summary>Bindable property for <see cref="Title"/>.</summary>
    public static readonly BindableProperty TitleProperty = CreateProperty(nameof(Title), string.Empty);

    /// <summary>Bindable property for <see cref="Message"/>.</summary>
    public static readonly BindableProperty MessageProperty = CreateProperty(nameof(Message), string.Empty);

    /// <summary>Bindable property for <see cref="CloseCommand"/>.</summary>
    public static readonly BindableProperty CloseCommandProperty = CreateProperty<ICommand?>(nameof(CloseCommand), null);

    /// <summary>Spacing between title and message.</summary>
    private const double TextSpacing = 2;

    /// <summary>Displays the optional title.</summary>
    private readonly Label _title = new() { FontAttributes = FontAttributes.Bold };

    /// <summary>Displays the notification message.</summary>
    private readonly Label _message = new();

    /// <summary>Hosts the close action.</summary>
    private readonly Button _close = new() { Text = "Dismiss" };

    /// <summary>Initializes a new instance of the <see cref="Snackbar"/> class. <see cref="CloseCommand"/> starts as a command that hides the snackbar.</summary>
    public Snackbar()
    {
        var text = new VerticalStackLayout { Spacing = TextSpacing, Children = { _title, _message } };
        Content = new Grid { ColumnDefinitions = [new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)], Children = { text, _close } };
        Grid.SetColumn(_close, 1);
        CloseCommand = ReactiveCommand.Create(Hide);
        Refresh();
    }

    /// <summary>Gets or sets a value indicating whether the snackbar is visible. The default is <see langword="false"/>.</summary>
    public bool IsShown
    {
        get => (bool)GetValue(IsShownProperty);
        set => SetValue(IsShownProperty, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the close button may be shown. The default is <see langword="true"/>.
    /// The button is also hidden when <see cref="CloseCommand"/> is <see langword="null"/>.
    /// </summary>
    public bool IsCloseButtonEnabled
    {
        get => (bool)GetValue(IsCloseButtonEnabledProperty);
        set => SetValue(IsCloseButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets the optional title, shown in bold. The title is hidden when it is <see langword="null"/>, empty or only white space.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the message text. The default is empty. Screen readers receive the title and message together.</summary>
    public string? Message
    {
        get => (string?)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>
    /// Gets or sets the command that the close button runs. By default it is a reactive command that hides the snackbar.
    /// A replacement command must set <see cref="IsShown"/> to <see langword="false"/> itself if the snackbar should close.
    /// </summary>
    public ICommand? CloseCommand
    {
        get => (ICommand?)GetValue(CloseCommandProperty);
        set => SetValue(CloseCommandProperty, value);
    }

    /// <summary>Makes the snackbar visible.</summary>
    public void Show() => IsShown = true;

    /// <summary>Creates a bindable property that updates the snackbar's views when its value changes.</summary>
    /// <typeparam name="T">The property value type.</typeparam>
    /// <param name="name">The public property name.</param>
    /// <param name="defaultValue">The default value.</param>
    /// <returns>The bindable property definition.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static BindableProperty CreateProperty<T>(string name, T defaultValue) => BindableProperty.Create(
        name,
        typeof(T),
        typeof(Snackbar),
        defaultValue,
        propertyChanged: static (view, _, _) => ((Snackbar)view).Refresh());

    /// <summary>Copies the property values to the child views and updates the screen reader description.</summary>
    private void Refresh()
    {
        IsVisible = IsShown;
        _title.Text = Title;
        _title.IsVisible = !string.IsNullOrWhiteSpace(Title);
        _message.Text = Message;
        _close.Command = CloseCommand;
        _close.IsVisible = IsCloseButtonEnabled && CloseCommand is not null;
        SemanticProperties.SetDescription(this, $"{Title}: {Message}");
    }

    /// <summary>Hides the snackbar. The default close command calls this method.</summary>
    private void Hide() => IsShown = false;
}

// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Wraps a form input with a header, required marker, helper text, validation state and validation messages.</summary>
[System.Diagnostics.DebuggerDisplay("ReactiveFormField: {FieldState}")]
public class ReactiveFormField : ContentView
{
    /// <summary>Bindable property for <see cref="FieldState"/>.</summary>
    public static readonly BindableProperty FieldStateProperty = BindableProperty.Create(
        nameof(FieldState),
        typeof(FormFieldState),
        typeof(ReactiveFormField),
        FormFieldState.Normal,
        propertyChanged: static (view, _, value) => ((ReactiveFormField)view).State = (FormFieldState)value,
        coerceValue: static (_, value) => value ?? FormFieldState.Normal);

    /// <summary>Bindable property for <see cref="State"/>.</summary>
    public static readonly BindableProperty StateProperty = BindableProperty.Create(
        nameof(State),
        typeof(FormFieldState),
        typeof(ReactiveFormField),
        FormFieldState.Normal,
        propertyChanged: static (view, _, value) => ((ReactiveFormField)view).UpdateState((FormFieldState)value));

    /// <summary>Bindable property for <see cref="Header"/>.</summary>
    public static readonly BindableProperty HeaderProperty = CreateProperty<object?>(nameof(Header), null);

    /// <summary>Bindable property for <see cref="HelperText"/>.</summary>
    public static readonly BindableProperty HelperTextProperty = CreateProperty<string?>(nameof(HelperText), null);

    /// <summary>Bindable property for <see cref="FieldKey"/>.</summary>
    public static readonly BindableProperty FieldKeyProperty = CreateProperty<string?>(nameof(FieldKey), null);

    /// <summary>Bindable property for <see cref="Messages"/>.</summary>
    public static readonly BindableProperty MessagesProperty = CreateProperty<IEnumerable<ValidationMessage>?>(nameof(Messages), null);

    /// <summary>Bindable property for <see cref="IsRequired"/>.</summary>
    public static readonly BindableProperty IsRequiredProperty = CreateProperty(nameof(IsRequired), false);

    /// <summary>The space between rows of the field.</summary>
    private const double RowSpacing = 6;

    /// <summary>The width of the colored state bar beside the input.</summary>
    private const double StateRailWidth = 3;

    /// <summary>The resource key for the color of secondary field text.</summary>
    private const string MutedTextResource = "CrissCrossMutedTextColor";

    /// <summary>The resource key for the color of a focused input and of validation in progress.</summary>
    private const string AccentResource = "CrissCrossAccentColor";

    /// <summary>The view that holds the field header.</summary>
    private ContentView? _header;

    /// <summary>The label that marks the field as required.</summary>
    private Label? _required;

    /// <summary>The label that shows the helper text.</summary>
    private Label? _helper;

    /// <summary>The label that states the validation state in words, so that it does not rely on color.</summary>
    private Label? _status;

    /// <summary>The colored state bar beside the input.</summary>
    private BoxView? _rail;

    /// <summary>The layout that holds the validation messages.</summary>
    private VerticalStackLayout? _messages;

    /// <summary>Initializes a new instance of the <see cref="ReactiveFormField"/> class.</summary>
    public ReactiveFormField() => ControlTemplate = new(CreateTemplate);

    /// <summary>Gets or sets the validation state of the field. It stays equal to <see cref="State"/>, and <see langword="null"/> becomes normal.</summary>
    public FormFieldState? FieldState
    {
        get => (FormFieldState?)GetValue(FieldStateProperty);
        set => SetValue(FieldStateProperty, value ?? FormFieldState.Normal);
    }

    /// <summary>Gets or sets the validation state, which sets the status text and color. The default is <see cref="FormFieldState.Normal"/>.</summary>
    public FormFieldState State
    {
        get => (FormFieldState)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets the field header. A view is shown as it is, other objects are shown as bold text, and <see langword="null"/> hides the header.</summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets or sets the help text shown below the input. It is hidden when null or blank.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Gets or sets the key that identifies the field for validation. It is also part of the accessibility description.</summary>
    public string? FieldKey
    {
        get => (string?)GetValue(FieldKeyProperty);
        set => SetValue(FieldKeyProperty, value);
    }

    /// <summary>Gets or sets the validation messages shown for this field, colored by severity. Assign a new collection to show changes.</summary>
    public IEnumerable<ValidationMessage>? Messages
    {
        get => (IEnumerable<ValidationMessage>?)GetValue(MessagesProperty);
        set => SetValue(MessagesProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether input is required. When <see langword="true"/>, the field shows "Required".</summary>
    public bool IsRequired
    {
        get => (bool)GetValue(IsRequiredProperty);
        set => SetValue(IsRequiredProperty, value);
    }

    /// <summary>Creates a bindable property that updates the field when its value changes.</summary>
    /// <typeparam name="T">The property value type.</typeparam>
    /// <param name="name">The property name.</param>
    /// <param name="defaultValue">The initial value.</param>
    /// <returns>The new bindable property.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static BindableProperty CreateProperty<T>(string name, T defaultValue) => BindableProperty.Create(
        name,
        typeof(T),
        typeof(ReactiveFormField),
        defaultValue,
        propertyChanged: static (view, _, _) => ((ReactiveFormField)view).Refresh());

    /// <summary>Creates the template with a place for the input and the labels around it.</summary>
    /// <returns>The root layout of the template.</returns>
    private VerticalStackLayout CreateTemplate()
    {
        _header = new();
        _required = new() { Text = "Required" };
        _helper = new();
        _status = new();
        _rail = new() { WidthRequest = StateRailWidth };
        _messages = new() { Spacing = RowSpacing };
        _required.SetDynamicResource(Label.TextColorProperty, MutedTextResource);
        _helper.SetDynamicResource(Label.TextColorProperty, MutedTextResource);
        var presenter = new ContentPresenter();
        var input = new Grid { ColumnSpacing = RowSpacing, ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star)], Children = { _rail, presenter } };
        Grid.SetColumn(presenter, 1);
        var layout = new VerticalStackLayout { Spacing = RowSpacing, Children = { _header, _required, input, _helper, _status, _messages } };
        Refresh();
        return layout;
    }

    /// <summary>Copies a new state to <see cref="FieldState"/> and updates the field.</summary>
    /// <param name="state">The new state.</param>
    private void UpdateState(FormFieldState state)
    {
        SetValue(FieldStateProperty, state);
        Refresh();
    }

    /// <summary>Updates the labels, state, messages and accessibility description. It does nothing before the template exists.</summary>
    private void Refresh()
    {
        if (_header is null || _required is null || _helper is null || _status is null || _rail is null || _messages is null)
        {
            return;
        }

        _header.Content = Header as View ?? new Label { Text = Header?.ToString(), FontAttributes = FontAttributes.Bold };
        _header.IsVisible = Header is not null;
        _required.IsVisible = IsRequired;
        _helper.Text = HelperText;
        _helper.IsVisible = !string.IsNullOrWhiteSpace(HelperText);
        RefreshStatus(_status, _rail);
        RefreshMessages(_messages);
        SemanticProperties.SetDescription(this, $"{FieldKey} {Header} {(IsRequired ? "Required" : string.Empty)} {_status.Text} {HelperText}".Trim());
    }

    /// <summary>Sets the status text and the colors that match the validation state.</summary>
    /// <param name="status">The status label.</param>
    /// <param name="rail">The state bar beside the input.</param>
    private void RefreshStatus(Label status, BoxView rail)
    {
        var (text, stateResource) = State switch
        {
            FormFieldState.Focused => ("Focused", AccentResource),
            FormFieldState.Valid => ("Valid", "CrissCrossSuccessColor"),
            FormFieldState.Warning => ("Warning", "CrissCrossCautionColor"),
            FormFieldState.Invalid => ("Invalid", "CrissCrossDangerColor"),
            FormFieldState.Pending => ("Validating…", AccentResource),
            _ => (string.Empty, "CrissCrossBorderColor"),
        };
        status.Text = text;
        status.IsVisible = State != FormFieldState.Normal;
        status.SetDynamicResource(Label.TextColorProperty, stateResource);
        rail.SetDynamicResource(BoxView.ColorProperty, stateResource);
    }

    /// <summary>Rebuilds the validation message labels from <see cref="Messages"/>.</summary>
    /// <param name="messages">The layout that holds the message labels.</param>
    private void RefreshMessages(VerticalStackLayout messages)
    {
        messages.Children.Clear();
        foreach (var message in Messages ?? [])
        {
            var label = new Label { Text = message.Message };
            var resource = message.Severity switch
            {
                ValidationSeverity.Error => "CrissCrossDangerColor",
                ValidationSeverity.Warning => "CrissCrossCautionColor",
                ValidationSeverity.Success => "CrissCrossSuccessColor",
                ValidationSeverity.Pending => AccentResource,
                _ => MutedTextResource,
            };
            label.SetDynamicResource(Label.TextColorProperty, resource);
            messages.Children.Add(label);
        }

        messages.IsVisible = messages.Children.Count > 0;
    }
}

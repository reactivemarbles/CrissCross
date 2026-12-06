// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Shows properties in categories and lets the user edit them. You describe each property with a descriptor, so heavy reflection is not needed.</summary>
[System.Diagnostics.DebuggerDisplay("PropertyGridLite: {PropertyGridState}")]
public class PropertyGridLite : ContentView
{
    /// <summary>Bindable property for <see cref="PropertyGridState"/>.</summary>
    public static readonly BindableProperty PropertyGridStateProperty = BindableProperty.Create(
        nameof(PropertyGridState),
        typeof(PropertyGridState),
        typeof(PropertyGridLite),
        propertyChanged: static (bindable, _, newValue) => OnPropertyGridStateChanged(bindable, newValue));

    /// <summary>Bindable property for <see cref="UpdatePropertyCommand"/>.</summary>
    public static readonly BindableProperty UpdatePropertyCommandProperty = BindableProperty.Create(
        nameof(UpdatePropertyCommand),
        typeof(ICommand),
        typeof(PropertyGridLite),
        propertyChanged: static (bindable, _, _) => OnCommandChanged(bindable));

    /// <summary>Bindable property for <see cref="CommitChangesCommand"/>.</summary>
    public static readonly BindableProperty CommitChangesCommandProperty = BindableProperty.Create(
        nameof(CommitChangesCommand),
        typeof(ICommand),
        typeof(PropertyGridLite),
        propertyChanged: static (bindable, _, _) => OnCommandChanged(bindable));

    /// <summary>Bindable property for <see cref="SearchText"/>.</summary>
    public static readonly BindableProperty SearchTextProperty = BindableProperty.Create(
        nameof(SearchText),
        typeof(string),
        typeof(PropertyGridLite),
        propertyChanged: static (bindable, _, _) => OnSearchTextChanged(bindable));

    /// <summary>The resource key for the text color.</summary>
    private const string TextColorResourceKey = "CrissCrossTextColor";

    /// <summary>The resource key for the accent color.</summary>
    private const string AccentColorResourceKey = "CrissCrossAccentColor";

    /// <summary>The resource key for the color of text on accent surfaces.</summary>
    private const string AccentTextColorResourceKey = "CrissCrossAccentTextColor";

    /// <summary>The resource key for the color of warning text.</summary>
    private const string WarningTextColorResourceKey = "CrissCrossWarningTextColor";

    /// <summary>The left and right padding of an action button.</summary>
    private const double ActionPaddingHorizontal = 10D;

    /// <summary>The top and bottom padding of an action button.</summary>
    private const double ActionPaddingVertical = 6D;

    /// <summary>The smallest width of an action button.</summary>
    private const double ActionMinimumWidth = 120D;

    /// <summary>The space between the main parts of the grid and between categories.</summary>
    private const double RootSpacing = 12D;

    /// <summary>The top and bottom padding of the grid.</summary>
    private const double RootPaddingVertical = 4D;

    /// <summary>The space between items in a category.</summary>
    private const double GroupSpacing = 8D;

    /// <summary>The top and bottom padding of a category.</summary>
    private const double GroupPaddingVertical = 4D;

    /// <summary>The space between items in a property row.</summary>
    private const double DescriptorSpacing = 4D;

    /// <summary>The top and bottom padding of a property row.</summary>
    private const double DescriptorPaddingVertical = 4D;

    /// <summary>The edited property descriptors, by property key.</summary>
    private readonly Dictionary<string, PropertyDescriptorModel> _editedDescriptors = [];

    /// <summary>The label that summarizes the property grid.</summary>
    private readonly Label _summaryLabel = CreateLabel("No properties", FontAttributes.Bold);

    /// <summary>The layout that holds the categories and their editors.</summary>
    private readonly VerticalStackLayout _groupHost = new() { Spacing = RootSpacing };

    /// <summary>The button that commits the edits.</summary>
    private readonly Button _commitButton = CreateActionButton("Commit changes");

    /// <summary>Initializes a new instance of the <see cref="PropertyGridLite"/> class.</summary>
    public PropertyGridLite()
    {
        CommitCommand = new GridCommand(CommitChanges, CanCommitChanges);
        Content = CreateLayout();
        ApplyState(new());
    }

    /// <summary>Gets or sets the state that lists the properties to show, or <see langword="null"/> for none. A new value discards earlier edits.</summary>
    public PropertyGridState? PropertyGridState
    {
        get => (PropertyGridState?)GetValue(PropertyGridStateProperty);
        set => SetValue(PropertyGridStateProperty, value);
    }

    /// <summary>Gets or sets the command used to commit changes when <see cref="CommitChangesCommand"/> is <see langword="null"/>.</summary>
    public ICommand? UpdatePropertyCommand
    {
        get => (ICommand?)GetValue(UpdatePropertyCommandProperty);
        set => SetValue(UpdatePropertyCommandProperty, value);
    }

    /// <summary>Gets or sets the command that commits edits. It receives the grid state with the edited values.</summary>
    public ICommand? CommitChangesCommand
    {
        get => (ICommand?)GetValue(CommitChangesCommandProperty);
        set => SetValue(CommitChangesCommandProperty, value);
    }

    /// <summary>Gets or sets the text used to filter the visible properties. When <see langword="null"/>, the search text of the state is used.</summary>
    public string? SearchText
    {
        get => (string?)GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>Gets the command that runs <see cref="CommitChanges"/>.</summary>
    public ICommand CommitCommand { get; }

    /// <summary>Changes the value of a property. It records the edit, runs the set-value command of the descriptor if possible and rebuilds the grid.</summary>
    /// <param name="descriptorKey">The key of the property descriptor.</param>
    /// <param name="value">The new value, which may be null.</param>
    /// <returns><c>true</c> when the property exists and can be edited; otherwise, <c>false</c>.</returns>
    public bool EditProperty(string descriptorKey, object? value)
    {
        var descriptor = PropertyGridState?.GetDescriptor(descriptorKey);
        if (descriptor is not { CanEdit: true })
        {
            return false;
        }

        var updatedDescriptor = descriptor.WithValue(value);
        _editedDescriptors[updatedDescriptor.Key] = updatedDescriptor;
        ExecuteSetValueCommand(updatedDescriptor);
        ApplyState(CreateCurrentState());
        return true;
    }

    /// <summary>Commits the edits with <see cref="CommitChangesCommand"/>, or with <see cref="UpdatePropertyCommand"/> when the first is not set.</summary>
    /// <returns><c>true</c> when a command ran; <c>false</c> when the state cannot be committed or no command can run.</returns>
    public bool CommitChanges()
    {
        var state = CreateCurrentState();
        if (!state.CanCommit)
        {
            return false;
        }

        var command = CommitChangesCommand ?? UpdatePropertyCommand;
        if (command?.CanExecute(state) != true)
        {
            return false;
        }

        command.Execute(state);
        return true;
    }

    /// <summary>Builds a grid state that includes the edited values and the search text.</summary>
    /// <returns>The new state, or an empty state when <see cref="PropertyGridState"/> is <see langword="null"/>.</returns>
    public PropertyGridState CreateCurrentState()
    {
        var state = PropertyGridState;
        if (state is null)
        {
            return new();
        }

        var descriptors = new List<PropertyDescriptorModel>(state.Descriptors.Count);
        foreach (var descriptor in state.Descriptors)
        {
            descriptors.Add(_editedDescriptors.TryGetValue(descriptor.Key, out var editedDescriptor) ? editedDescriptor : descriptor);
        }

        return new(descriptors, SearchText ?? state.SearchText, state.IsCommitting);
    }

    /// <summary>Creates a label that uses the theme text color.</summary>
    /// <param name="text">The label text.</param>
    /// <param name="fontAttributes">The font attributes.</param>
    /// <returns>The configured label.</returns>
    private static Label CreateLabel(string text, FontAttributes fontAttributes)
    {
        var label = new Label { Text = text, FontAttributes = fontAttributes, VerticalTextAlignment = TextAlignment.Center };
        label.SetDynamicResource(Label.TextColorProperty, TextColorResourceKey);
        return label;
    }

    /// <summary>Creates an action button that uses the theme accent colors.</summary>
    /// <param name="text">The button text.</param>
    /// <returns>The configured button.</returns>
    private static Button CreateActionButton(string text)
    {
        var button = new Button { Text = text, Padding = new(ActionPaddingHorizontal, ActionPaddingVertical), MinimumWidthRequest = ActionMinimumWidth };
        button.SetDynamicResource(Button.BackgroundColorProperty, AccentColorResourceKey);
        button.SetDynamicResource(Button.TextColorProperty, AccentTextColorResourceKey);
        return button;
    }

    /// <summary>Discards edits and rebuilds the grid when the state changes.</summary>
    /// <param name="bindable">The grid whose state changed. Other object types are ignored.</param>
    /// <param name="newValue">The new state, which may be null.</param>
    private static void OnPropertyGridStateChanged(BindableObject bindable, object? newValue)
    {
        if (bindable is not PropertyGridLite grid)
        {
            return;
        }

        grid._editedDescriptors.Clear();
        grid.ApplyState(newValue as PropertyGridState ?? new());
    }

    /// <summary>Updates the commit button when a command property changes.</summary>
    /// <param name="bindable">The grid whose command changed. Other object types are ignored.</param>
    private static void OnCommandChanged(BindableObject bindable)
    {
        if (bindable is not PropertyGridLite grid)
        {
            return;
        }

        grid.RaiseCommandAvailability();
    }

    /// <summary>Rebuilds the grid when the search text changes.</summary>
    /// <param name="bindable">The grid whose search text changed. Other object types are ignored.</param>
    private static void OnSearchTextChanged(BindableObject bindable)
    {
        if (bindable is not PropertyGridLite grid)
        {
            return;
        }

        grid.ApplyState(grid.CreateCurrentState());
    }

    /// <summary>Adds a warning label to a property row for each validation message.</summary>
    /// <param name="row">The property row.</param>
    /// <param name="descriptor">The property descriptor.</param>
    private static void AddValidationMessages(VerticalStackLayout row, PropertyDescriptorModel descriptor)
    {
        foreach (var message in descriptor.ValidationMessages)
        {
            var label = CreateLabel(message.DisplayText, FontAttributes.Italic);
            label.SetDynamicResource(Label.TextColorProperty, WarningTextColorResourceKey);
            SemanticProperties.SetDescription(label, message.DisplayText);
            row.Children.Add(label);
        }
    }

    /// <summary>Runs the set-value command of a descriptor, if it has one that can run.</summary>
    /// <param name="descriptor">The updated property descriptor.</param>
    private static void ExecuteSetValueCommand(PropertyDescriptorModel descriptor)
    {
        if (descriptor.SetValueCommand?.CanExecute(descriptor) != true)
        {
            return;
        }

        descriptor.SetValueCommand.Execute(descriptor);
    }

    /// <summary>Finds the position of a value in the choices of a property.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <param name="value">The value to find.</param>
    /// <returns>The zero-based position, or -1 when the value is not a choice.</returns>
    private static int FindChoiceIndex(PropertyDescriptorModel descriptor, object? value)
    {
        for (var index = 0; index < descriptor.Choices.Count; index++)
        {
            if (Equals(descriptor.Choices[index], value))
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>Creates a label that shows a value that cannot be edited.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The value label.</returns>
    private static Label CreateReadOnlyPresenter(PropertyDescriptorModel descriptor)
    {
        var label = CreateLabel(descriptor.ValueDisplayText, FontAttributes.Italic);
        SemanticProperties.SetDescription(label, $"{descriptor.DisplayName} read only");
        return label;
    }

    /// <summary>Creates a button that runs the set-value command of a property.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The command button.</returns>
    private static Button CreateCommandPresenter(PropertyDescriptorModel descriptor)
    {
        var button = CreateActionButton(descriptor.DisplayName);
        button.Command = descriptor.SetValueCommand;
        button.CommandParameter = descriptor;
        button.IsEnabled = descriptor.SetValueCommand?.CanExecute(descriptor) == true;
        return button;
    }

    /// <summary>Creates the grid layout with the summary, categories and commit button.</summary>
    /// <returns>The grid layout.</returns>
    private VerticalStackLayout CreateLayout()
    {
        var root = new VerticalStackLayout { Spacing = RootSpacing, Padding = new(0D, RootPaddingVertical) };
        root.Children.Add(_summaryLabel);
        root.Children.Add(_groupHost);
        root.Children.Add(_commitButton);
        return root;
    }

    /// <summary>Rebuilds the summary, categories, button and accessibility description for a state.</summary>
    /// <param name="state">The grid state.</param>
    private void ApplyState(PropertyGridState state)
    {
        _groupHost.Children.Clear();
        _summaryLabel.Text = state.SummaryText;
        foreach (var group in state.Categories)
        {
            _groupHost.Children.Add(CreateGroupPresenter(group));
        }

        RaiseCommandAvailability();
        SemanticProperties.SetDescription(this, _summaryLabel.Text);
    }

    /// <summary>Creates the view of a category, with its name and property rows.</summary>
    /// <param name="group">The group of property descriptors.</param>
    /// <returns>The category view.</returns>
    private VerticalStackLayout CreateGroupPresenter(PropertyDescriptorGroup group)
    {
        var container = new VerticalStackLayout { Spacing = GroupSpacing, Padding = new(0D, GroupPaddingVertical) };
        container.Children.Add(CreateLabel(group.Name, FontAttributes.Bold));
        foreach (var descriptor in group.Descriptors)
        {
            container.Children.Add(CreateDescriptorPresenter(descriptor));
        }

        SemanticProperties.SetDescription(container, group.Name);
        return container;
    }

    /// <summary>Creates a row with the name, value view and validation messages of a property.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The property row.</returns>
    private VerticalStackLayout CreateDescriptorPresenter(PropertyDescriptorModel descriptor)
    {
        var row = new VerticalStackLayout { Spacing = DescriptorSpacing, Padding = new(0D, DescriptorPaddingVertical) };
        row.Children.Add(CreateLabel(descriptor.DisplayName, FontAttributes.None));
        row.Children.Add(CreateValuePresenter(descriptor));
        AddValidationMessages(row, descriptor);
        SemanticProperties.SetDescription(row, $"{descriptor.DisplayName}: {descriptor.ValueDisplayText}");
        return row;
    }

    /// <summary>Creates a read-only label, or the editor that matches the editor kind of a property.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The value view.</returns>
    private View CreateValuePresenter(PropertyDescriptorModel descriptor) => !descriptor.CanEdit
        ? CreateReadOnlyPresenter(descriptor)
        : descriptor.EditorKind switch
        {
            PropertyEditorKind.Boolean => CreateBooleanEditor(descriptor),
            PropertyEditorKind.Enum => CreateChoiceEditor(descriptor),
            PropertyEditorKind.Date or PropertyEditorKind.DateTime => CreateDateEditor(descriptor),
            PropertyEditorKind.Command => CreateCommandPresenter(descriptor),
            PropertyEditorKind.Number => CreateTextEditor(descriptor, Keyboard.Numeric),
            _ => CreateTextEditor(descriptor, Keyboard.Text),
        };

    /// <summary>Creates a text box that edits the property as text.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <param name="keyboard">The keyboard type.</param>
    /// <returns>The editor.</returns>
    private Entry CreateTextEditor(PropertyDescriptorModel descriptor, Keyboard keyboard)
    {
        var entry = new Entry { Text = descriptor.ValueDisplayText, Keyboard = keyboard };
        entry.SetDynamicResource(Entry.TextColorProperty, TextColorResourceKey);
        entry.TextChanged += (_, args) => _ = EditProperty(descriptor.Key, args.NewTextValue);
        return entry;
    }

    /// <summary>Creates an on and off switch for a true or false property.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The editor.</returns>
    private Switch CreateBooleanEditor(PropertyDescriptorModel descriptor)
    {
        var toggle = new Switch { IsToggled = descriptor.Value is true };
        toggle.Toggled += (_, args) => _ = EditProperty(descriptor.Key, args.Value);
        return toggle;
    }

    /// <summary>Creates a list for choosing one of the listed values of a property.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The editor.</returns>
    private Picker CreateChoiceEditor(PropertyDescriptorModel descriptor)
    {
        var picker = new Picker { Title = descriptor.DisplayName };
        picker.SetDynamicResource(Picker.TextColorProperty, TextColorResourceKey);
        foreach (var choice in descriptor.Choices)
        {
            picker.Items.Add(Convert.ToString(choice, CultureInfo.InvariantCulture) ?? string.Empty);
        }

        picker.SelectedIndex = FindChoiceIndex(descriptor, descriptor.Value);
        picker.SelectedIndexChanged += (_, _) => ApplySelectedChoice(descriptor, picker);
        return picker;
    }

    /// <summary>Creates a date picker, which shows today when the property has no date value.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The editor.</returns>
    private DatePicker CreateDateEditor(PropertyDescriptorModel descriptor)
    {
        var datePicker = new DatePicker { Date = descriptor.Value is DateTime date ? date : DateTime.Today };
        datePicker.SetDynamicResource(DatePicker.TextColorProperty, TextColorResourceKey);
        datePicker.DateSelected += (_, args) => _ = EditProperty(descriptor.Key, args.NewDate);
        return datePicker;
    }

    /// <summary>Edits the property with the value chosen in the list. An invalid selection is ignored.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <param name="picker">The value list.</param>
    private void ApplySelectedChoice(PropertyDescriptorModel descriptor, Picker picker)
    {
        if (picker.SelectedIndex < 0 || picker.SelectedIndex >= descriptor.Choices.Count)
        {
            return;
        }

        _ = EditProperty(descriptor.Key, descriptor.Choices[picker.SelectedIndex]);
    }

    /// <summary>Checks whether the edits can be committed.</summary>
    /// <returns><c>true</c> when the state allows a commit; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool CanCommitChanges() => CreateCurrentState().CanCommit;

    /// <summary>Updates the command, command parameter and enabled state of the commit button.</summary>
    private void RefreshCommandTarget()
    {
        var state = CreateCurrentState();
        var command = CommitChangesCommand ?? UpdatePropertyCommand;
        _commitButton.Command = command;
        _commitButton.CommandParameter = state;
        _commitButton.IsEnabled = state.CanCommit && command?.CanExecute(state) == true;
    }

    /// <summary>Updates the commit button and tells command listeners that availability may have changed.</summary>
    private void RaiseCommandAvailability()
    {
        RefreshCommandTarget();
        (CommitCommand as GridCommand)?.RaiseCanExecuteChanged();
    }

    /// <summary>A command that runs a grid action.</summary>
    /// <param name="execute">The action to run.</param>
    /// <param name="canExecute">The check that says whether the action may run.</param>
    private sealed class GridCommand(Func<bool> execute, Func<bool> canExecute) : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => canExecute();

        /// <inheritdoc />
        public void Execute(object? parameter) => _ = execute();

        /// <summary>Raises <see cref="CanExecuteChanged"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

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

/// <summary>Shows editors for a set of data filters. A descriptor describes one field that the user can filter.</summary>
[System.Diagnostics.DebuggerDisplay("DataFilterPanel: {FilterPanelState}")]
public class DataFilterPanel : ContentView
{
    /// <summary>Bindable property for <see cref="FilterPanelState"/>.</summary>
    public static readonly BindableProperty FilterPanelStateProperty = BindableProperty.Create(
        nameof(FilterPanelState),
        typeof(DataFilterPanelState),
        typeof(DataFilterPanel),
        propertyChanged: static (bindable, _, newValue) => OnFilterPanelStateChanged(bindable, newValue));

    /// <summary>Bindable property for <see cref="ApplyFiltersCommand"/>.</summary>
    public static readonly BindableProperty ApplyFiltersCommandProperty = BindableProperty.Create(
        nameof(ApplyFiltersCommand),
        typeof(ICommand),
        typeof(DataFilterPanel),
        propertyChanged: static (bindable, _, _) => OnCommandChanged(bindable));

    /// <summary>Bindable property for <see cref="ClearFiltersCommand"/>.</summary>
    public static readonly BindableProperty ClearFiltersCommandProperty = BindableProperty.Create(
        nameof(ClearFiltersCommand),
        typeof(ICommand),
        typeof(DataFilterPanel),
        propertyChanged: static (bindable, _, _) => OnCommandChanged(bindable));

    /// <summary>Bindable property for <see cref="SearchText"/>.</summary>
    public static readonly BindableProperty SearchTextProperty = BindableProperty.Create(nameof(SearchText), typeof(string), typeof(DataFilterPanel));

    /// <summary>Bindable property for <see cref="ResultCount"/>.</summary>
    public static readonly BindableProperty ResultCountProperty = BindableProperty.Create(nameof(ResultCount), typeof(int?), typeof(DataFilterPanel));

    /// <summary>Bindable property for <see cref="SubmittedQueryState"/>.</summary>
    public static readonly BindableProperty SubmittedQueryStateProperty = BindableProperty.Create(nameof(SubmittedQueryState), typeof(SearchQueryState), typeof(DataFilterPanel));

    /// <summary>The resource key for the text color.</summary>
    private const string TextColorResourceKey = "CrissCrossTextColor";

    /// <summary>The resource key for the accent color.</summary>
    private const string AccentColorResourceKey = "CrissCrossAccentColor";

    /// <summary>The resource key for the color of text on accent surfaces.</summary>
    private const string AccentTextColorResourceKey = "CrissCrossAccentTextColor";

    /// <summary>The left and right padding of an action button.</summary>
    private const double ActionPaddingHorizontal = 10D;

    /// <summary>The top and bottom padding of an action button.</summary>
    private const double ActionPaddingVertical = 6D;

    /// <summary>The smallest width of an action button.</summary>
    private const double ActionMinimumWidth = 112D;

    /// <summary>The space between the main parts of the panel.</summary>
    private const double RootSpacing = 12D;

    /// <summary>The top and bottom padding of the panel.</summary>
    private const double RootPaddingVertical = 4D;

    /// <summary>The space between action buttons.</summary>
    private const double ActionSpacing = 8D;

    /// <summary>The space between filter rows.</summary>
    private const double DescriptorHostSpacing = 10D;

    /// <summary>The space between items in a filter row.</summary>
    private const double DescriptorRowSpacing = 4D;

    /// <summary>The top and bottom padding of a filter row.</summary>
    private const double DescriptorRowPaddingVertical = 4D;

    /// <summary>The editor values waiting to be applied, by descriptor key.</summary>
    private readonly Dictionary<string, object?> _editedValues = [];

    /// <summary>The selected filter operators, by descriptor key. An operator is the comparison that a filter uses.</summary>
    private readonly Dictionary<string, FilterOperator> _selectedOperators = [];

    /// <summary>The label that shows the filter summary.</summary>
    private readonly Label _summaryLabel = CreateLabel("No filters", FontAttributes.Bold);

    /// <summary>The layout that holds the filter rows.</summary>
    private readonly VerticalStackLayout _descriptorHost = new() { Spacing = DescriptorHostSpacing };

    /// <summary>The button that applies the filters.</summary>
    private readonly Button _applyButton = CreateActionButton("Apply filters");

    /// <summary>The button that clears the filters.</summary>
    private readonly Button _clearButton = CreateActionButton("Clear filters");

    /// <summary>Initializes a new instance of the <see cref="DataFilterPanel"/> class.</summary>
    public DataFilterPanel()
    {
        ApplyCommand = new PanelCommand(ApplyFilters, CanApplyFilters);
        ClearCommand = new PanelCommand(ClearFilters, CanClearFilters);
        _applyButton.Clicked += (_, _) => SubmittedQueryState = CreateQueryState();
        _clearButton.Clicked += (_, _) => SubmittedQueryState = new(SearchText, submittedText: SearchText, resultCount: ResultCount);
        Content = CreateLayout();
        ApplyState(null);
    }

    /// <summary>Gets or sets the filter state that the panel shows, or <see langword="null"/> for none.</summary>
    /// <remarks>Setting a new state replaces pending edits with the expression values or default values of the state.</remarks>
    public DataFilterPanelState? FilterPanelState
    {
        get => (DataFilterPanelState?)GetValue(FilterPanelStateProperty);
        set => SetValue(FilterPanelStateProperty, value);
    }

    /// <summary>Gets or sets the command that applies filters. It receives a <see cref="SearchQueryState"/> built from the editors.</summary>
    public ICommand? ApplyFiltersCommand
    {
        get => (ICommand?)GetValue(ApplyFiltersCommandProperty);
        set => SetValue(ApplyFiltersCommandProperty, value);
    }

    /// <summary>Gets or sets the command run when filters are cleared. It receives the filter panel state.</summary>
    public ICommand? ClearFiltersCommand
    {
        get => (ICommand?)GetValue(ClearFiltersCommandProperty);
        set => SetValue(ClearFiltersCommandProperty, value);
    }

    /// <summary>Gets or sets the search text to include in each query state that the panel builds.</summary>
    public string? SearchText
    {
        get => (string?)GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>Gets or sets the number of results to include in each query state, or <see langword="null"/> when unknown.</summary>
    public int? ResultCount
    {
        get => (int?)GetValue(ResultCountProperty);
        set => SetValue(ResultCountProperty, value);
    }

    /// <summary>Gets or sets the latest query state produced by applying or clearing the filters.</summary>
    public SearchQueryState? SubmittedQueryState
    {
        get => (SearchQueryState?)GetValue(SubmittedQueryStateProperty);
        set => SetValue(SubmittedQueryStateProperty, value);
    }

    /// <summary>Gets the command that runs <see cref="ApplyFilters"/>.</summary>
    public ICommand ApplyCommand { get; }

    /// <summary>Gets the command that runs <see cref="ClearFilters"/>.</summary>
    public ICommand ClearCommand { get; }

    /// <summary>Stores a value for a filter, ready to be applied.</summary>
    /// <param name="descriptorKey">The key of the filter descriptor.</param>
    /// <param name="value">The new value, which may be null.</param>
    /// <returns><c>true</c> when the descriptor exists; otherwise, <c>false</c>.</returns>
    public bool SetFilterValue(string descriptorKey, object? value)
    {
        var descriptor = FilterPanelState?.GetDescriptor(descriptorKey);
        if (descriptor is null)
        {
            return false;
        }

        _editedValues[descriptor.Key] = value;
        RaiseCommandAvailability();
        return true;
    }

    /// <summary>Builds a query state from the editor values, stores it in <see cref="SubmittedQueryState"/> and runs <see cref="ApplyFiltersCommand"/>.</summary>
    /// <returns><c>true</c> when the command ran; <c>false</c> when there is no command or it cannot run.</returns>
    public bool ApplyFilters()
    {
        var queryState = CreateQueryState();
        SubmittedQueryState = queryState;
        if (ApplyFiltersCommand?.CanExecute(queryState) != true)
        {
            return false;
        }

        ApplyFiltersCommand.Execute(queryState);
        return true;
    }

    /// <summary>Discards pending edits, stores a query state without filters, rebuilds the editors and runs <see cref="ClearFiltersCommand"/> with the filter state.</summary>
    /// <returns><c>true</c> when the command ran; <c>false</c> when there is no command or it cannot run.</returns>
    public bool ClearFilters()
    {
        var state = FilterPanelState;
        _editedValues.Clear();
        SubmittedQueryState = new(SearchText, submittedText: SearchText, resultCount: ResultCount);
        ApplyState(state);
        if (ClearFiltersCommand?.CanExecute(state) != true)
        {
            return false;
        }

        ClearFiltersCommand.Execute(state);
        return true;
    }

    /// <summary>Builds a query state from the editor values, <see cref="SearchText"/> and <see cref="ResultCount"/>.</summary>
    /// <returns>The new query state.</returns>
    public SearchQueryState CreateQueryState()
    {
        var state = CreateEditedState();
        return state.ToSearchQueryState(SearchText, ResultCount);
    }

    /// <summary>Builds a filter state with one expression for each descriptor, using the editor values and selected operators.</summary>
    /// <returns>The edited filter state, or an empty state when <see cref="FilterPanelState"/> is <see langword="null"/>.</returns>
    public DataFilterPanelState CreateEditedState()
    {
        var state = FilterPanelState;
        if (state is null)
        {
            return new();
        }

        var expressions = new List<FilterExpression>();
        foreach (var descriptor in state.Descriptors)
        {
            var value = GetEditorValue(descriptor, state);
            var selectedOperator = _selectedOperators.TryGetValue(descriptor.Key, out var @operator) ? @operator : descriptor.DefaultOperator;
            expressions.Add(new(descriptor.Key, selectedOperator, value, descriptor.DisplayName));
        }

        return new(state.Descriptors, expressions, _editedValues.Count > 0, state.IsApplying);
    }

    /// <summary>Creates a label that uses the theme text color.</summary>
    /// <param name="text">The label text.</param>
    /// <param name="fontAttributes">The font attributes.</param>
    /// <returns>The configured label.</returns>
    private static Label CreateLabel(string text, FontAttributes fontAttributes)
    {
        var label = new Label { Text = text, FontAttributes = fontAttributes };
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

    /// <summary>Reloads the editors when the filter state changes.</summary>
    /// <param name="bindable">The panel whose state changed. Other object types are ignored.</param>
    /// <param name="newValue">The new state, which may be null.</param>
    private static void OnFilterPanelStateChanged(BindableObject bindable, object? newValue)
    {
        if (bindable is not DataFilterPanel panel)
        {
            return;
        }

        panel.SeedEditors(newValue as DataFilterPanelState);
        panel.ApplyState(newValue as DataFilterPanelState);
    }

    /// <summary>Updates the buttons when a command property changes.</summary>
    /// <param name="bindable">The panel whose command changed. Other object types are ignored.</param>
    private static void OnCommandChanged(BindableObject bindable)
    {
        if (bindable is not DataFilterPanel panel)
        {
            return;
        }

        panel.RaiseCommandAvailability();
    }

    /// <summary>Finds the value of the first filter expression for a descriptor.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="state">The filter state to search, or <see langword="null"/>.</param>
    /// <returns>The expression value, or <see langword="null"/> when no expression matches.</returns>
    private static object? GetExpressionValue(FilterDescriptor descriptor, DataFilterPanelState? state)
    {
        foreach (var expression in state?.Expressions ?? [])
        {
            if (expression.FieldKey == descriptor.Key)
            {
                return expression.Value;
            }
        }

        return null;
    }

    /// <summary>Finds the operator of the first expression for a descriptor that uses a supported operator.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="state">The filter state to search, or <see langword="null"/>.</param>
    /// <returns>The matching operator, or the default operator of the descriptor when none matches.</returns>
    private static FilterOperator GetExpressionOperator(FilterDescriptor descriptor, DataFilterPanelState? state)
    {
        foreach (var expression in state?.Expressions ?? [])
        {
            if (expression.FieldKey == descriptor.Key && descriptor.SupportsOperator(expression.Operator))
            {
                return expression.Operator;
            }
        }

        return descriptor.DefaultOperator;
    }

    /// <summary>Finds the position of a value in the choices of a descriptor.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="value">The value to find.</param>
    /// <returns>The zero-based position, or -1 when the value is not a choice.</returns>
    private static int FindChoiceIndex(FilterDescriptor descriptor, object? value)
    {
        for (var index = 0; index < (descriptor.Choices?.Count ?? 0); index++)
        {
            if (Equals(descriptor.Choices![index], value))
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>Finds the position of an operator in the supported operators of a descriptor.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="operator">The operator to find.</param>
    /// <returns>The zero-based position, or -1 when the operator is not supported.</returns>
    private static int FindOperatorIndex(FilterDescriptor descriptor, FilterOperator @operator)
    {
        for (var index = 0; index < descriptor.SupportedOperators.Count; index++)
        {
            if (descriptor.SupportedOperators[index] == @operator)
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>Creates the panel layout with the summary, filter rows and buttons.</summary>
    /// <returns>The panel layout.</returns>
    private VerticalStackLayout CreateLayout()
    {
        var root = new VerticalStackLayout { Spacing = RootSpacing, Padding = new(0D, RootPaddingVertical) };
        var actions = new HorizontalStackLayout { Spacing = ActionSpacing };
        actions.Children.Add(_applyButton);
        actions.Children.Add(_clearButton);
        root.Children.Add(_summaryLabel);
        root.Children.Add(_descriptorHost);
        root.Children.Add(actions);
        return root;
    }

    /// <summary>Resets the pending values and operators to the expressions or defaults of a state.</summary>
    /// <param name="state">The filter state, or <see langword="null"/> to remove all pending values.</param>
    private void SeedEditors(DataFilterPanelState? state)
    {
        _editedValues.Clear();
        _selectedOperators.Clear();
        if (state is null)
        {
            return;
        }

        foreach (var descriptor in state.Descriptors)
        {
            _editedValues[descriptor.Key] = GetExpressionValue(descriptor, state) ?? descriptor.DefaultValue;
            _selectedOperators[descriptor.Key] = GetExpressionOperator(descriptor, state);
        }
    }

    /// <summary>Rebuilds the filter rows, summary, buttons and accessibility description for a state.</summary>
    /// <param name="state">The filter state, or <see langword="null"/>.</param>
    private void ApplyState(DataFilterPanelState? state)
    {
        _descriptorHost.Children.Clear();
        _summaryLabel.Text = state?.SummaryText ?? "No filters";
        foreach (var descriptor in state?.Descriptors ?? [])
        {
            _descriptorHost.Children.Add(CreateDescriptorEditor(descriptor));
        }

        RaiseCommandAvailability();
        SemanticProperties.SetDescription(this, _summaryLabel.Text);
    }

    /// <summary>Creates a row with the field name, operator picker and value editor for a descriptor.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The editor row.</returns>
    private VerticalStackLayout CreateDescriptorEditor(FilterDescriptor descriptor)
    {
        var row = new VerticalStackLayout { Spacing = DescriptorRowSpacing, Padding = new(0D, DescriptorRowPaddingVertical) };
        row.Children.Add(CreateLabel(descriptor.DisplayName, FontAttributes.Bold));
        row.Children.Add(CreateOperatorPicker(descriptor));
        row.Children.Add(CreateValueEditor(descriptor));
        SemanticProperties.SetDescription(row, descriptor.DisplayName);
        return row;
    }

    /// <summary>Creates a list for choosing the operator of a filter.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The operator picker.</returns>
    private Picker CreateOperatorPicker(FilterDescriptor descriptor)
    {
        var picker = new Picker { Title = $"Operator for {descriptor.DisplayName}" };
        picker.SetDynamicResource(Picker.TextColorProperty, TextColorResourceKey);
        foreach (var @operator in descriptor.SupportedOperators)
        {
            picker.Items.Add(@operator.ToString());
        }

        picker.SelectedIndex = Math.Max(0, FindOperatorIndex(descriptor, GetExpressionOperator(descriptor, FilterPanelState)));
        picker.SelectedIndexChanged += (_, _) => ApplySelectedOperator(descriptor, picker);
        return picker;
    }

    /// <summary>Creates the value editor that matches the editor kind of a descriptor.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The value editor.</returns>
    private View CreateValueEditor(FilterDescriptor descriptor) =>
        descriptor.EditorKind switch
        {
            FilterEditorKind.Boolean => CreateBooleanEditor(descriptor),
            FilterEditorKind.Enum => CreateChoiceEditor(descriptor),
            FilterEditorKind.Date or FilterEditorKind.DateTime or FilterEditorKind.DateRange => CreateDateEditor(descriptor),
            FilterEditorKind.Number => CreateTextEditor(descriptor, Keyboard.Numeric),
            _ => CreateTextEditor(descriptor, Keyboard.Text),
        };

    /// <summary>Creates a text box that stores its text as the filter value.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="keyboard">The keyboard type.</param>
    /// <returns>The editor.</returns>
    private Entry CreateTextEditor(FilterDescriptor descriptor, Keyboard keyboard)
    {
        var entry = new Entry { Text = Convert.ToString(GetEditorValue(descriptor, FilterPanelState), CultureInfo.InvariantCulture), Keyboard = keyboard };
        entry.SetDynamicResource(Entry.TextColorProperty, TextColorResourceKey);
        entry.TextChanged += (_, args) => _ = SetFilterValue(descriptor.Key, args.NewTextValue);
        return entry;
    }

    /// <summary>Creates an on and off switch for a true or false filter value.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The editor.</returns>
    private Switch CreateBooleanEditor(FilterDescriptor descriptor)
    {
        var toggle = new Switch { IsToggled = GetEditorValue(descriptor, FilterPanelState) is true };
        toggle.Toggled += (_, args) => _ = SetFilterValue(descriptor.Key, args.Value);
        return toggle;
    }

    /// <summary>Creates a list for choosing one of the values of a descriptor.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The editor.</returns>
    private Picker CreateChoiceEditor(FilterDescriptor descriptor)
    {
        var picker = new Picker { Title = descriptor.DisplayName };
        picker.SetDynamicResource(Picker.TextColorProperty, TextColorResourceKey);
        foreach (var choice in descriptor.Choices ?? [])
        {
            picker.Items.Add(Convert.ToString(choice, CultureInfo.InvariantCulture) ?? string.Empty);
        }

        picker.SelectedIndex = FindChoiceIndex(descriptor, GetEditorValue(descriptor, FilterPanelState));
        picker.SelectedIndexChanged += (_, _) => ApplySelectedChoice(descriptor, picker);
        return picker;
    }

    /// <summary>Creates a date picker, which shows today when the filter has no date value.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The editor.</returns>
    private DatePicker CreateDateEditor(FilterDescriptor descriptor)
    {
        var value = GetEditorValue(descriptor, FilterPanelState);
        var picker = new DatePicker { Date = value is DateTime date ? date : DateTime.Today };
        picker.SetDynamicResource(DatePicker.TextColorProperty, TextColorResourceKey);
        picker.DateSelected += (_, args) => _ = SetFilterValue(descriptor.Key, args.NewDate);
        return picker;
    }

    /// <summary>Stores the operator chosen in the list. An invalid selection is ignored.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="picker">The operator list.</param>
    private void ApplySelectedOperator(FilterDescriptor descriptor, Picker picker)
    {
        if (picker.SelectedIndex < 0 || picker.SelectedIndex >= descriptor.SupportedOperators.Count)
        {
            return;
        }

        _selectedOperators[descriptor.Key] = descriptor.SupportedOperators[picker.SelectedIndex];
    }

    /// <summary>Stores the value chosen in the list. An invalid selection is ignored.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="picker">The value list.</param>
    private void ApplySelectedChoice(FilterDescriptor descriptor, Picker picker)
    {
        if (picker.SelectedIndex < 0 || picker.SelectedIndex >= (descriptor.Choices?.Count ?? 0))
        {
            return;
        }

        _ = SetFilterValue(descriptor.Key, descriptor.Choices![picker.SelectedIndex]);
    }

    /// <summary>Gets the pending value of a filter, or else the expression value or default value.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="state">The filter state, or <see langword="null"/>.</param>
    /// <returns>The value for the editor, which may be null.</returns>
    private object? GetEditorValue(FilterDescriptor descriptor, DataFilterPanelState? state) =>
        _editedValues.TryGetValue(descriptor.Key, out var value)
            ? value
            : GetExpressionValue(descriptor, state) ?? descriptor.DefaultValue;

    /// <summary>Checks whether filters can be applied.</summary>
    /// <returns><c>true</c> when no apply is in progress and there are pending values or the state allows applying; otherwise, <c>false</c>.</returns>
    private bool CanApplyFilters() =>
        FilterPanelState?.IsApplying != true
        && (_editedValues.Count > 0 || FilterPanelState?.CanApply == true);

    /// <summary>Checks whether filters can be cleared.</summary>
    /// <returns><c>true</c> when the filter state allows clearing; otherwise, <c>false</c>.</returns>
    private bool CanClearFilters() => FilterPanelState?.CanClear == true;

    /// <summary>Updates the commands, command parameters and enabled state of the buttons.</summary>
    private void RefreshCommandTargets()
    {
        var queryState = CreateQueryState();
        _applyButton.Command = ApplyFiltersCommand;
        _applyButton.CommandParameter = queryState;
        _applyButton.IsEnabled = CanApplyFilters() && ApplyFiltersCommand?.CanExecute(queryState) == true;

        var state = FilterPanelState;
        _clearButton.Command = ClearFiltersCommand;
        _clearButton.CommandParameter = state;
        _clearButton.IsEnabled = CanClearFilters() && ClearFiltersCommand?.CanExecute(state) == true;
    }

    /// <summary>Updates the buttons and tells command listeners that availability may have changed.</summary>
    private void RaiseCommandAvailability()
    {
        RefreshCommandTargets();
        (ApplyCommand as PanelCommand)?.RaiseCanExecuteChanged();
        (ClearCommand as PanelCommand)?.RaiseCanExecuteChanged();
    }

    /// <summary>A command that runs a panel action.</summary>
    /// <param name="execute">The action to run.</param>
    /// <param name="canExecute">The check that says whether the action may run.</param>
    private sealed class PanelCommand(Func<bool> execute, Func<bool> canExecute) : ICommand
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

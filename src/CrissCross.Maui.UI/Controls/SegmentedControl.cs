// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>
/// Shows a horizontal row of buttons, one for each segment in a <see cref="SegmentedSelectionState"/>.
/// Tapping a button selects that segment.
/// </summary>
[System.Diagnostics.DebuggerDisplay("SegmentedControl: {State}")]
public class SegmentedControl : HorizontalStackLayout
{
    /// <summary>Bindable property for <see cref="State"/>.</summary>
    public static readonly BindableProperty StateProperty = BindableProperty.Create(
        nameof(State),
        typeof(SegmentedSelectionState),
        typeof(SegmentedControl),
        propertyChanged: static (bindable, _, newValue) => OnStateChanged(bindable, newValue));

    /// <summary>Bindable property for <see cref="SelectedKey"/>.</summary>
    public static readonly BindableProperty SelectedKeyProperty = BindableProperty.Create(
        nameof(SelectedKey),
        typeof(string),
        typeof(SegmentedControl),
        defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Bindable property for <see cref="SelectionCommand"/>.</summary>
    public static readonly BindableProperty SelectionCommandProperty = BindableProperty.Create(
        nameof(SelectionCommand),
        typeof(ICommand),
        typeof(SegmentedControl));

    /// <summary>
    /// Gets or sets the segments to show and the initial selection. Setting a new value rebuilds the buttons and copies its selected key to <see cref="SelectedKey"/>.
    /// A <see langword="null"/> value removes all buttons and clears the selection. The default is <see langword="null"/>.
    /// </summary>
    public SegmentedSelectionState? State
    {
        get => (SegmentedSelectionState?)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets the key of the selected segment, or <see langword="null"/> when no segment is selected. The property binds two-way by default.</summary>
    public string? SelectedKey
    {
        get => (string?)GetValue(SelectedKeyProperty);
        set => SetValue(SelectedKeyProperty, value);
    }

    /// <summary>Gets or sets the command that runs when a segment is selected. The segment key is the command parameter. The command runs only when it can execute.</summary>
    public ICommand? SelectionCommand
    {
        get => (ICommand?)GetValue(SelectionCommandProperty);
        set => SetValue(SelectionCommandProperty, value);
    }

    /// <summary>Selects a segment by key and invokes <see cref="SelectionCommand"/> when permitted.</summary>
    /// <param name="key">The key of the segment to select.</param>
    /// <returns>
    /// <c>true</c> when the segment was selected, even if the command could not run.
    /// <c>false</c> when <see cref="State"/> is <see langword="null"/>, has no segment with the key, or the segment is disabled.
    /// </returns>
    public bool SelectSegment(string key)
    {
        var segment = State?.GetItem(key);
        if (segment?.IsEnabled != true)
        {
            return false;
        }

        SelectedKey = segment.Key;
        if (SelectionCommand?.CanExecute(segment.Key) != true)
        {
            return true;
        }

        SelectionCommand.Execute(segment.Key);
        return true;
    }

    /// <summary>Rebuilds a segmented control after its <see cref="State"/> property changes.</summary>
    /// <param name="bindable">The object whose property changed. Objects other than a <see cref="SegmentedControl"/> are ignored.</param>
    /// <param name="newValue">The new property value.</param>
    private static void OnStateChanged(BindableObject bindable, object newValue)
    {
        if (bindable is not SegmentedControl control)
        {
            return;
        }

        control.ApplyState(newValue as SegmentedSelectionState);
    }

    /// <summary>Replaces the buttons with one for each segment in the state and copies the selected key.</summary>
    /// <param name="state">The state to show, or <see langword="null"/> to show no buttons.</param>
    private void ApplyState(SegmentedSelectionState? state)
    {
        Children.Clear();
        SelectedKey = state?.SelectedKey;

        if (state is null)
        {
            return;
        }

        foreach (var item in state.Items)
        {
            var button = new Button { Text = item.Text, IsEnabled = item.IsEnabled, Command = new Command(() => SelectSegment(item.Key)) };
            Children.Add(button);
        }
    }
}

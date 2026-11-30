// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Tracks the active state of a WPF visual state group without adding a visible element.</summary>
/// <seealso cref="FrameworkElement" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class VisualStateGroupListener : FrameworkElement
{
    /// <summary>The group property.</summary>
    public static readonly DependencyProperty GroupProperty = DependencyProperty.Register(
        nameof(Group),
        typeof(VisualStateGroup),
        typeof(VisualStateGroupListener),
        new(OnGroupChanged));

    /// <summary>The listener property.</summary>
    public static readonly DependencyProperty ListenerProperty = DependencyProperty.RegisterAttached(
        "Listener",
        typeof(VisualStateGroupListener),
        typeof(VisualStateGroupListener),
        new(OnListenerChanged));

    /// <summary>The key that lets the listener update its read-only current state name.</summary>
    public static readonly DependencyPropertyKey CurrentStateNamePropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(CurrentStateName),
        typeof(string),
        typeof(VisualStateGroupListener),
        null);

    /// <summary>The current state name property.</summary>
    public static readonly DependencyProperty CurrentStateNameProperty = CurrentStateNamePropertyKey.DependencyProperty;

    /// <summary>Initializes static members of the <see cref="VisualStateGroupListener"/> class.</summary>
    static VisualStateGroupListener() => VisibilityProperty.OverrideMetadata(
            typeof(VisualStateGroupListener),
            new FrameworkPropertyMetadata(Visibility.Collapsed));

    /// <summary>Gets or sets the group whose state changes the listener follows.</summary>
    public VisualStateGroup Group
    {
        get => (VisualStateGroup)GetValue(GroupProperty);
        set => SetValue(GroupProperty, value);
    }

    /// <summary>Gets the active state name, or null when no state is active.</summary>
    public string CurrentStateName
    {
        get => (string)GetValue(CurrentStateNameProperty);
        private set => SetValue(CurrentStateNamePropertyKey, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Reads the listener attached to the group.</summary>
    /// <param name="group">The visual state group to read.</param>
    /// <returns>The attached listener, or null when the group has none.</returns>
    /// <exception cref="ArgumentNullException">The group is null.</exception>
    public static VisualStateGroupListener GetListener(VisualStateGroup group)
    {
        ThrowHelper.ThrowIfNull(group, nameof(group));

        return (VisualStateGroupListener)group.GetValue(ListenerProperty);
    }

    /// <summary>Attaches a listener to the visual state group.</summary>
    /// <param name="group">The group to track.</param>
    /// <param name="value">The listener that should track the group's current state.</param>
    /// <exception cref="ArgumentNullException">The group is null.</exception>
    public static void SetListener(VisualStateGroup group, VisualStateGroupListener value)
    {
        ThrowHelper.ThrowIfNull(group, nameof(group));

        group.SetValue(ListenerProperty, value);
    }

    /// <summary>Passes a group assignment to the listener so it can update its subscriptions.</summary>
    /// <param name="d">The listener whose group changed.</param>
    /// <param name="e">The change data with the previous and replacement groups.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnGroupChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((VisualStateGroupListener)d).OnGroupChanged((VisualStateGroup)e.OldValue, (VisualStateGroup)e.NewValue);

    /// <summary>Detaches the prior listener and assigns the group to the replacement listener.</summary>
    /// <param name="d">The group whose attached listener changed.</param>
    /// <param name="e">The change data with the previous and replacement listeners.</param>
    private static void OnListenerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is VisualStateGroupListener oldListener)
        {
            oldListener.ClearValue(GroupProperty);
        }

        if (e.NewValue is not VisualStateGroupListener newListener)
        {
            return;
        }

        newListener.Group = (VisualStateGroup)d;
    }

    /// <summary>Moves the state-change subscription and updates the reported name.</summary>
    /// <param name="oldGroup">The prior group to stop observing, or null if none.</param>
    /// <param name="newGroup">The replacement group to observe, or null to clear the state name.</param>
    private void OnGroupChanged(VisualStateGroup oldGroup, VisualStateGroup newGroup)
    {
        if (oldGroup is not null)
        {
            oldGroup.CurrentStateChanged -= OnCurrentStateChanged;
        }

        if (newGroup is not null)
        {
            newGroup.CurrentStateChanged += OnCurrentStateChanged;
        }

        UpdateCurrentStateName(newGroup?.CurrentState);
    }

    /// <summary>Updates the reported name when the observed group enters a new state.</summary>
    /// <param name="sender">The group that reports the transition.</param>
    /// <param name="e">The transition data that identifies the new state.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnCurrentStateChanged(object? sender, VisualStateChangedEventArgs e) =>
        UpdateCurrentStateName(e.NewState);

    /// <summary>Sets the reported state name or clears it if there is no current state.</summary>
    /// <param name="currentState">The active state, or null when no state is active.</param>
    private void UpdateCurrentStateName(VisualState? currentState)
    {
        if (currentState is not null)
        {
            CurrentStateName = currentState.Name;
        }
        else
        {
            ClearValue(CurrentStateNamePropertyKey);
        }
    }
}

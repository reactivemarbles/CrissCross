// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Tracks the active state of a visual state group without adding a visible element.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class VisualStateGroupListener : FrameworkElement
{
    /// <summary>The group property.</summary>
    public static readonly DependencyProperty GroupProperty = DependencyProperty.Register(
        nameof(Group),
        typeof(VisualStateGroup),
        typeof(VisualStateGroupListener),
        new(null, OnGroupChanged));

    /// <summary>The listener property.</summary>
    public static readonly DependencyProperty ListenerProperty = DependencyProperty.RegisterAttached(
        "Listener",
        typeof(VisualStateGroupListener),
        typeof(VisualStateGroupListener),
        new(null, OnListenerChanged));

    /// <summary>The current state name property. Only the listener sets it.</summary>
    public static readonly DependencyProperty CurrentStateNameProperty = DependencyProperty.Register(
        nameof(CurrentStateName),
        typeof(string),
        typeof(VisualStateGroupListener),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="VisualStateGroupListener"/> class.</summary>
    public VisualStateGroupListener() => Visibility = Visibility.Collapsed;

    /// <summary>Gets or sets the group whose state changes the listener follows.</summary>
    public VisualStateGroup? Group
    {
        get => (VisualStateGroup?)GetValue(GroupProperty);
        set => SetValue(GroupProperty, value);
    }

    /// <summary>Gets the active state name, or null when no state is active.</summary>
    public string? CurrentStateName
    {
        get => (string?)GetValue(CurrentStateNameProperty);
        private set => SetValue(CurrentStateNameProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{Group?.Name}: {CurrentStateName}";

    /// <summary>Reads the listener attached to the group.</summary>
    /// <param name="group">The visual state group to read.</param>
    /// <returns>The attached listener, or null when the group has none.</returns>
    /// <exception cref="ArgumentNullException">The group is null.</exception>
    public static VisualStateGroupListener? GetListener(VisualStateGroup group)
    {
        ArgumentExceptionHelper.ThrowIfNull(group);

        return (VisualStateGroupListener?)group.GetValue(ListenerProperty);
    }

    /// <summary>Attaches a listener to the visual state group.</summary>
    /// <param name="group">The group to track.</param>
    /// <param name="value">The listener that should track the group's current state.</param>
    /// <exception cref="ArgumentNullException">The group is null.</exception>
    public static void SetListener(VisualStateGroup group, VisualStateGroupListener? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(group);

        group.SetValue(ListenerProperty, value);
    }

    /// <summary>Moves the state-change subscription and updates the reported name.</summary>
    /// <param name="d">The listener whose group changed.</param>
    /// <param name="e">The change data with the previous and replacement groups.</param>
    private static void OnGroupChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var listener = (VisualStateGroupListener)d;
        (e.OldValue as VisualStateGroup)?.CurrentStateChanged -= listener.OnCurrentStateChanged;
        var group = e.NewValue as VisualStateGroup;
        group?.CurrentStateChanged += listener.OnCurrentStateChanged;
        listener.CurrentStateName = group?.CurrentState?.Name;
    }

    /// <summary>Detaches the prior listener and assigns the group to the replacement listener.</summary>
    /// <param name="d">The group whose attached listener changed.</param>
    /// <param name="e">The change data with the previous and replacement listeners.</param>
    private static void OnListenerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        (e.OldValue as VisualStateGroupListener)?.ClearValue(GroupProperty);
        (e.NewValue as VisualStateGroupListener)?.Group = (VisualStateGroup)d;
    }

    /// <summary>Updates the reported name when the observed group enters a new state.</summary>
    /// <param name="sender">The group that reports the transition.</param>
    /// <param name="e">The transition data that identifies the new state.</param>
    private void OnCurrentStateChanged(object sender, VisualStateChangedEventArgs e) => CurrentStateName = e.NewState?.Name;
}

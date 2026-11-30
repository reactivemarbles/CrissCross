// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows that part of a view is busy without replacing its content or changing its layout.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class BusyOverlay : System.Windows.Controls.ContentControl
{
    /// <summary>Property for <see cref="Operation"/>.</summary>
    public static readonly DependencyProperty OperationProperty = DependencyProperty.Register(
        nameof(Operation),
        typeof(BusyOperation),
        typeof(BusyOverlay),
        new(null, OnOperationChanged));

    /// <summary>Property for <see cref="IsBusy"/>.</summary>
    public static readonly DependencyProperty IsBusyProperty = DependencyProperty.Register(
        nameof(IsBusy),
        typeof(bool),
        typeof(BusyOverlay),
        new(false));

    /// <summary>Gets or sets the operation shown by the overlay.</summary>
    /// <value>The operation, or null if there is none. Assigning an operation sets <see cref="IsBusy"/> to its active state at that time.</value>
    public BusyOperation? Operation
    {
        get => (BusyOperation?)GetValue(OperationProperty);
        set => SetValue(OperationProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the overlay is visible.</summary>
    public bool IsBusy
    {
        get => (bool)GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Updates the overlay's visibility when the operation is replaced.</summary>
    /// <param name="dependencyObject">The overlay whose operation changed.</param>
    /// <param name="args">The change data containing the new operation, if one was assigned.</param>
    private static void OnOperationChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        if (dependencyObject is not BusyOverlay overlay)
        {
            return;
        }

        overlay.SetCurrentValue(IsBusyProperty, args.NewValue is BusyOperation operation && operation.IsActive);
    }
}

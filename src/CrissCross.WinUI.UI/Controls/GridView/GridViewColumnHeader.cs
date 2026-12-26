// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Labels a column and lets the user resize it.</summary>
[TemplatePart(Name = PartHeaderGripper, Type = typeof(Thumb))]
[TemplateVisualState(GroupName = "RoleStates", Name = "NormalRole")]
[TemplateVisualState(GroupName = "RoleStates", Name = "FloatingRole")]
[TemplateVisualState(GroupName = "RoleStates", Name = "PaddingRole")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class GridViewColumnHeader : ButtonBase
{
    /// <summary>Identifies the <see cref="Role"/> dependency property.</summary>
    public static readonly DependencyProperty RoleProperty = DependencyProperty.Register(
        nameof(Role),
        typeof(GridViewColumnHeaderRole),
        typeof(GridViewColumnHeader),
        new(GridViewColumnHeaderRole.Normal, static (d, _) => ((GridViewColumnHeader)d).UpdateRoleState()));

    /// <summary>The name of the resize handle in the template.</summary>
    private const string PartHeaderGripper = "PART_HeaderGripper";

    /// <summary>The resize handle of the current template.</summary>
    private Thumb? _gripper;

    /// <summary>Initializes a new instance of the <see cref="GridViewColumnHeader"/> class.</summary>
    public GridViewColumnHeader() => DefaultStyleKey = typeof(GridViewColumnHeader);

    /// <summary>Gets what the header is used for.</summary>
    public GridViewColumnHeaderRole Role
    {
        get => (GridViewColumnHeaderRole)GetValue(RoleProperty);
        internal set => SetValue(RoleProperty, value);
    }

    /// <summary>Gets the column that the header labels, or <c>null</c> for the header after the last column.</summary>
    public GridViewColumn? Column { get; internal set; }

    /// <summary>Gets a value indicating whether the user is resizing the column.</summary>
    internal bool IsResizing { get; private set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {Role}";

    /// <summary>Connects the resize handle of the new template.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_gripper is { } previous)
        {
            previous.DragStarted -= OnGripperDragStarted;
            previous.DragDelta -= OnGripperDragDelta;
            previous.DragCompleted -= OnGripperDragCompleted;
            previous.DoubleTapped -= OnGripperDoubleTapped;
        }

        _gripper = GetTemplateChild(PartHeaderGripper) as Thumb;
        if (_gripper is { } current)
        {
            current.DragStarted += OnGripperDragStarted;
            current.DragDelta += OnGripperDragDelta;
            current.DragCompleted += OnGripperDragCompleted;
            current.DoubleTapped += OnGripperDoubleTapped;
        }

        UpdateRoleState();
    }

    /// <summary>Shows the visual state of the current role.</summary>
    private void UpdateRoleState()
    {
        var state = Role switch
        {
            GridViewColumnHeaderRole.Floating => "FloatingRole",
            GridViewColumnHeaderRole.Padding => "PaddingRole",
            _ => "NormalRole",
        };
        _ = VisualStateManager.GoToState(this, state, false);
    }

    /// <summary>Remembers that the user holds the resize handle.</summary>
    /// <param name="sender">The resize handle.</param>
    /// <param name="e">The drag data.</param>
    private void OnGripperDragStarted(object sender, DragStartedEventArgs e) => IsResizing = true;

    /// <summary>Remembers that the user released the resize handle.</summary>
    /// <param name="sender">The resize handle.</param>
    /// <param name="e">The drag data.</param>
    private void OnGripperDragCompleted(object sender, DragCompletedEventArgs e) => IsResizing = false;

    /// <summary>Changes the column width by the distance that the handle moved.</summary>
    /// <param name="sender">The resize handle.</param>
    /// <param name="e">The drag data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnGripperDragDelta(object sender, DragDeltaEventArgs e) =>
        Column?.Width = Math.Max(0D, Column.ActualWidth + e.HorizontalChange);

    /// <summary>Fits the column to its content.</summary>
    /// <param name="sender">The resize handle.</param>
    /// <param name="e">The event data.</param>
    private void OnGripperDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
    {
        Column?.FitToContent();
        e.Handled = true;
    }
}

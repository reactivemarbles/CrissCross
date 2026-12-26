// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a descriptor-driven property inspector surface.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class PropertyGridLite : Control
{
    /// <summary>Property for <see cref="InspectorState"/>.</summary>
    public static readonly DependencyProperty InspectorStateProperty = DependencyProperty.Register(
        nameof(InspectorState),
        typeof(PropertyGridState),
        typeof(PropertyGridLite),
        new(null));

    /// <summary>Property for <see cref="SearchText"/>.</summary>
    public static readonly DependencyProperty SearchTextProperty = DependencyProperty.Register(
        nameof(SearchText),
        typeof(string),
        typeof(PropertyGridLite),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="PropertyGridLite"/> class.</summary>
    public PropertyGridLite()
    {
        _commitCommand = new(CommitChanges, () => InspectorState is { CanCommit: true });
        _resetCommand = new(ResetChanges, () => InspectorState is { CanReset: true });
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property != InspectorStateProperty)
        {
            return;
        }

        _commitCommand.RaiseCanExecuteChanged();
        _resetCommand.RaiseCanExecuteChanged();
    }
}

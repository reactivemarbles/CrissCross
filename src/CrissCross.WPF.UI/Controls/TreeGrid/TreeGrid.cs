// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides a WPF selector with configurable headers for a tree grid.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class TreeGrid : System.Windows.Controls.Primitives.Selector
{
    /// <summary>Property for <see cref="Headers"/>.</summary>
    public static readonly DependencyProperty HeadersProperty = DependencyProperty.Register(
        nameof(Headers),
        typeof(ObservableCollection<TreeGridHeader>),
        typeof(TreeGrid),
        new(new ObservableCollection<TreeGridHeader>(), OnHeadersChanged));

    /// <summary>Gets or sets the collection of headers for the grid.</summary>
    [Bindable(true)]
    public ObservableCollection<TreeGridHeader> Headers
    {
        get => (GetValue(HeadersProperty) as ObservableCollection<TreeGridHeader>)!;
        set => SetValue(HeadersProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Lets a derived grid respond when the header collection is replaced.</summary>
    protected virtual void OnHeadersChanged() { }

    /// <summary>Provides a hook for a derived grid to respond to content changes.</summary>
    protected virtual void OnContentChanged() { }

    /// <summary>Notifies the grid that its header collection has changed.</summary>
    /// <param name="d">The object whose header collection changed.</param>
    /// <param name="_">Unused event arguments required by the dependency property callback.</param>
    private static void OnHeadersChanged(DependencyObject d, DependencyPropertyChangedEventArgs _)
    {
        if (d is not TreeGrid treeGrid)
        {
            return;
        }

        treeGrid.OnHeadersChanged();
    }
}

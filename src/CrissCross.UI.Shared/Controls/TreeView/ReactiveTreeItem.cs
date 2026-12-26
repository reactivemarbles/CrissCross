// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !CRISSCROSS_WINUI
using System.Runtime.CompilerServices;
using System.Threading;
#endif
#if REACTIVELIST_REACTIVE
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif
using ReactiveUI.SourceGenerators;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a tree node that reports selection and expansion changes.</summary>
/// <seealso cref="RxObject" />
#if CRISSCROSS_WINUI
[DebuggerDisplay("ReactiveTreeItem: {ViewModel}")]
#else
[System.Diagnostics.DebuggerDisplay("ReactiveTreeItem: {ViewModel}")]
#endif
public abstract partial class ReactiveTreeItem : RxObject
{
    /// <summary>Stores the child collection.</summary>
    private readonly ReactiveList<ReactiveTreeItem> _children = [];

    /// <summary>The parent node, or null for a root or a node whose parent has not been linked.</summary>
    private ReactiveTreeItem? _parent;

    /// <summary>Indicates whether initial parent links have been established.</summary>
    private int _parentLinksInitialized;

    /// <summary>Gets or sets a value indicating whether this instance is expanded.</summary>
    /// <value>
    ///   <c>true</c> if this instance is expanded; otherwise, <c>false</c>.
    /// </value>
    [Reactive]
    private bool _isExpanded;

    /// <summary>Gets or sets a value indicating whether this instance is selected.</summary>
    /// <value>
    ///   <c>true</c> if this instance is selected; otherwise, <c>false</c>.
    /// </value>
    [Reactive]
    private bool _isSelected;

    /// <summary>Gets or sets displayed <see cref="IconElement"/>.</summary>
    [Reactive]
    private IconElement? _icon;

    /// <summary>Initializes a new instance of the <see cref="ReactiveTreeItem"/> class.</summary>
    protected ReactiveTreeItem() { }

    /// <summary>Initializes a new instance of the <see cref="ReactiveTreeItem"/> class.</summary>
    /// <param name="children">The initial child nodes. Their parent links are set when the child collection is first read.</param>
    protected ReactiveTreeItem(IEnumerable<ReactiveTreeItem> children) => _children.AddRange(children);

    /// <summary>Gets the data shown for this node.</summary>
    public abstract object ViewModel { get; }

    /// <summary>Gets the live list of direct children. First access sets the initial parent links.</summary>
    /// <remarks>Use <see cref="AddChild"/> to add a node and update its parent link together.</remarks>
    public ReactiveList<ReactiveTreeItem> Children
    {
        get
        {
            EnsureParentLinks();
            return _children;
        }
    }

    /// <summary>Sets a node's parent to this item and adds it to the list of children.</summary>
    /// <param name="child">The node to attach to this item.</param>
    /// <exception cref="ArgumentNullException">The child is null.</exception>
    public void AddChild(ReactiveTreeItem child)
    {
        ArgumentExceptionHelper.ThrowIfNull(child);

        child._parent = this;
        Children.Add(child);
    }

#if CRISSCROSS_WINUI
    /// <summary>Removes this node and its subtree from its parent. A root has no parent to remove it from.</summary>
    public void RemoveChild()
    {
        if (_parent is not { } parent)
        {
            return;
        }

        _ = parent.Children.Remove(this);
        _parent = null;
    }
#else
    /// <summary>Removes this node and its subtree from its parent. A root has no parent to remove it from.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RemoveChild() => _parent?.Children.Remove(this);
#endif

    /// <summary>Expands this node and each of its ancestors.</summary>
    public void ExpandPath()
    {
        IsExpanded = true;
        _parent?.ExpandPath();
    }

    /// <summary>Collapses this node and each of its ancestors.</summary>
    public void CollapsePath()
    {
        IsExpanded = false;
        _parent?.CollapsePath();
    }

#if CRISSCROSS_WINUI
    /// <summary>Expands each ancestor, so that this node can be shown.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExpandAncestors() => _parent?.ExpandPath();

#endif
    /// <summary>Releases the resources used by the current instance of the class.</summary>
    /// <param name="disposing">A value indicating whether to release managed resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _children.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>Establishes parent links for children supplied during construction.</summary>
    private void EnsureParentLinks()
    {
        if (Interlocked.Exchange(ref _parentLinksInitialized, 1) != 0)
        {
            return;
        }

        foreach (var child in _children)
        {
            child._parent = this;
        }
    }
}

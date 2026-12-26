// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the links between the nodes of a <see cref="ReactiveTreeItem"/> tree.</summary>
public sealed class ReactiveTreeItemTests
{
    /// <summary>A path opens and closes from a node up to the root, and leaves the other nodes alone.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ExpandPath_ChangesTheNodeAndItsAncestors()
    {
        var (root, branch, leaf) = CreateTree();
        var sibling = new TestTreeItem("sibling");
        root.AddChild(sibling);

        leaf.ExpandPath();
        await Assert.That((root.IsExpanded, branch.IsExpanded, leaf.IsExpanded, sibling.IsExpanded)).IsEqualTo((true, true, true, false));

        branch.CollapsePath();
        await Assert.That((root.IsExpanded, branch.IsExpanded, leaf.IsExpanded)).IsEqualTo((false, false, true));
    }

    /// <summary>To show a node, only the nodes above it open.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ExpandAncestors_LeavesTheNodeClosed()
    {
        var (root, branch, leaf) = CreateTree();

        leaf.ExpandAncestors();

        await Assert.That((root.IsExpanded, branch.IsExpanded, leaf.IsExpanded)).IsEqualTo((true, true, false));
    }

    /// <summary>A removed node takes its subtree along and no longer changes its old parent.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task RemoveChild_CutsTheLinkToTheParent()
    {
        var (root, branch, leaf) = CreateTree();

        branch.RemoveChild();
        leaf.ExpandPath();

        await Assert.That(root.Children).IsEmpty();
        await Assert.That(branch.Children).Contains(leaf);
        await Assert.That((root.IsExpanded, branch.IsExpanded)).IsEqualTo((false, true));
    }

    /// <summary>A root has no parent to leave.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task RemoveChild_OfARoot_KeepsItsChildren()
    {
        var (root, branch, _) = CreateTree();

        root.RemoveChild();

        await Assert.That(root.Children).Contains(branch);
    }

    /// <summary>Children given to the constructor get their parent when the list is first read.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Children_LinksTheFirstChildren()
    {
        var child = new TestTreeItem("child");
        TestTreeItem[] children = [child];
        using var parent = new TestTreeItem("parent", children);

        await Assert.That(parent.Children).Contains(child);
        child.ExpandPath();

        await Assert.That(parent.IsExpanded).IsTrue();
    }

    /// <summary>A missing child is refused.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AddChild_WithoutAChild_Throws() =>
        await Assert.That(static () => new TestTreeItem("root").AddChild(null!)).Throws<ArgumentNullException>();

    /// <summary>A node reports a change of its state once.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task State_IsReportedWhenItChanges()
    {
        using var item = new TestTreeItem("root");
        var changes = new List<string?>();
        item.PropertyChanged += (_, e) => changes.Add(e.PropertyName);

        item.IsExpanded = true;
        item.IsExpanded = true;
        item.IsSelected = true;

        await Assert.That(string.Join(",", changes)).IsEqualTo("IsExpanded,IsSelected");
    }

    /// <summary>Creates a root with a branch that has a leaf.</summary>
    /// <returns>The three nodes.</returns>
    private static (TestTreeItem Root, TestTreeItem Branch, TestTreeItem Leaf) CreateTree()
    {
        var root = new TestTreeItem("root");
        var branch = new TestTreeItem("branch");
        var leaf = new TestTreeItem("leaf");
        root.AddChild(branch);
        branch.AddChild(leaf);
        return (root, branch, leaf);
    }
}

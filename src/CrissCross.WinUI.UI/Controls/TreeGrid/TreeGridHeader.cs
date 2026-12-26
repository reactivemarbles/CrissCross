// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Describes a tree grid column's label and group.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class TreeGridHeader : Microsoft.UI.Xaml.Controls.Control
{
    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(TreeGridHeader),
        new(string.Empty, static (d, _) => ((TreeGridHeader)d).OnTitleChanged()));

    /// <summary>Property for <see cref="Group"/>.</summary>
    public static readonly DependencyProperty GroupProperty = DependencyProperty.Register(
        nameof(Group),
        typeof(string),
        typeof(TreeGridHeader),
        new(string.Empty, static (d, _) => (VisualTreeHelper.GetParent(d) as UIElement)?.InvalidateMeasure()));

    /// <summary>Initializes a new instance of the <see cref="TreeGridHeader"/> class.</summary>
    public TreeGridHeader() => DefaultStyleKey = typeof(TreeGridHeader);

    /// <summary>Gets or sets the label shown above the column.</summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the name that identifies the column group. Headers of one group have the same width.</summary>
    public string Group
    {
        get => (string)GetValue(GroupProperty);
        set => SetValue(GroupProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{Title} ({Group})";

    /// <summary>Works out the group of a header after its title changed.</summary>
    /// <param name="group">The current group.</param>
    /// <param name="title">The new title.</param>
    /// <returns>The current group, or the trimmed, lowercase title when no group is set.</returns>
    internal static string GetGroup(string? group, string? title)
    {
        if (!string.IsNullOrEmpty(group))
        {
            return group;
        }

        return string.IsNullOrEmpty(title) ? string.Empty : title.Trim().ToLowerInvariant();
    }

    /// <summary>Uses the trimmed, lowercase title as the group if no group is set and the title is nonempty.</summary>
    protected virtual void OnTitleChanged() => Group = GetGroup(Group, Title);
}

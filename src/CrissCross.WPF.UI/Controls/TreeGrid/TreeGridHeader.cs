// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Describes a tree grid column's label and group.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class TreeGridHeader : FrameworkElement
{
    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(TreeGridHeader),
        new(string.Empty, OnTitleChanged));

    /// <summary>Property for <see cref="Group"/>.</summary>
    public static readonly DependencyProperty GroupProperty = DependencyProperty.Register(
        nameof(Group),
        typeof(string),
        typeof(TreeGridHeader),
        new(string.Empty));

    /// <summary>Gets or sets the label stored in the element's WPF name.</summary>
    public string Title
    {
        get => (string)GetValue(NameProperty);
        set => SetValue(NameProperty, value);
    }

    /// <summary>Gets or sets the name that identifies the column group.</summary>
    [Localizability(LocalizationCategory.NeverLocalize)]
    [MergableProperty(false)]
    public string Group
    {
        get => (string)GetValue(GroupProperty);
        set => SetValue(GroupProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Uses the trimmed, lowercase title as the group if no group is set and the title is nonempty.</summary>
    protected virtual void OnTitleChanged()
    {
        var title = Title;

        if (!string.IsNullOrEmpty(Group) || string.IsNullOrEmpty(title))
        {
            return;
        }

        Group = title.ToLower().Trim();
    }

    /// <summary>Notifies the header when its registered title property changes.</summary>
    /// <param name="d">The object on which the registered title changed.</param>
    /// <param name="_">Unused event arguments required by the dependency property callback.</param>
    private static void OnTitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs _)
    {
        if (d is not TreeGridHeader header)
        {
            return;
        }

        header.OnTitleChanged();
    }
}

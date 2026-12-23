// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents a top-level menu in a <see cref="Menu"/>, with an optional icon beside its title.</summary>
[TemplateVisualState(GroupName = "IconStates", Name = IconStates.IconAndContent)]
[TemplateVisualState(GroupName = "IconStates", Name = IconStates.IconOnly)]
[TemplateVisualState(GroupName = "IconStates", Name = IconStates.NoIcon)]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class MenuBarItem : Microsoft.UI.Xaml.Controls.MenuBarItem
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(MenuBarItem),
        new(null, static (d, _) => ((MenuBarItem)d).UpdateIconState()));

    /// <summary>Initializes a new instance of the <see cref="MenuBarItem"/> class.</summary>
    public MenuBarItem()
    {
        DefaultStyleKey = typeof(MenuBarItem);
        _ = RegisterPropertyChangedCallback(TitleProperty, static (d, _) => ((MenuBarItem)d).UpdateIconState());
    }

    /// <summary>Gets or sets the icon shown beside the title. No icon is assigned by default.</summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => Title ?? GetType().Name;

    /// <summary>Shows the state of the icon in the new template.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateIconState();
    }

    /// <summary>Selects the visual state for the icon and the title.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateIconState() => IconStates.Update(this, Icon, string.IsNullOrEmpty(Title) ? null : Title);
}

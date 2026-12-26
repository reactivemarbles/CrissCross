// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents a header for a group of menu items in a NavigationMenu.</summary>
[DebuggerDisplay("NavigationViewItemHeader: {Text}")]
[TemplateVisualState(GroupName = "IconStates", Name = IconStates.IconAndContent)]
[TemplateVisualState(GroupName = "IconStates", Name = IconStates.NoIcon)]
public partial class NavigationViewItemHeader : Microsoft.UI.Xaml.Controls.Control
{
    /// <summary>Property for <see cref="Text"/>.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(NavigationViewItemHeader),
        new(string.Empty));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(NavigationViewItemHeader),
        new(null, static (d, _) => ((NavigationViewItemHeader)d).UpdateIconState()));

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItemHeader"/> class.</summary>
    public NavigationViewItemHeader()
    {
        DefaultStyleKey = typeof(NavigationViewItemHeader);
        IsTabStop = false;
    }

    /// <summary>Gets or sets text presented in the header element.</summary>
    [Bindable(true)]
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Gets or sets the icon.</summary>
    /// <value>
    /// The icon beside the text, or null for none.
    /// </value>
    [Bindable(true)]
    [Category("Appearance")]
    public IconElement? Icon
    {
        get => (IconElement)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Selects the icon state of a new template.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateIconState();
    }

    /// <summary>Shows or hides the space of the icon.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateIconState() =>
        _ = VisualStateManager.GoToState(this, Icon is null ? IconStates.NoIcon : IconStates.IconAndContent, false);
}

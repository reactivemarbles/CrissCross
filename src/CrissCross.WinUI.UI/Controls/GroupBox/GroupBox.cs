// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Draws a border with a header around related content.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplateVisualState(GroupName = "HeaderStates", Name = "WithHeader")]
[TemplateVisualState(GroupName = "HeaderStates", Name = "WithoutHeader")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Normal")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Disabled")]
public partial class GroupBox : ContentControl
{
    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(GroupBox),
        new(null, static (d, _) => ((GroupBox)d).OnHeaderChanged()));

    /// <summary>Property for <see cref="HasHeader"/>.</summary>
    public static readonly DependencyProperty HasHeaderProperty = DependencyProperty.Register(
        nameof(HasHeader),
        typeof(bool),
        typeof(GroupBox),
        new(false));

    /// <summary>Property for <see cref="HeaderTemplate"/>.</summary>
    public static readonly DependencyProperty HeaderTemplateProperty = DependencyProperty.Register(
        nameof(HeaderTemplate),
        typeof(DataTemplate),
        typeof(GroupBox),
        new(null));

    /// <summary>Property for <see cref="HeaderTemplateSelector"/>.</summary>
    public static readonly DependencyProperty HeaderTemplateSelectorProperty = DependencyProperty.Register(
        nameof(HeaderTemplateSelector),
        typeof(DataTemplateSelector),
        typeof(GroupBox),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="GroupBox"/> class.</summary>
    public GroupBox()
    {
        DefaultStyleKey = typeof(GroupBox);
        IsEnabledChanged += static (sender, _) => ((GroupBox)sender).UpdateStates();
    }

    /// <summary>Gets or sets the content above the border.</summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets a value indicating whether the box has a header.</summary>
    public bool HasHeader
    {
        get => (bool)GetValue(HasHeaderProperty);
        private set => SetValue(HasHeaderProperty, value);
    }

    /// <summary>Gets or sets the template that shows the header.</summary>
    public DataTemplate? HeaderTemplate
    {
        get => (DataTemplate?)GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    /// <summary>Gets or sets the object that chooses the template of the header.</summary>
    public DataTemplateSelector? HeaderTemplateSelector
    {
        get => (DataTemplateSelector?)GetValue(HeaderTemplateSelectorProperty);
        set => SetValue(HeaderTemplateSelectorProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Records whether there is a header and shows it.</summary>
    private void OnHeaderChanged()
    {
        HasHeader = Header is not null;
        UpdateStates();
    }

    /// <summary>Shows the header and whether the box is enabled.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, HasHeader ? "WithHeader" : "WithoutHeader", false);
        _ = VisualStateManager.GoToState(this, IsEnabled ? "Normal" : "Disabled", false);
    }
}

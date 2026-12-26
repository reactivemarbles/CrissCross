// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A switch that slides between off and on, with its own content for each position.</summary>
[TemplatePart(Name = ContentPart, Type = typeof(Microsoft.UI.Xaml.Controls.ContentPresenter))]
[TemplateVisualState(Name = OffState, GroupName = "SwitchStates")]
[TemplateVisualState(Name = OnState, GroupName = "SwitchStates")]
[TemplateVisualState(Name = HasContentState, GroupName = "ContentStates")]
[TemplateVisualState(Name = NoContentState, GroupName = "ContentStates")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ToggleSwitch : Microsoft.UI.Xaml.Controls.Primitives.ToggleButton
{
    /// <summary>Property for <see cref="OffContent"/>.</summary>
    public static readonly DependencyProperty OffContentProperty = DependencyProperty.Register(
        nameof(OffContent),
        typeof(object),
        typeof(ToggleSwitch),
        new(null, static (d, _) => ((ToggleSwitch)d).UpdateContent()));

    /// <summary>Property for <see cref="OnContent"/>.</summary>
    public static readonly DependencyProperty OnContentProperty = DependencyProperty.Register(
        nameof(OnContent),
        typeof(object),
        typeof(ToggleSwitch),
        new(null, static (d, _) => ((ToggleSwitch)d).UpdateContent()));

    /// <summary>The name of the presenter beside the switch.</summary>
    private const string ContentPart = "ContentPresenter";

    /// <summary>The state with the knob on the left.</summary>
    private const string OffState = "Off";

    /// <summary>The state with the knob on the right.</summary>
    private const string OnState = "On";

    /// <summary>The state with content beside the switch.</summary>
    private const string HasContentState = "HasContent";

    /// <summary>The state without content, which needs no space.</summary>
    private const string NoContentState = "NoContent";

    /// <summary>The presenter beside the switch.</summary>
    private Microsoft.UI.Xaml.Controls.ContentPresenter? _presenter;

    /// <summary>Initializes a new instance of the <see cref="ToggleSwitch"/> class.</summary>
    public ToggleSwitch()
    {
        DefaultStyleKey = typeof(ToggleSwitch);
        _ = RegisterPropertyChangedCallback(
            IsCheckedProperty,
            static (d, _) =>
            {
                var toggle = (ToggleSwitch)d;
                toggle.UpdateSwitch(true);
                toggle.UpdateContent();
            });
    }

    /// <summary>Gets or sets the content shown while the switch is off and has no content of its own.</summary>
    [Bindable(true)]
    public object? OffContent
    {
        get => GetValue(OffContentProperty);
        set => SetValue(OffContentProperty, value);
    }

    /// <summary>Gets or sets the content shown while the switch is on and has no content of its own.</summary>
    [Bindable(true)]
    public object? OnContent
    {
        get => GetValue(OnContentProperty);
        set => SetValue(OnContentProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Selects the content of a position.</summary>
    /// <param name="content">The content for both positions.</param>
    /// <param name="onContent">The content for on.</param>
    /// <param name="offContent">The content for off.</param>
    /// <param name="isChecked">The position, or null when it is undefined.</param>
    /// <returns>The shared content unless it is empty; otherwise, the content of the position.</returns>
    internal static object? SelectContent(object? content, object? onContent, object? offContent, bool? isChecked)
    {
        if (!IsEmpty(content) || isChecked is not { } isOn)
        {
            return content;
        }

        return isOn ? onContent : offContent;
    }

    /// <summary>Checks whether content is missing or empty text.</summary>
    /// <param name="content">The content.</param>
    /// <returns>True if there is nothing to show; otherwise, false.</returns>
    internal static bool IsEmpty(object? content) => content is null or "";

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _presenter = GetTemplateChild(ContentPart) as Microsoft.UI.Xaml.Controls.ContentPresenter;
        UpdateSwitch(false);
        UpdateContent();
    }

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateContent();
    }

    /// <summary>Moves the knob to the current position.</summary>
    /// <param name="isAnimated">Whether the knob slides.</param>
    private void UpdateSwitch(bool isAnimated) =>
        _ = VisualStateManager.GoToState(this, IsChecked == true ? OnState : OffState, isAnimated);

    /// <summary>Shows the content of the current position.</summary>
    private void UpdateContent()
    {
        _presenter?.Content = SelectContent(Content, OnContent, OffContent, IsChecked);
        var isEmpty = IsEmpty(Content) && IsEmpty(OnContent) && IsEmpty(OffContent);
        _ = VisualStateManager.GoToState(this, isEmpty ? NoContentState : HasContentState, false);
    }
}

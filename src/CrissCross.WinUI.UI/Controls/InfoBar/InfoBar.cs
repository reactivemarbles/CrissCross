// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>
/// An <see cref="InfoBar" /> is an inline notification for essential app-
/// wide messages. The InfoBar will take up space in a layout and will not
/// cover up other content or float on top of it. It supports rich content
/// (including titles, messages, and icons) and can be configured to be
/// user-dismissable or persistent.
/// </summary>
[TemplateVisualState(GroupName = "OpenStates", Name = "Open")]
[TemplateVisualState(GroupName = "OpenStates", Name = "Closed")]
[TemplateVisualState(GroupName = "CloseButtonStates", Name = "Closable")]
[TemplateVisualState(GroupName = "CloseButtonStates", Name = "NotClosable")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Informational")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Success")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Warning")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Error")]
public partial class InfoBar : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Initializes a new instance of the <see cref="InfoBar"/> class.</summary>
    public InfoBar()
    {
        DefaultStyleKey = typeof(InfoBar);
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<object>(_ => IsOpen = false));
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Shows whether the bar is open and closable, and the look of its severity.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, IsOpen ? "Open" : "Closed", false);
        _ = VisualStateManager.GoToState(this, IsClosable ? "Closable" : "NotClosable", false);
        _ = VisualStateManager.GoToState(this, Severity.ToString(), false);
    }
}

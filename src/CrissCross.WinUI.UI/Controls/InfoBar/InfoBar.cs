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
[DebuggerDisplay("{DebuggerDisplay,nq}")]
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
    /// <summary>Property for <see cref="IsClosable"/>.</summary>
    public static readonly DependencyProperty IsClosableProperty = DependencyProperty.Register(
        nameof(IsClosable),
        typeof(bool),
        typeof(InfoBar),
        new(true, static (d, _) => ((InfoBar)d).UpdateStates()));

    /// <summary>Property for <see cref="IsOpen"/>.</summary>
    public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
        nameof(IsOpen),
        typeof(bool),
        typeof(InfoBar),
        new(false, static (d, _) => ((InfoBar)d).UpdateStates()));

    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(InfoBar),
        new(string.Empty));

    /// <summary>Property for <see cref="Message"/>.</summary>
    public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
        nameof(Message),
        typeof(string),
        typeof(InfoBar),
        new(string.Empty));

    /// <summary>Property for <see cref="Severity"/>.</summary>
    public static readonly DependencyProperty SeverityProperty = DependencyProperty.Register(
        nameof(Severity),
        typeof(InfoBarSeverity),
        typeof(InfoBar),
        new(InfoBarSeverity.Informational, static (d, _) => ((InfoBar)d).UpdateStates()));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(InfoBar),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="InfoBar"/> class.</summary>
    public InfoBar()
    {
        DefaultStyleKey = typeof(InfoBar);
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<object>(_ => IsOpen = false));
    }

    /// <summary>Gets or sets whether the user can close the InfoBar. Defaults to <c>true</c>.</summary>
    public bool IsClosable
    {
        get => (bool)GetValue(IsClosableProperty);
        set => SetValue(IsClosableProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the <see cref="InfoBar" /> is open.</summary>
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Gets or sets the title of the <see cref="InfoBar" />.</summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the message of the <see cref="InfoBar" />.</summary>
    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>
    /// Gets or sets the type of the <see cref="InfoBar" /> to apply
    /// consistent status color, icon, and assistive technology settings
    /// dependent on the criticality of the notification.
    /// </summary>
    public InfoBarSeverity Severity
    {
        get => (InfoBarSeverity)GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
    }

    /// <summary>Gets the <see cref="ReactiveCommand{Tin, Tout}"/> triggered after clicking the close button.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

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

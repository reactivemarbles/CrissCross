// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>
/// AlarmBanner is an inline notification optimized for industrial/commercial alarm messages.
/// It reuses the InfoBar visual language and supports acknowledgement and close actions.
/// </summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#if CRISSCROSS_WINUI
[TemplateVisualState(GroupName = "ActiveStates", Name = "Active")]
[TemplateVisualState(GroupName = "ActiveStates", Name = "Inactive")]
[TemplateVisualState(GroupName = "CloseButtonStates", Name = "Closable")]
[TemplateVisualState(GroupName = "CloseButtonStates", Name = "NotClosable")]
[TemplateVisualState(GroupName = "AcknowledgeButtonStates", Name = "AcknowledgeVisible")]
[TemplateVisualState(GroupName = "AcknowledgeButtonStates", Name = "AcknowledgeCollapsed")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Informational")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Success")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Warning")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Error")]
public partial class AlarmBanner : Microsoft.UI.Xaml.Controls.ContentControl
#else
public class AlarmBanner : System.Windows.Controls.ContentControl
#endif
{
    /// <summary>Identifies the <see cref="IsActive"/> dependency property.</summary>
    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
        nameof(IsActive),
        typeof(bool),
        typeof(AlarmBanner),
        CreateStateMetadata(false));

    /// <summary>Identifies the <see cref="IsClosable"/> dependency property.</summary>
    public static readonly DependencyProperty IsClosableProperty = DependencyProperty.Register(
        nameof(IsClosable),
        typeof(bool),
        typeof(AlarmBanner),
        CreateStateMetadata(true));

    /// <summary>Identifies the <see cref="Message"/> dependency property.</summary>
    public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
        nameof(Message),
        typeof(string),
        typeof(AlarmBanner),
        new(string.Empty));

    /// <summary>Identifies the <see cref="Severity"/> dependency property.</summary>
    public static readonly DependencyProperty SeverityProperty = DependencyProperty.Register(
        nameof(Severity),
        typeof(InfoBarSeverity),
        typeof(AlarmBanner),
        CreateStateMetadata(InfoBarSeverity.Error));

    /// <summary>Identifies the <see cref="AcknowledgeText"/> dependency property.</summary>
    public static readonly DependencyProperty AcknowledgeTextProperty = DependencyProperty.Register(
        nameof(AcknowledgeText),
        typeof(string),
        typeof(AlarmBanner),
        new("Acknowledge"));

    /// <summary>Identifies the <see cref="IsAcknowledgeVisible"/> dependency property.</summary>
    public static readonly DependencyProperty IsAcknowledgeVisibleProperty = DependencyProperty.Register(
        nameof(IsAcknowledgeVisible),
        typeof(bool),
        typeof(AlarmBanner),
        CreateStateMetadata(true));

    /// <summary>Identifies the <see cref="AcknowledgeCommand"/> dependency property.</summary>
    public static readonly DependencyProperty AcknowledgeCommandProperty = DependencyProperty.Register(
        nameof(AcknowledgeCommand),
        typeof(IReactiveCommand),
        typeof(AlarmBanner),
        new(null));

    /// <summary>Identifies the <see cref="CloseCommand"/> dependency property.</summary>
    public static readonly DependencyProperty CloseCommandProperty = DependencyProperty.Register(
        nameof(CloseCommand),
        typeof(IReactiveCommand),
        typeof(AlarmBanner),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="AlarmBanner"/> class.</summary>
    public AlarmBanner()
    {
#if CRISSCROSS_WINUI
        DefaultStyleKey = typeof(AlarmBanner);
        SetValue(AcknowledgeCommandProperty, ReactiveCommand.Create<object>(_ => IsActive = false));
        SetValue(CloseCommandProperty, ReactiveCommand.Create<object>(_ => IsActive = false));
#else
        SetValue(
            AcknowledgeCommandProperty,
            ReactiveCommand.Create<object>(_ => SetCurrentValue(IsActiveProperty, false)));

        SetValue(CloseCommandProperty, ReactiveCommand.Create<object>(_ => SetCurrentValue(IsActiveProperty, false)));
#endif
    }

    /// <summary>Gets or sets a value indicating whether the alarm banner is active and visible.</summary>
    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can close the banner.</summary>
    public bool IsClosable
    {
        get => (bool)GetValue(IsClosableProperty);
        set => SetValue(IsClosableProperty, value);
    }

    /// <summary>Gets or sets the text message displayed by the banner.</summary>
    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>Gets or sets the severity for the banner.</summary>
    public InfoBarSeverity Severity
    {
        get => (InfoBarSeverity)GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
    }

    /// <summary>Gets or sets the label for the acknowledge button.</summary>
    public string AcknowledgeText
    {
        get => (string)GetValue(AcknowledgeTextProperty);
        set => SetValue(AcknowledgeTextProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the acknowledge button is visible.</summary>
    public bool IsAcknowledgeVisible
    {
        get => (bool)GetValue(IsAcknowledgeVisibleProperty);
        set => SetValue(IsAcknowledgeVisibleProperty, value);
    }

    /// <summary>Gets the acknowledge command.</summary>
    public IReactiveCommand AcknowledgeCommand => (IReactiveCommand)GetValue(AcknowledgeCommandProperty);

    /// <summary>Gets the close command.</summary>
    public IReactiveCommand CloseCommand => (IReactiveCommand)GetValue(CloseCommandProperty);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

#if CRISSCROSS_WINUI
    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }
#endif

    /// <summary>Creates state metadata for the current UI platform.</summary>
    /// <param name="defaultValue">The initial state value.</param>
    /// <returns>The platform-specific property metadata.</returns>
    private static PropertyMetadata CreateStateMetadata(object defaultValue)
    {
#if CRISSCROSS_WINUI
        return new(defaultValue, static (d, _) => ((AlarmBanner)d).UpdateStates());
#else
        return new(defaultValue);
#endif
    }

#if CRISSCROSS_WINUI
    /// <summary>Shows whether the banner is active, which buttons it has, and the look of its severity.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, IsActive ? "Active" : "Inactive", false);
        _ = VisualStateManager.GoToState(this, IsClosable ? "Closable" : "NotClosable", false);
        _ = VisualStateManager.GoToState(this, IsAcknowledgeVisible ? "AcknowledgeVisible" : "AcknowledgeCollapsed", false);
        _ = VisualStateManager.GoToState(this, Severity.ToString(), false);
    }
#endif
}

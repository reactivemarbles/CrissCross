// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>InfoBadge, a control that displays a small amount of information, typically a number or a small piece of
/// text, in a compact way.</summary>
/// <seealso cref="Microsoft.UI.Xaml.Controls.Control" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Attention")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Informational")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Success")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Caution")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Critical")]
public partial class InfoBadge : Microsoft.UI.Xaml.Controls.Control
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(InfoBadge),
        new(null));

    /// <summary>Property for <see cref="Severity"/>.</summary>
    public static readonly DependencyProperty SeverityProperty = DependencyProperty.Register(
        nameof(Severity),
        typeof(InfoBadgeSeverity),
        typeof(InfoBadge),
        new(InfoBadgeSeverity.Informational, static (d, _) => ((InfoBadge)d).UpdateSeverityState()));

    /// <summary>Property for <see cref="Value"/>.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(string),
        typeof(InfoBadge),
        new(string.Empty));

    /// <summary>Initializes a new instance of the <see cref="InfoBadge"/> class.</summary>
    public InfoBadge() => DefaultStyleKey = typeof(InfoBadge);

    /// <summary>Gets or sets the title of the <see cref="Severity" />.</summary>
    public InfoBadgeSeverity Severity
    {
        get => (InfoBadgeSeverity)GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
    }

    /// <summary>Gets or sets the title of the <see cref="Value" />.</summary>
    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets displayed <see cref="IconElement"/>.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public IconElement? Icon
    {
        get => (IconElement)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateSeverityState();
    }

    /// <summary>Shows the color of the severity.</summary>
    private void UpdateSeverityState() => _ = VisualStateManager.GoToState(this, Severity.ToString(), false);
}

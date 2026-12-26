// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Presents a form input with shared validation state, helper text, and required-field metadata.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplateVisualState(GroupName = "RequiredStates", Name = "Required")]
[TemplateVisualState(GroupName = "RequiredStates", Name = "Optional")]
public partial class ReactiveFormField : ContentControl
{
    /// <summary>Property for <see cref="IsRequired"/>.</summary>
    public static readonly DependencyProperty IsRequiredProperty = DependencyProperty.Register(
        nameof(IsRequired),
        typeof(bool),
        typeof(ReactiveFormField),
        new(false, static (d, _) => ((ReactiveFormField)d).UpdateStates()));

    /// <summary>Initializes a new instance of the <see cref="ReactiveFormField"/> class.</summary>
    public ReactiveFormField() => DefaultStyleKey = typeof(ReactiveFormField);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Marks a required field.</summary>
    private void UpdateStates() => _ = VisualStateManager.GoToState(this, IsRequired ? "Required" : "Optional", false);
}

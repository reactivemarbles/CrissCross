// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows inline application status or feedback.</summary>
public partial class InfoBar : System.Windows.Controls.ContentControl
{
    /// <summary>Initializes a new instance of the <see cref="InfoBar"/> class.</summary>
    public InfoBar() =>
        SetValue(
            TemplateButtonCommandProperty,
            ReactiveCommand.Create<object>(_ => SetCurrentValue(IsOpenProperty, false)));
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Presents a form input with shared validation state, helper text, and required-field metadata.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ReactiveFormField : ContentControl
{
    /// <summary>Property for <see cref="IsRequired"/>.</summary>
    public static readonly DependencyProperty IsRequiredProperty = DependencyProperty.Register(
        nameof(IsRequired),
        typeof(bool),
        typeof(ReactiveFormField),
        new(false));
}

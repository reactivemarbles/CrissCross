// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Represents StandardColorPicker.</summary>
/// <seealso cref="DualPickerControlBase" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class StandardColorPicker : DualPickerControlBase
{
    /// <summary>The picker type property.</summary>
    public static readonly DependencyProperty PickerTypeProperty = DependencyProperty.Register(
        nameof(PickerType),
        typeof(PickerType),
        typeof(StandardColorPicker),
        new(PickerType.HSV));

    /// <summary>Initializes a new instance of the <see cref="StandardColorPicker"/> class.</summary>
    public StandardColorPicker() => InitializeComponent();
}

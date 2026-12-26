// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Checks whether a dialog button matches the button specified by the binding.</summary>
public sealed partial class ContentDialogButtonEnumToBoolConverter : EnumToBoolConverter<ContentDialogButton>
{}

// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>An Avalonia window that is styled by its own runtime type.</summary>
/// <remarks>A derived window looks for a style that targets the derived type, not this class or the Avalonia window class.</remarks>
public class Window : global::Avalonia.Controls.Window
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => GetType();
}

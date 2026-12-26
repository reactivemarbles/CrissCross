// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>UI <see cref="Microsoft.UI.Xaml.Controls.Control"/> with <see cref="ControlAppearance"/> attributes.</summary>
public interface IAppearanceControl
{
    /// <summary>Gets or sets the <see cref="Appearance"/> of the control, if available.</summary>
    ControlAppearance Appearance { get; set; }
}

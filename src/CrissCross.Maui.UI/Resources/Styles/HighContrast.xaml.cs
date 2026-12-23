// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Resources.Styles;
#else
namespace CrissCross.Maui.UI.Resources.Styles;
#endif

/// <summary>Provides the CrissCross MAUI high-contrast semantic resource dictionary.</summary>
public partial class CrissCrossMauiHighContrastTheme : ResourceDictionary
{
    /// <summary>Initializes a new instance of the <see cref="CrissCrossMauiHighContrastTheme"/> class.</summary>
    public CrissCrossMauiHighContrastTheme() => InitializeComponent();
}

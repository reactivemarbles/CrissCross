// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Markup;
#else
namespace CrissCross.WinUI.UI.Markup;
#endif

/// <summary>Loads the built-in styles and templates of the controls.</summary>
/// <example>
/// <code lang="xml">
/// &lt;Application
///     xmlns:markup="using:CrissCross.WinUI.UI.Markup"&gt;
///     &lt;Application.Resources&gt;
///         &lt;ResourceDictionary&gt;
///             &lt;ResourceDictionary.MergedDictionaries&gt;
///                 &lt;XamlControlsResources xmlns="using:Microsoft.UI.Xaml.Controls" /&gt;
///                 &lt;markup:ThemesDictionary Theme="Dark" /&gt;
///                 &lt;markup:ControlsDictionary /&gt;
///             &lt;/ResourceDictionary.MergedDictionaries&gt;
///         &lt;/ResourceDictionary&gt;
///     &lt;/Application.Resources&gt;
/// &lt;/Application&gt;
/// </code>
/// </example>
public partial class ControlsDictionary : ResourceDictionary
{
    /// <summary>Initializes a new instance of the <see cref="ControlsDictionary"/> class.</summary>
    public ControlsDictionary() => Source = new(LibraryResources.ControlsUri);
}

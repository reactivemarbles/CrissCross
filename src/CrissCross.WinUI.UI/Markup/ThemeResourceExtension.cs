// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Markup;
#else
namespace CrissCross.WinUI.UI.Markup;
#endif

/// <summary>Finds a theme resource by its <see cref="ThemeResource"/> name.</summary>
/// <remarks>
/// WinUI does not let an extension follow theme changes. Use the built-in <c>{ThemeResource}</c> with the same key when
/// the value must change with the theme.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("ThemeResourceExtension: {ResourceKey}")]
[MarkupExtensionReturnType(ReturnType = typeof(object))]
public partial class ThemeResourceExtension : MarkupExtension
{
    /// <summary>Initializes a new instance of the <see cref="ThemeResourceExtension"/> class.</summary>
    public ThemeResourceExtension() => ResourceKey = ThemeResource.ApplicationBackgroundBrush;

    /// <summary>Initializes a new instance of the <see cref="ThemeResourceExtension"/> class.</summary>
    /// <param name="resourceKey">The resource to find.</param>
    /// <exception cref="ArgumentNullException">The key is <see cref="ThemeResource.Unknown"/>.</exception>
    public ThemeResourceExtension(ThemeResource resourceKey)
    {
        if (resourceKey == ThemeResource.Unknown)
        {
            throw new ArgumentNullException(nameof(resourceKey));
        }

        ResourceKey = resourceKey;
    }

    /// <summary>Gets or sets the resource to find.</summary>
    public ThemeResource ResourceKey { get; set; }

    /// <inheritdoc/>
    protected override object? ProvideValue() => UiApplication.Current.TryFindResource(ResourceKey.ToString());
}

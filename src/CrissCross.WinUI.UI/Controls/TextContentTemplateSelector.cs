// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Gives text content its own template and leaves all other content as it is.</summary>
[System.Diagnostics.DebuggerDisplay("TextContentTemplateSelector: {TextTemplate}")]
public sealed partial class TextContentTemplateSelector : DataTemplateSelector
{
    /// <summary>Gets or sets the template for content that is a string.</summary>
    public DataTemplate? TextTemplate { get; set; }

    /// <inheritdoc />
    protected override DataTemplate? SelectTemplateCore(object item) => item is string ? TextTemplate : null;

    /// <inheritdoc />
    protected override DataTemplate? SelectTemplateCore(object item, DependencyObject container) => SelectTemplateCore(item);
}

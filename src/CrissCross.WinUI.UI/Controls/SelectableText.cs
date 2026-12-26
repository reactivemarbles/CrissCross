// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Turns a text editor into plain text that the user can select but not change.</summary>
internal static class SelectableText
{
    /// <summary>Applies or removes the read-only look of an editor.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="readOnlyProperty">The property that makes the editor read-only.</param>
    /// <param name="templateKey">The resource key of the template without a frame.</param>
    /// <param name="enabled">True to show selectable text. False to restore the editor.</param>
    internal static void Apply(Control editor, DependencyProperty readOnlyProperty, string templateKey, bool enabled)
    {
        if (!enabled)
        {
            editor.ClearValue(readOnlyProperty);
            editor.ClearValue(Control.TemplateProperty);
            return;
        }

        editor.SetValue(readOnlyProperty, true);
        if (ThemeResources.Find(editor, templateKey) is not ControlTemplate template)
        {
            return;
        }

        editor.Template = template;
    }
}

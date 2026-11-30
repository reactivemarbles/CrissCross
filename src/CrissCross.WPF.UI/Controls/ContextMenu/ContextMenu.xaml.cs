// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Styles.Controls;
#else
namespace CrissCross.WPF.UI.Styles.Controls;
#endif

/// <summary>
/// Overwrites ContextMenu-Style for some UIElements (like RichTextBox) that don't take the default ContextMenu-Style by
/// default.
/// <para>The code inside this CodeBehind-Class forces this ContextMenu-Style on these UIElements through Reflection
/// (because it is only accessible through Reflection it is also only possible through CodeBehind and not XAML).</para>
/// This Code is based on a StackOverflow-Answer: https://stackoverflow.com/a/56736232/9759874.
/// </summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ContextMenu : ResourceDictionary
{
    /// <summary>Initializes a new instance of the <see cref="ContextMenu"/> class.</summary>
    public ContextMenu()
    {
        // Run asynchronously so the other resource dictionaries are loaded before adding entries.
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(OnResourceDictionaryLoaded));
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Provides the OnResourceDictionaryLoaded member.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnResourceDictionaryLoaded() => AddEditorContextMenuDefaultStyle(typeof(Application).Assembly);

    /// <summary>Provides the AddEditorContextMenuDefaultStyle member.</summary>
    /// <param name="currentAssembly">The currentAssembly value.</param>
    private void AddEditorContextMenuDefaultStyle(Assembly currentAssembly)
    {
        var editorContextMenuType = Type.GetType(
            $"System.Windows.Documents.TextEditorContextMenu+EditorContextMenu, {currentAssembly}");

        if (editorContextMenuType is null || this["UiContextMenu"] is not Style contextMenuStyle)
        {
            return;
        }

        var editorContextMenuStyle = new Style(editorContextMenuType, contextMenuStyle);
        Add(editorContextMenuType, editorContextMenuStyle);
    }
}

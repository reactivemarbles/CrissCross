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

/// <summary>Applies the CrissCross context menu style to WPF text editors such as rich text boxes.</summary>
/// <remarks>
/// WPF creates these menus using an internal type. The dictionary looks up that type at runtime because XAML cannot name it.
/// Based on the approach at https://stackoverflow.com/a/56736232/9759874.
/// </remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ContextMenu : ResourceDictionary
{
    /// <summary>Initializes a new instance of the <see cref="ContextMenu"/> class.</summary>
    /// <remarks>The dictionary queues style registration on the current dispatcher so other dictionaries can load first.</remarks>
    public ContextMenu()
    {
        // Run asynchronously so the other resource dictionaries are loaded before adding entries.
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(OnResourceDictionaryLoaded));
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Looks for the editor context menu type in WPF's application assembly.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnResourceDictionaryLoaded() => AddEditorContextMenuDefaultStyle(typeof(Application).Assembly);

    /// <summary>Adds the editor menu style only when both the internal type and the base style are available.</summary>
    /// <param name="currentAssembly">The WPF assembly to search for the internal editor context menu type.</param>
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

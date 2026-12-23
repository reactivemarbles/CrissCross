// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Platform.Storage;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks what the editor does with files and text that are dragged onto it in a window.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextBoxDropTests
{
    /// <summary>The text that is dropped.</summary>
    private const string Dropped = "dropped";

    /// <summary>The longest time to wait for the editor to read a file.</summary>
    private static readonly TimeSpan ReadTimeout = TimeSpan.FromMinutes(1);

    /// <summary>A point on the editor.</summary>
    private static readonly Point Target = new(20, 20);

    /// <summary>Checks a parent never sees a drop that the editor takes, even while the file is still being read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextFile_IsHandledBeforeItIsRead()
    {
        using var folder = new DropFolder();
        var editor = new Editor();
        using var host = new ControlHost(editor);
        var unhandled = 0;
        host.Window.AddHandler(DragDrop.DropEvent, (_, _) => unhandled++);
        Drop(host, await folder.AddFileAsync(host, "note.txt"));
        await Assert.That(unhandled).IsEqualTo(0);
        await Assert.That(() => editor.PlainText).WaitsFor(static text => text.IsEqualTo(Dropped), ReadTimeout);
    }

    /// <summary>Checks a picture that is not allowed does not stop the text file that is dropped with it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextFile_IsInsertedAfterARefusedPicture()
    {
        using var folder = new DropFolder();
        var editor = new Editor { IsImageDropEnabled = false };
        using var host = new ControlHost(editor);
        Drop(host, await folder.AddFileAsync(host, "photo.png"), await folder.AddFileAsync(host, "note.txt"));
        await Assert.That(() => editor.PlainText).WaitsFor(static text => text.IsEqualTo(Dropped), ReadTimeout);
    }

    /// <summary>Checks a folder is never inserted as a picture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Folder_IsRefused()
    {
        using var folder = new DropFolder();
        var editor = new Editor();
        using var host = new ControlHost(editor);
        var unhandled = 0;
        host.Window.AddHandler(DragDrop.DropEvent, (_, _) => unhandled++);
        Drop(host, await folder.AddFolderAsync(host, "photos.png"));
        await Assert.That(editor.Html ?? string.Empty).IsEmpty();
        await Assert.That(unhandled).IsEqualTo(0);
    }

    /// <summary>Checks nothing is inserted when the editor refuses drops.</summary>
    /// <param name="isReadOnly">Whether the editor is read only, instead of having drops turned off.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Text_IsRefusedWhenDropsAreOff(bool isReadOnly)
    {
        var editor = new Editor { IsReadOnly = isReadOnly, IsDragDropEnabled = isReadOnly };
        using var host = new ControlHost(editor);
        Drop(host, DataTransferItem.CreateText(Dropped));
        await Assert.That(editor.PlainText).IsEmpty();
    }

    /// <summary>Checks the editor leaves a drop alone when something else has handled it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HandledText_IsIgnored()
    {
        var editor = new Editor { EditMode = RichTextEditMode.Edit };
        using var host = new ControlHost(editor);
        var inner = host.Find<global::Avalonia.Controls.TextBox>("PART_TextBox");
        DragDrop.SetAllowDrop(inner, true);
        inner.AddHandler(DragDrop.DragOverEvent, static (_, e) => e.Handled = true);
        inner.AddHandler(DragDrop.DropEvent, static (_, e) => e.Handled = true);
        Drop(host, DataTransferItem.CreateText(Dropped));
        await Assert.That(editor.PlainText).IsEmpty();
    }

    /// <summary>Drags items over the editor and drops them.</summary>
    /// <param name="host">The window with the editor.</param>
    /// <param name="items">The items.</param>
    /// <remarks>The editor may still be reading files afterwards.</remarks>
    private static void Drop(ControlHost host, params DataTransferItem[] items)
    {
        var data = new DataTransfer();
        foreach (var item in items)
        {
            data.Add(item);
        }

        foreach (var type in new[] { RawDragEventType.DragEnter, RawDragEventType.DragOver, RawDragEventType.Drop })
        {
            host.Window.DragDrop(Target, type, data, DragDropEffects.Copy);
        }
    }

    /// <summary>A temporary folder with files to drop.</summary>
    private sealed class DropFolder : IDisposable
    {
        /// <summary>The path of the folder.</summary>
        private readonly string _path = Directory.CreateTempSubdirectory("crisscross-drop-").FullName;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => Directory.Delete(_path, recursive: true);

        /// <summary>Adds a file with the dropped text.</summary>
        /// <param name="host">The window that opens the file.</param>
        /// <param name="name">The name of the file.</param>
        /// <returns>The item to drop.</returns>
        internal async Task<DataTransferItem> AddFileAsync(ControlHost host, string name)
        {
            var path = Path.Combine(_path, name);
            await File.WriteAllTextAsync(path, Dropped);
            return DataTransferItem.CreateFile((await host.Window.StorageProvider.TryGetFileFromPathAsync(path))!);
        }

        /// <summary>Adds a folder.</summary>
        /// <param name="host">The window that opens the folder.</param>
        /// <param name="name">The name of the folder.</param>
        /// <returns>The item to drop.</returns>
        internal async Task<DataTransferItem> AddFolderAsync(ControlHost host, string name)
        {
            var path = Directory.CreateDirectory(Path.Combine(_path, name)).FullName;
            return DataTransferItem.CreateFile((await host.Window.StorageProvider.TryGetFolderFromPathAsync(path))!);
        }
    }
}

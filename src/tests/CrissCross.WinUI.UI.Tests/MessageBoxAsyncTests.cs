// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using NativeWindow = Microsoft.UI.Xaml.Window;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the results of a <see cref="MessageBoxAsync"/>.</summary>
public sealed class MessageBoxAsyncTests
{
    /// <summary>The title of a standard request.</summary>
    private const string StandardTitle = "Standard";

    /// <summary>The title of a custom request.</summary>
    private const string CustomTitle = "Custom";

    /// <summary>The maximum wait for a hosted message request or its response.</summary>
    private static readonly TimeSpan DialogTimeout = TimeSpan.FromSeconds(10);

    /// <summary>Each custom button has a result of its own.</summary>
    /// <param name="index">The position of the button.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, CustomMessageBoxResult.Custom0)]
    [Arguments(5, CustomMessageBoxResult.Custom5)]
    [Arguments(MessageBoxAsync.MaximumCustomButtons - 1, CustomMessageBoxResult.Custom9)]
    public async Task GetCustomResult_FollowsThePosition(int index, CustomMessageBoxResult expected) =>
        await Assert.That(MessageBoxAsync.GetCustomResult(index)).IsEqualTo(expected);

    /// <summary>Each standard request displays its requested buttons and returns the command that answered it.</summary>
    /// <param name="button">The standard button set.</param>
    /// <param name="count">The number of displayed buttons.</param>
    /// <param name="index">The button to activate.</param>
    /// <param name="expected">The result from that button.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(MessageBoxButton.OK, 1, 0, MessageBoxResult.OK)]
    [Arguments(MessageBoxButton.OKCancel, 2, 1, MessageBoxResult.Cancel)]
    [Arguments(MessageBoxButton.YesNo, 2, 1, MessageBoxResult.No)]
    [Arguments(MessageBoxButton.YesNoCancel, 3, 0, MessageBoxResult.Yes)]
    public async Task MessageBoxShow_ReturnsTheSelectedStandardResult(MessageBoxButton button, int count, int index, MessageBoxResult expected)
    {
        MessageBoxResult? result = null;
        await WithMessageBoxAsync(async (dialog, requester, _) =>
        {
            var request = requester.MessageBoxShow("[b]Question[/b]", "Title", button);

            await Assert.That(dialog.Title).IsEqualTo("Title");
            await Assert.That(dialog.Visibility).IsEqualTo(Visibility.Visible);
            await Assert.That(dialog.Buttons.Count).IsEqualTo(count);
            var message = await Assert.That(dialog.Message).IsTypeOf<BBCodeBlock>();
            await Assert.That(message?.BBCode).IsEqualTo("[b]Question[/b]");

            dialog.Buttons[index].Command.Execute(null);

            result = await request.WaitAsync(DialogTimeout);
            await Assert.That(dialog.Visibility).IsEqualTo(Visibility.Collapsed);
        });

        await Assert.That(result).IsEqualTo(expected);
    }

    /// <summary>Requests wait their turn and custom dialogs show only the supported number of buttons.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MessageBoxShow_QueuesCustomRequests()
    {
        CustomMessageBoxResult? result = null;
        await WithMessageBoxAsync(async (dialog, requester, _) =>
        {
            var standard = requester.MessageBoxShow("First", StandardTitle);
            string[] labels = ["One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven"];
            var custom = requester.MessageBoxShow(new CustomMessageBoxRequest { Title = CustomTitle, BBCode = "Next", Buttons = labels });

            await Assert.That(dialog.Title).IsEqualTo(StandardTitle);
            dialog.OkButton.Command.Execute(null);
            await Assert.That(await standard.WaitAsync(DialogTimeout)).IsEqualTo(MessageBoxResult.OK);

            await Assert.That(await TestWindow.WaitUntil(() => dialog.Title == CustomTitle && dialog.Visibility == Visibility.Visible)).IsTrue();
            await Assert.That(dialog.Buttons.Count).IsEqualTo(MessageBoxAsync.MaximumCustomButtons);
            var last = dialog.Buttons[^1];
            await Assert.That(last.Content).IsEqualTo("Ten");
            last.Command.Execute(null);

            result = await custom.WaitAsync(DialogTimeout);
            await Assert.That(dialog.Visibility).IsEqualTo(Visibility.Collapsed);
        });

        await Assert.That(result).IsEqualTo(CustomMessageBoxResult.Custom9);
    }

    /// <summary>Removing the hosted control completes an active standard request without a choice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageBoxShow_UnloadingCompletesStandardRequest()
    {
        MessageBoxResult? result = null;
        await WithMessageBoxAsync(async (_, requester, window) =>
        {
            var request = requester.MessageBoxShow("Question", StandardTitle);
            window.Content = null;
            result = await request.WaitAsync(DialogTimeout);
        });

        await Assert.That(result).IsEqualTo(MessageBoxResult.None);
    }

    /// <summary>Removing the hosted control completes an active custom request without a choice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageBoxShow_UnloadingCompletesCustomRequest()
    {
        CustomMessageBoxResult? result = null;
        await WithMessageBoxAsync(async (_, requester, window) =>
        {
            var request = requester.MessageBoxShow(new CustomMessageBoxRequest { Title = CustomTitle, BBCode = "Question", Buttons = (string[])["Continue"] });
            window.Content = null;
            result = await request.WaitAsync(DialogTimeout);
        });

        await Assert.That(result).IsEqualTo(CustomMessageBoxResult.None);
    }

    /// <summary>Runs a message test in a registered window that hosts the real control.</summary>
    /// <param name="check">The assertions to run after the dialog has registered for requests.</param>
    /// <returns>The completion of the hosted test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task WithMessageBoxAsync(Func<MessageBoxAsync, ICanShowMessages, NativeWindow, Task> check) =>
        WinUiThread.Run(async () =>
        {
            var owner = $"TestDialog_{Guid.NewGuid():N}";
            var dialog = new MessageBoxAsync { Name = owner, Visibility = Visibility.Visible };
            var window = new NativeWindow { Content = dialog };
            var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            dialog.Loaded += (_, _) => _ = loaded.TrySetResult();

            UiApplication.Current.RegisterWindow(window);
            window.Activate();
            try
            {
                await loaded.Task.WaitAsync(DialogTimeout);
                await check(dialog, new TestMessageRequester(owner), window);
            }
            finally
            {
                window.Close();
            }
        });

    /// <summary>Routes a message request to the named test window.</summary>
    /// <param name="Owner">The name of the message listener.</param>
    private sealed record TestMessageRequester(string Owner) : ICanShowMessages;
}

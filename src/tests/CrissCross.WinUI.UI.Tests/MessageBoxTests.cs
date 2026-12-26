// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using WinRT.Interop;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using NativeWindow = Microsoft.UI.Xaml.Window;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Interop;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Interop;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the results of a <see cref="MessageBox"/>.</summary>
public sealed class MessageBoxTests
{
    /// <summary>The maximum wait for a dialog to finish.</summary>
    private const int CompletionTimeoutSeconds = 10;

    /// <summary>The primary and the secondary button have a result. The close button has none.</summary>
    /// <param name="button">The button.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(Controls.MessageBoxButton.Primary, Controls.MessageBoxResult.Primary)]
    [Arguments(Controls.MessageBoxButton.Secondary, Controls.MessageBoxResult.Secondary)]
    [Arguments(Controls.MessageBoxButton.Close, Controls.MessageBoxResult.None)]
    public async Task GetResult_IdentifiesTheButton(Controls.MessageBoxButton button, Controls.MessageBoxResult expected) =>
        await Assert.That(MessageBox.GetResult(button)).IsEqualTo(expected);

    /// <summary>The template command closes a shown message box with the selected result.</summary>
    /// <param name="button">The button chosen by the user.</param>
    /// <param name="expected">The result returned by the message box.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Controls.MessageBoxButton.Primary, Controls.MessageBoxResult.Primary)]
    [Arguments(Controls.MessageBoxButton.Secondary, Controls.MessageBoxResult.Secondary)]
    [Arguments(Controls.MessageBoxButton.Close, Controls.MessageBoxResult.None)]
    public async Task ShowDialogAsync_ButtonReturnsSelectedResult(Controls.MessageBoxButton button, Controls.MessageBoxResult expected)
    {
        var result = Controls.MessageBoxResult.None;
        await WinUiThread.Run(async () =>
        {
            var box = new MessageBox();
            var showing = box.ShowDialogAsync(false);
            ((ICommand)box.TemplateButtonCommand!).Execute(button);

            result = await showing.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
            await Assert.That(async () => await box.ShowDialogAsync(false)).Throws<InvalidOperationException>();
        });
        await Assert.That(result).IsEqualTo(expected);
    }

    /// <summary>Cancellation closes a shown message box and completes its task as canceled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowDialogAsync_CancellationClosesWindow()
    {
        var isCanceled = false;
        await WinUiThread.Run(async () =>
        {
            var box = new MessageBox();
            using var cancellation = new CancellationTokenSource();
            var showing = box.ShowDialogAsync(false, cancellation.Token);
            await cancellation.CancelAsync();

            await Assert.That(async () => await showing.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds))).Throws<OperationCanceledException>();
            await Assert.That(async () => await box.ShowDialogAsync(false)).Throws<InvalidOperationException>();
            isCanceled = showing.IsCanceled;
        });
        await Assert.That(isCanceled).IsTrue();
    }

    /// <summary>A token canceled before showing leaves the message box available for a later request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowDialogAsync_PreCanceledTokenDoesNotConsumeWindow()
    {
        var result = Controls.MessageBoxResult.None;
        var wasCanceled = false;
        await WinUiThread.Run(async () =>
        {
            var box = new MessageBox();
            using var cancellation = new CancellationTokenSource();
            await cancellation.CancelAsync();
            var canceled = box.ShowDialogAsync(false, cancellation.Token);
            try
            {
                _ = await canceled.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
            }
            catch (OperationCanceledException)
            {
                wasCanceled = true;
            }

            var showing = box.ShowDialogAsync(false);
            ((ICommand)box.TemplateButtonCommand!).Execute(Controls.MessageBoxButton.Primary);
            result = await showing.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
        });

        await Assert.That(wasCanceled).IsTrue();
        await Assert.That(result).IsEqualTo(Controls.MessageBoxResult.Primary);
    }

    /// <summary>Destroying a shown window completes its request without a button result.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowDialogAsync_DestroyingWindowReturnsNone()
    {
        var result = Controls.MessageBoxResult.Primary;
        await WinUiThread.Run(async () =>
        {
            var box = new MessageBox();
            var showing = box.ShowDialogAsync(false);
            box.AppWindow.Destroy();
            result = await showing.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
        });

        await Assert.That(result).IsEqualTo(Controls.MessageBoxResult.None);
    }

    /// <summary>Window properties use the same message, labels, icons and styles as the native chrome.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AppearanceProperties_ConfigureTheNativeChrome()
    {
        var primaryEnabled = true;
        await WinUiThread.Run(async () =>
        {
            var box = new MessageBox();
            try
            {
                var chrome = (MessageBoxChrome)box.Chrome;
                var icon = new SymbolIcon(SymbolRegular.Info24);
                var template = (DataTemplate)XamlReader.Load(
                    "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><TextBlock Text=\"Message\" /></DataTemplate>");
                box.Message = "Changes available";
                box.ContentTemplate = template;
                box.ShowTitle = false;
                box.PrimaryButtonText = "Install";
                box.SecondaryButtonText = "Later";
                box.CloseButtonText = "Dismiss";
                box.PrimaryButtonIcon = icon;
                box.SecondaryButtonIcon = new SymbolIcon(SymbolRegular.Clock24);
                box.CloseButtonIcon = new SymbolIcon(SymbolRegular.Dismiss24);
                box.PrimaryButtonAppearance = ControlAppearance.Primary;
                box.SecondaryButtonAppearance = ControlAppearance.Caution;
                box.CloseButtonAppearance = ControlAppearance.Transparent;
                box.IsPrimaryButtonEnabled = false;
                box.IsSecondaryButtonEnabled = false;

                await Assert.That(box.Message).IsEqualTo(chrome.Content);
                await Assert.That(box.ContentTemplate).IsSameReferenceAs(chrome.ContentTemplate);
                await Assert.That(box.ShowTitle).IsFalse();
                await Assert.That(box.PrimaryButtonText).IsEqualTo(chrome.PrimaryButtonText);
                await Assert.That(box.SecondaryButtonText).IsEqualTo(chrome.SecondaryButtonText);
                await Assert.That(box.CloseButtonText).IsEqualTo(chrome.CloseButtonText);
                await Assert.That(box.PrimaryButtonIcon).IsSameReferenceAs(icon);
                await Assert.That(box.SecondaryButtonIcon).IsSameReferenceAs(chrome.SecondaryButtonIcon);
                await Assert.That(box.CloseButtonIcon).IsSameReferenceAs(chrome.CloseButtonIcon);
                await Assert.That(box.PrimaryButtonAppearance).IsEqualTo(chrome.PrimaryButtonAppearance);
                await Assert.That(box.SecondaryButtonAppearance).IsEqualTo(chrome.SecondaryButtonAppearance);
                await Assert.That(box.CloseButtonAppearance).IsEqualTo(chrome.CloseButtonAppearance);
                await Assert.That(box.IsSecondaryButtonEnabled).IsFalse();
                primaryEnabled = box.IsPrimaryButtonEnabled;
            }
            finally
            {
                ((NativeWindow)box).Close();
            }
        });

        await Assert.That(primaryEnabled).IsFalse();
    }

    /// <summary>A modal message loads over its owner and handles the system's request to close it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowDialogAsync_OwnerStaysOpenAfterTheSystemClosesTheDialog()
    {
        var result = Controls.MessageBoxResult.Primary;
        await WinUiThread.Run(async () =>
        {
            var owner = new NativeWindow { Content = new NativeGrid() };
            UiApplication.Current.RegisterWindow(owner);
            owner.Activate();
            try
            {
                var box = new MessageBox { Owner = owner, Message = "Verify the changes" };
                await Assert.That(box.Activate).Throws<InvalidOperationException>();
                await Assert.That(box.Close).Throws<InvalidOperationException>();
                var showing = box.ShowDialogAsync();
                await Assert.That(await TestWindow.WaitUntil(() => box.Chrome.IsLoaded && box.AppWindow.IsVisible)).IsTrue();
                await Assert.That(NativeMethods.RequestClose(WindowNative.GetWindowHandle(box))).IsTrue();
                result = await showing.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
                await Assert.That(owner.AppWindow.IsVisible).IsTrue();
            }
            finally
            {
                owner.Close();
            }
        });

        await Assert.That(result).IsEqualTo(Controls.MessageBoxResult.None);
    }
}

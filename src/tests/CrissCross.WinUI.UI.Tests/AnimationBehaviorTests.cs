// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks GIF loading and event dispatch on an image in a window.</summary>
public sealed class AnimationBehaviorTests
{
    /// <summary>The maximum time to wait for a load notification.</summary>
    private const int LoadTimeoutSeconds = 10;

    /// <summary>The number of image notifications after loading two sources.</summary>
    private const int ExpectedImageCalls = 2;

    /// <summary>A stream loads into a paused animator and clearing the source removes it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SourceStream_LoadsAndClearsAnimator()
    {
        var streamRemainsReadable = false;
        await WinUiThread.Run(async () =>
        {
            await using var stream = new GifBuilder(".").Frame("0").ToStream();
            var image = new Microsoft.UI.Xaml.Controls.Image();
            var loaded = new TaskCompletionSource<AnimationLoadedEventArgs>(TaskCreationOptions.RunContinuationsAsynchronously);
            AnimationBehavior.AddLoadedHandler(image, (sender, args) => _ = loaded.TrySetResult(args));
            AnimationBehavior.SetAutoStart(image, false);
            AnimationBehavior.SetSourceStream(image, stream);

            await TestWindow.Show(image, async () =>
            {
                var args = await loaded.Task.WaitAsync(TimeSpan.FromSeconds(LoadTimeoutSeconds));
                var animator = AnimationBehavior.GetAnimator(image);
                await Assert.That(args.Source).IsSameReferenceAs(image);
                await Assert.That(animator).IsNotNull();
                await Assert.That(animator!.FrameCount).IsEqualTo(1);
                await Assert.That(image.Source).IsNotNull();
                await animator.ShowFirstFrameAsync();
                await Assert.That(animator.IsPaused).IsTrue();

                AnimationBehavior.SetSourceStream(image, null);
                await Assert.That(AnimationBehavior.GetAnimator(image)).IsNull();
                await Assert.That(image.Source).IsNull();
                streamRemainsReadable = stream.CanRead;
            });
        });
        await Assert.That(streamRemainsReadable).IsTrue();
    }

    /// <summary>Load notifications bubble to the parent until the image handles them.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Loaded_StopsBubblingWhenHandled()
    {
        var finalParentCalls = 0;
        await WinUiThread.Run(async () =>
        {
            await using var first = new GifBuilder(".").Frame("0").ToStream();
            await using var second = new GifBuilder(".").Frame("1").ToStream();
            var image = new Microsoft.UI.Xaml.Controls.Image();
            var panel = new Microsoft.UI.Xaml.Controls.Grid();
            panel.Children.Add(image);
            var imageCalls = 0;
            var parentCalls = 0;
            var handle = false;
            AnimationBehavior.AddLoadedHandler(image, (_, args) =>
            {
                imageCalls++;
                args.Handled = handle;
            });
            AnimationBehavior.AddLoadedHandler(panel, (_, _) => parentCalls++);
            AnimationBehavior.SetAutoStart(image, false);
            AnimationBehavior.SetSourceStream(image, first);

            await TestWindow.Show(panel, async () =>
            {
                await Assert.That(await TestWindow.WaitUntil(() => parentCalls == 1)).IsTrue();
                handle = true;
                AnimationBehavior.SetSourceStream(image, second);
                await Assert.That(await TestWindow.WaitUntil(() => imageCalls == ExpectedImageCalls)).IsTrue();
                finalParentCalls = parentCalls;
                await AnimationBehavior.GetAnimator(image)!.ShowFirstFrameAsync();
                AnimationBehavior.SetSourceStream(image, null);
            });
        });
        await Assert.That(finalParentCalls).IsEqualTo(1);
    }

    /// <summary>An invalid GIF reports a loading error without attaching an animator.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SourceStream_ReportsLoadingFailure()
    {
        AnimationErrorKind? errorKind = null;
        await WinUiThread.Run(async () =>
        {
            await using var stream = new GifBuilder(".").ToStream();
            var image = new Microsoft.UI.Xaml.Controls.Image();
            var failed = new TaskCompletionSource<AnimationErrorEventArgs>(TaskCreationOptions.RunContinuationsAsynchronously);
            AnimationBehavior.AddErrorHandler(image, (sender, args) => _ = failed.TrySetResult(args));
            AnimationBehavior.SetSourceStream(image, stream);

            await TestWindow.Show(image, async () =>
            {
                var args = await failed.Task.WaitAsync(TimeSpan.FromSeconds(LoadTimeoutSeconds));
                await Assert.That(args.Source).IsSameReferenceAs(image);
                errorKind = args.Kind;
                await Assert.That(args.Exception).IsNotNull();
                await Assert.That(AnimationBehavior.GetAnimator(image)).IsNull();
            });
        });
        await Assert.That(errorKind).IsEqualTo(AnimationErrorKind.Loading);
    }
}

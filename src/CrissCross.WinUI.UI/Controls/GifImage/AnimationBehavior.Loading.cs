// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Imaging;
using Windows.ApplicationModel;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#else
using CrissCross.WinUI.UI.Controls.Decoding;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Loads image sources and forwards the events of their animations.</summary>
public static partial class AnimationBehavior
{
    /// <summary>Raises an event on an image and then on each element that holds it, until a handler deals with it.</summary>
    /// <param name="source">The image that the event is about.</param>
    /// <param name="e">The event data.</param>
    internal static void Raise(Microsoft.UI.Xaml.Controls.Image source, AnimationEventArgs e)
    {
        for (DependencyObject? element = source; element is not null && !e.Handled; element = VisualTreeHelper.GetParent(element))
        {
            (element.GetValue(HandlersProperty) as AnimationEventHandlers)?.Invoke(element, e);
        }
    }

    /// <summary>Gets the handlers that an element holds, and creates an empty set the first time.</summary>
    /// <param name="d">The element. Other objects have no handlers.</param>
    /// <returns>The handlers, or null if the object is not an element.</returns>
    private static AnimationEventHandlers? GetHandlers(DependencyObject d)
    {
        if (d is not UIElement)
        {
            return null;
        }

        if (d.GetValue(HandlersProperty) is AnimationEventHandlers handlers)
        {
            return handlers;
        }

        handlers = new();
        d.SetValue(HandlersProperty, handlers);
        return handlers;
    }

    /// <summary>Reinitializes the image when its design-mode playback setting changes.</summary>
    /// <param name="d">The object whose attached setting changed. Non-image objects are ignored.</param>
    /// <param name="e">The property change data.</param>
    private static void AnimateInDesignModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (!DesignMode.DesignModeEnabled)
        {
            return;
        }

        SourceChanged(d, e);
    }

    /// <summary>Asks the current animator to refresh its repeat setting.</summary>
    /// <param name="d">The object whose attached repeat setting changed.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void RepeatBehaviorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        GetAnimator(d)?.OnRepeatBehaviorChanged();

    /// <summary>Applies a new playback speed to the current animator.</summary>
    /// <param name="d">The object whose attached speed setting changed.</param>
    /// <param name="e">The property change data.</param>
    private static void SpeedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (GetAnimator(d) is not { } animator)
        {
            return;
        }

        ApplySpeed(d, animator);
    }

    /// <summary>Reloads the image after its source or frame cache setting changes.</summary>
    /// <param name="d">The object with the changed setting. Non-image objects are ignored.</param>
    /// <param name="e">The property change data.</param>
    private static void SourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Microsoft.UI.Xaml.Controls.Image image)
        {
            return;
        }

        InitAnimation(image);
    }

    /// <summary>Passes an image's speed settings to its animator.</summary>
    /// <param name="d">The object that carries the settings.</param>
    /// <param name="animator">The animator that uses them.</param>
    private static void ApplySpeed(DependencyObject d, Animator animator)
    {
        var duration = GetAnimationDuration(d);
        animator.SetSpeed(
            duration is { HasTimeSpan: true } requested ? requested.TimeSpan : null,
            GetAnimationSpeedRatio(d));
    }

    /// <summary>Starts source loading for an attached image, or waits for the image to join the window first.</summary>
    /// <param name="image">The image to initialize. Its stream takes precedence over its URI.</param>
    private static void InitAnimation(Microsoft.UI.Xaml.Controls.Image image)
    {
        image.Loaded -= OnImageLoaded;
        image.Unloaded -= OnImageUnloaded;
        if (!image.IsLoaded)
        {
            image.Loaded += OnImageLoaded;
            return;
        }

        image.Unloaded += OnImageUnloaded;
        var request = ResetImage(image);
        _ = LoadAsync(image, request);
    }

    /// <summary>Loads the source of an image that joined a window.</summary>
    /// <param name="sender">The image.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnImageLoaded(object sender, RoutedEventArgs e) => InitAnimation((Microsoft.UI.Xaml.Controls.Image)sender);

    /// <summary>Stops playback for an image that left its window, and waits for its return.</summary>
    /// <param name="sender">The image.</param>
    /// <param name="e">The event data.</param>
    private static void OnImageUnloaded(object sender, RoutedEventArgs e)
    {
        var image = (Microsoft.UI.Xaml.Controls.Image)sender;
        if (image.IsLoaded)
        {
            // The image moved to another place in the window, and the event for its old place arrived late.
            return;
        }

        image.Unloaded -= OnImageUnloaded;
        image.Loaded += OnImageLoaded;
        _ = ResetImage(image);
    }

    /// <summary>Clears an image and makes the results of earlier load requests void.</summary>
    /// <param name="image">The image.</param>
    /// <returns>The number of the new load request.</returns>
    private static int ResetImage(Microsoft.UI.Xaml.Controls.Image image)
    {
        var request = GetRequest(image) + 1;
        image.SetValue(SeqNumProperty, request);
        image.Source = null;
        if (GetAnimator(image) is not { } animator)
        {
            return request;
        }

        animator.AnimationCompleted -= OnAnimatorCompleted;
        animator.AnimationStarted -= OnAnimatorStarted;
        animator.Error -= OnAnimatorError;
        animator.Dispose();
        image.SetValue(AnimatorProperty, null);
        return request;
    }

    /// <summary>Gets the number of an image's latest load request.</summary>
    /// <param name="image">The image.</param>
    /// <returns>The number. It is zero before the first request.</returns>
    private static int GetRequest(Microsoft.UI.Xaml.Controls.Image image) => (int)image.GetValue(SeqNumProperty);

    /// <summary>Loads the source of an image and reports failures through the error event.</summary>
    /// <param name="image">The image.</param>
    /// <param name="request">The number of the load request. A later request makes the result void.</param>
    /// <returns>A task that ends after loading and applying the start setting.</returns>
    private static async Task LoadAsync(Microsoft.UI.Xaml.Controls.Image image, int request)
    {
        try
        {
            var stream = GetSourceStream(image);
            var uri = stream is null ? UriLoader.Resolve(GetSourceUri(image), image.BaseUri) : null;
            if (stream is null && uri is null)
            {
                return;
            }

            if (DesignMode.DesignModeEnabled && !GetAnimateInDesignMode(image))
            {
                await ShowStaticImageAsync(image, stream, uri, request);
                return;
            }

            try
            {
                await PlayAsync(image, await CreateAnimatorAsync(image, stream, uri), request);
            }
            catch (InvalidSignatureException)
            {
                await ShowStaticImageAsync(image, stream, uri, request);
            }
        }
        catch (Exception exception)
        {
            if (GetRequest(image) != request)
            {
                return;
            }

            Raise(image, new AnimationErrorEventArgs(image, exception, AnimationErrorKind.Loading));
        }
    }

    /// <summary>Creates the animator for an image's source.</summary>
    /// <param name="image">The image.</param>
    /// <param name="stream">The source stream, or null to use the address.</param>
    /// <param name="uri">The absolute source address. It is used without a stream.</param>
    /// <returns>A task that supplies the animator.</returns>
    private static Task<ImageAnimator> CreateAnimatorAsync(Microsoft.UI.Xaml.Controls.Image image, Stream? stream, Uri? uri)
    {
        var repeatBehavior = GetRepeatBehavior(image);
        var cacheFrames = GetCacheFramesInMemory(image);
        return stream is not null
            ? ImageAnimator.CreateAsync(AsBuffered(stream), repeatBehavior, image, cacheFrames)
            : ImageAnimator.CreateAsync(uri!, repeatBehavior, CreateProgress(image), image, cacheFrames);
    }

    /// <summary>Wraps a stream so that small reads are fast.</summary>
    /// <param name="stream">The stream.</param>
    /// <returns>The buffered stream.</returns>
    private static Stream AsBuffered(Stream stream) => stream is BufferedStream ? stream : new BufferedStream(stream);

    /// <summary>Creates a progress receiver that raises the download event of an image.</summary>
    /// <param name="image">The image.</param>
    /// <returns>The receiver.</returns>
    private static Progress<int> CreateProgress(Microsoft.UI.Xaml.Controls.Image image) =>
        new(percentage => Raise(image, new DownloadProgressEventArgs(image, percentage)));

    /// <summary>Shows an animator's bitmap in an image and starts it if the image asks for that.</summary>
    /// <param name="image">The image.</param>
    /// <param name="animator">The new animator.</param>
    /// <param name="request">The number of the load request that created the animator.</param>
    /// <returns>A task that ends after playback starts or the first frame is shown.</returns>
    private static async Task PlayAsync(Microsoft.UI.Xaml.Controls.Image image, ImageAnimator animator, int request)
    {
        if (GetRequest(image) != request)
        {
            animator.Dispose();
            return;
        }

        image.SetValue(AnimatorProperty, animator);
        animator.Error += OnAnimatorError;
        animator.AnimationStarted += OnAnimatorStarted;
        animator.AnimationCompleted += OnAnimatorCompleted;
        ApplySpeed(image, animator);
        image.Source = animator.Bitmap;
        Raise(image, new AnimationLoadedEventArgs(image));
        if (GetAutoStart(image))
        {
            animator.Play();
            return;
        }

        await animator.ShowFirstFrameAsync();
    }

    /// <summary>Shows a source that is not a GIF, or the first frame of one in a designer.</summary>
    /// <param name="image">The image.</param>
    /// <param name="stream">The source stream, or null to use the address.</param>
    /// <param name="uri">The absolute source address. It is used without a stream.</param>
    /// <param name="request">The number of the load request.</param>
    /// <returns>A task that ends when the image shows the source.</returns>
    private static async Task ShowStaticImageAsync(Microsoft.UI.Xaml.Controls.Image image, Stream? stream, Uri? uri, int request)
    {
        var bitmap = new BitmapImage();
        if (stream is not null)
        {
            await SetSourceAsync(bitmap, stream);
        }
        else
        {
            await using var source = await UriLoader.GetStreamFromUriAsync(uri!, CreateProgress(image));
            await SetSourceAsync(bitmap, source);
        }

        if (GetRequest(image) != request)
        {
            return;
        }

        image.Source = bitmap;
        Raise(image, new AnimationLoadedEventArgs(image));
    }

    /// <summary>Decodes a stream from its start.</summary>
    /// <param name="bitmap">The bitmap that receives the pixels.</param>
    /// <param name="stream">The seekable stream.</param>
    /// <returns>A task that ends when the bitmap is decoded.</returns>
    private static async Task SetSourceAsync(BitmapImage bitmap, Stream stream)
    {
        _ = stream.Seek(0, SeekOrigin.Begin);
        await bitmap.SetSourceAsync(stream.AsRandomAccessStream());
    }

    /// <summary>Forwards the end of playback to the image and the elements that hold it.</summary>
    /// <param name="sender">The animator.</param>
    /// <param name="e">The event data, including the image.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnAnimatorCompleted(object? sender, AnimationCompletedEventArgs e) => Raise((Microsoft.UI.Xaml.Controls.Image)e.Source, e);

    /// <summary>Forwards the start of playback to the image and the elements that hold it.</summary>
    /// <param name="sender">The animator.</param>
    /// <param name="e">The event data, including the image.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnAnimatorStarted(object? sender, AnimationStartedEventArgs e) => Raise((Microsoft.UI.Xaml.Controls.Image)e.Source, e);

    /// <summary>Forwards a failure to the image and the elements that hold it.</summary>
    /// <param name="sender">The animator.</param>
    /// <param name="e">The event data, including the image.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnAnimatorError(object? sender, AnimationErrorEventArgs e) => Raise((Microsoft.UI.Xaml.Controls.Image)e.Source, e);
}

// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI.Controls.Decoding;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Extensions;
#else
using CrissCross.WPF.UI.Controls.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Adds GIF playback and load events to a WPF image through attached properties.</summary>
public static class AnimationBehavior
{
    /// <summary>The animate in design mode property.</summary>
    public static readonly DependencyProperty AnimateInDesignModeProperty = DependencyProperty.RegisterAttached(
        "AnimateInDesignMode",
        typeof(bool),
        typeof(AnimationBehavior),
        new(false, AnimateInDesignModeChanged));

    /// <summary>The animation completed event.</summary>
    public static readonly RoutedEvent AnimationCompletedEvent = EventManager.RegisterRoutedEvent(
        "AnimationCompleted",
        RoutingStrategy.Bubble,
        typeof(AnimationCompletedEventHandler),
        typeof(AnimationBehavior));

    /// <summary>The animation started event.</summary>
    public static readonly RoutedEvent AnimationStartedEvent = EventManager.RegisterRoutedEvent(
        "AnimationStarted",
        RoutingStrategy.Bubble,
        typeof(AnimationStartedEventHandler),
        typeof(AnimationBehavior));

    /// <summary>The animator property.</summary>
    public static readonly DependencyProperty AnimatorProperty = DependencyProperty.RegisterAttached(
        nameof(Animator),
        typeof(Animator),
        typeof(AnimationBehavior),
        new(null));

    /// <summary>The automatic start property.</summary>
    public static readonly DependencyProperty AutoStartProperty = DependencyProperty.RegisterAttached(
        "AutoStart",
        typeof(bool),
        typeof(AnimationBehavior),
        new(true));

    /// <summary>The cache frames in memory property.</summary>
    public static readonly DependencyProperty CacheFramesInMemoryProperty = DependencyProperty.RegisterAttached(
        "CacheFramesInMemory",
        typeof(bool),
        typeof(AnimationBehavior),
        new(false, SourceChanged));

    /// <summary>The download progress event.</summary>
    public static readonly RoutedEvent DownloadProgressEvent = EventManager.RegisterRoutedEvent(
        "DownloadProgress",
        RoutingStrategy.Bubble,
        typeof(DownloadProgressEventHandler),
        typeof(AnimationBehavior));

    /// <summary>The error event.</summary>
    public static readonly RoutedEvent ErrorEvent = EventManager.RegisterRoutedEvent(
        "Error",
        RoutingStrategy.Bubble,
        typeof(AnimationErrorEventHandler),
        typeof(AnimationBehavior));

    /// <summary>The loaded event.</summary>
    public static readonly RoutedEvent LoadedEvent = EventManager.RegisterRoutedEvent(
        "Loaded",
        RoutingStrategy.Bubble,
        typeof(RoutedEventHandler),
        typeof(AnimationBehavior));

    /// <summary>The repeat behavior property.</summary>
    public static readonly DependencyProperty RepeatBehaviorProperty = DependencyProperty.RegisterAttached(
        nameof(RepeatBehavior),
        typeof(RepeatBehavior),
        typeof(AnimationBehavior),
        new(default(RepeatBehavior), RepeatBehaviorChanged));

    /// <summary>The source stream property.</summary>
    public static readonly DependencyProperty SourceStreamProperty = DependencyProperty.RegisterAttached(
        "SourceStream",
        typeof(Stream),
        typeof(AnimationBehavior),
        new(null, SourceChanged));

    /// <summary>The source URI property.</summary>
    public static readonly DependencyProperty SourceUriProperty = DependencyProperty.RegisterAttached(
        "SourceUri",
        typeof(Uri),
        typeof(AnimationBehavior),
        new(null, SourceChanged));

    /// <summary>The load sequence number used to discard stale animation results.</summary>
    private static readonly DependencyProperty SeqNumProperty = DependencyProperty.RegisterAttached(
        "SeqNum",
        typeof(int),
        typeof(AnimationBehavior),
        new(0));

    /// <summary>Gets the location used to cache downloaded images.</summary>
    public static string DownloadCacheLocation => UriLoader.DownloadCacheLocation;

    /// <summary>Adds the animation completed handler.</summary>
    /// <param name="d">The UI element that receives the completion event. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for completion.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddAnimationCompletedHandler(DependencyObject d, AnimationCompletedEventHandler handler) =>
        (d as UIElement)?.AddHandler(AnimationCompletedEvent, handler);

    /// <summary>Adds the animation started handler.</summary>
    /// <param name="d">The UI element that receives the start event. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for playback start.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddAnimationStartedHandler(DependencyObject d, AnimationStartedEventHandler handler) =>
        (d as UIElement)?.AddHandler(AnimationStartedEvent, handler);

    /// <summary>Adds the download progress handler.</summary>
    /// <param name="d">The UI element that receives download updates. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for progress updates.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddDownloadProgressHandler(DependencyObject d, DownloadProgressEventHandler handler) =>
        (d as UIElement)?.AddHandler(DownloadProgressEvent, handler);

    /// <summary>Adds the error handler.</summary>
    /// <param name="d">The UI element that receives animation errors. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for errors.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddErrorHandler(DependencyObject d, AnimationErrorEventHandler handler) =>
        (d as UIElement)?.AddHandler(ErrorEvent, handler);

    /// <summary>Adds the loaded handler.</summary>
    /// <param name="d">The UI element that receives the image load event. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for image loading.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddLoadedHandler(DependencyObject d, RoutedEventHandler handler) =>
        (d as UIElement)?.AddHandler(LoadedEvent, handler);

    /// <summary>Reads whether the image animates in the WPF designer.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns><c>true</c> to animate in the designer; otherwise, <c>false</c>, the default.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static bool GetAnimateInDesignMode(DependencyObject obj)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));

        return (bool)obj.GetValue(AnimateInDesignModeProperty);
    }

    /// <summary>Returns the playback controller attached to an image.</summary>
    /// <param name="obj">The object that carries the attached animator.</param>
    /// <returns>The current animator, or null if no animation is attached.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public static Animator GetAnimator(DependencyObject obj)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));

        return (Animator)obj.GetValue(AnimatorProperty);
    }

    /// <summary>Reads whether playback starts after the image loads.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns><c>true</c> to start playback, the default. <c>false</c> shows the first frame.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    [AttachedPropertyBrowsableForType(typeof(System.Windows.Controls.Image))]
    public static bool GetAutoStart(DependencyObject obj)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));

        return (bool)obj.GetValue(AutoStartProperty);
    }

    /// <summary>Reads whether to decode and hold frame data before playback.</summary>
    /// <param name="element">The object that carries the attached setting.</param>
    /// <returns><c>true</c> to keep frame data in memory. <c>false</c>, the default, decodes frames as needed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is null.</exception>
    [AttachedPropertyBrowsableForType(typeof(System.Windows.Controls.Image))]
    public static bool GetCacheFramesInMemory(DependencyObject element)
    {
        ThrowHelper.ThrowIfNull(element, nameof(element));

        return (bool)element.GetValue(CacheFramesInMemoryProperty);
    }

    /// <summary>Reads the playback repeat setting.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns>The requested repeat behavior. The default follows the source GIF's repeat count.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    [AttachedPropertyBrowsableForType(typeof(System.Windows.Controls.Image))]
    public static RepeatBehavior GetRepeatBehavior(DependencyObject obj)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));

        return (RepeatBehavior)obj.GetValue(RepeatBehaviorProperty);
    }

    /// <summary>Returns the stream chosen as the animation source.</summary>
    /// <param name="obj">The object that carries the attached source.</param>
    /// <returns>The source stream, or null if no stream is set.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    [AttachedPropertyBrowsableForType(typeof(System.Windows.Controls.Image))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public static Stream GetSourceStream(DependencyObject obj)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));

        return (Stream)obj.GetValue(SourceStreamProperty);
    }

    /// <summary>Returns the configured image URI before base URI resolution.</summary>
    /// <param name="image">The image that carries the attached source.</param>
    /// <returns>The configured URI, or null if none is set.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> is null.</exception>
    [AttachedPropertyBrowsableForType(typeof(System.Windows.Controls.Image))]
    public static Uri GetSourceUri(System.Windows.Controls.Image image)
    {
        ThrowHelper.ThrowIfNull(image, nameof(image));

        return (Uri)image.GetValue(SourceUriProperty);
    }

    /// <summary>Removes the animation completed handler.</summary>
    /// <param name="d">The UI element that holds the completion callback. Other objects are ignored.</param>
    /// <param name="handler">The completion callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveAnimationCompletedHandler(DependencyObject d, AnimationCompletedEventHandler handler) =>
        (d as UIElement)?.RemoveHandler(AnimationCompletedEvent, handler);

    /// <summary>Removes the animation started handler.</summary>
    /// <param name="d">The UI element that holds the start callback. Other objects are ignored.</param>
    /// <param name="handler">The playback start callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveAnimationStartedHandler(DependencyObject d, AnimationStartedEventHandler handler) =>
        (d as UIElement)?.RemoveHandler(AnimationStartedEvent, handler);

    /// <summary>Removes the download progress handler.</summary>
    /// <param name="d">The UI element that holds the download callback. Other objects are ignored.</param>
    /// <param name="handler">The download progress callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveDownloadProgressHandler(DependencyObject d, DownloadProgressEventHandler handler) =>
        (d as UIElement)?.RemoveHandler(DownloadProgressEvent, handler);

    /// <summary>Removes the error handler.</summary>
    /// <param name="d">The UI element that holds the error callback. Other objects are ignored.</param>
    /// <param name="handler">The error callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveErrorHandler(DependencyObject d, AnimationErrorEventHandler handler) =>
        (d as UIElement)?.RemoveHandler(ErrorEvent, handler);

    /// <summary>Removes the loaded handler.</summary>
    /// <param name="d">The UI element that holds the load callback. Other objects are ignored.</param>
    /// <param name="handler">The image load callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveLoadedHandler(DependencyObject d, RoutedEventHandler handler) =>
        (d as UIElement)?.RemoveHandler(LoadedEvent, handler);

    /// <summary>Sets whether the image animates in the WPF designer.</summary>
    /// <param name="obj">The object that receives the attached setting.</param>
    /// <param name="value"><c>true</c> for playback in the designer; otherwise, <c>false</c> for a static preview.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetAnimateInDesignMode(DependencyObject obj, bool value)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));

        obj.SetValue(AnimateInDesignModeProperty, value);
    }

    /// <summary>Sets whether playback starts when the image loads.</summary>
    /// <param name="obj">The object that receives the attached setting.</param>
    /// <param name="value"><c>true</c> to start playback after loading; otherwise, <c>false</c> to show the first frame.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetAutoStart(DependencyObject obj, bool value)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));

        obj.SetValue(AutoStartProperty, value);
    }

    /// <summary>Sets how frame data is decoded and reloads the source if the setting changes.</summary>
    /// <param name="element">The object that receives the attached setting.</param>
    /// <param name="value"><c>true</c> to preload frame data; otherwise, <c>false</c> to decode frames as needed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is null.</exception>
    public static void SetCacheFramesInMemory(DependencyObject element, bool value)
    {
        ThrowHelper.ThrowIfNull(element, nameof(element));

        element.SetValue(CacheFramesInMemoryProperty, value);
    }

    /// <summary>Changes the shared download cache location.</summary>
    /// <param name="value">The directory to use for downloaded images.</param>
    public static void SetDownloadCacheLocation(string value) => UriLoader.DownloadCacheLocation = value;

    /// <summary>Sets playback repetition. The animator rewinds if the effective repeat setting changes.</summary>
    /// <param name="obj">The object that carries the attached animator.</param>
    /// <param name="value">The repeat setting. Use the default to follow the source GIF's repeat count.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetRepeatBehavior(DependencyObject obj, RepeatBehavior value)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));

        obj.SetValue(RepeatBehaviorProperty, value);
    }

    /// <summary>Sets the source stream and reloads the image when it changes.</summary>
    /// <param name="obj">The object that receives the attached source.</param>
    /// <param name="value">The image stream. A stream takes precedence over a configured URI.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetSourceStream(DependencyObject obj, Stream value)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));

        obj.SetValue(SourceStreamProperty, value);
    }

    /// <summary>Clears the attached source URI. Use a source stream to supply an image in code.</summary>
    /// <param name="image">The image whose attached URI should be cleared.</param>
    /// <param name="value">Pass null to clear the URI.</param>
    /// <exception cref="ArgumentException">A non-null URI was supplied.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> is null.</exception>
    public static void SetSourceUri(System.Windows.Controls.Image image, Uri value)
    {
        if (value is not null)
        {
            throw new ArgumentException("SourceUri can't be set directly. Use SourceStream instead.");
        }

        ThrowHelper.ThrowIfNull(image, nameof(image));

        image.SetValue(SourceUriProperty, value);
    }

    /// <summary>Raises a routed download progress event on the image.</summary>
    /// <param name="image">The image whose source is downloading.</param>
    /// <param name="downloadPercentage">The reported download progress as a percentage.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void OnDownloadProgress(System.Windows.Controls.Image image, int downloadPercentage) =>
        image.RaiseEvent(new DownloadProgressEventArgs(image, downloadPercentage));

    /// <summary>Raises a routed animation error on the image.</summary>
    /// <param name="image">The image whose animation failed.</param>
    /// <param name="exception">The underlying error.</param>
    /// <param name="kind">The stage of animation that failed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void OnError(System.Windows.Controls.Image image, Exception exception, AnimationErrorKind kind) =>
        image.RaiseEvent(new AnimationErrorEventArgs(image, exception, kind));

    /// <summary>Reinitializes the image when its design-mode playback setting changes.</summary>
    /// <param name="d">The object whose attached setting changed. Non-image objects are ignored.</param>
    /// <param name="e">The property change data.</param>
    private static void AnimateInDesignModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not System.Windows.Controls.Image image)
        {
            return;
        }

        InitAnimation(image);
    }

    /// <summary>Forwards playback completion through the source image's routed events.</summary>
    /// <param name="sender">The animator reporting completion.</param>
    /// <param name="e">The completion data, including the source image.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void AnimatorAnimationCompleted(object? sender, AnimationCompletedEventArgs e) =>
        (e.Source as System.Windows.Controls.Image)?.RaiseEvent(e);

    /// <summary>Forwards playback start through the source image's routed events.</summary>
    /// <param name="sender">The animator reporting playback start.</param>
    /// <param name="e">The start data, including the source image.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void AnimatorAnimationStarted(object? sender, AnimationStartedEventArgs e) =>
        RaiseAnimationEvent(e.Source as System.Windows.Controls.Image, e);

    /// <summary>Raises an animation routed event on its image source.</summary>
    /// <param name="image">The image source.</param>
    /// <param name="eventArgs">The routed event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void RaiseAnimationEvent(System.Windows.Controls.Image? image, RoutedEventArgs eventArgs) =>
        image?.RaiseEvent(eventArgs);

    /// <summary>Forwards an animator error through the source element's routed events.</summary>
    /// <param name="sender">The animator reporting the error.</param>
    /// <param name="e">The error data, including the source element.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void AnimatorError(object? sender, AnimationErrorEventArgs e) => (e.Source as UIElement)?.RaiseEvent(e);

    /// <summary>Substitutes a static preview when animation is disabled in the designer.</summary>
    /// <param name="image">The image that would show the animation.</param>
    /// <param name="sourceUri">The source URI to preview if no stream was supplied.</param>
    /// <param name="sourceStream">The stream to preview when present.</param>
    /// <returns><c>true</c> if animated loading should continue; otherwise, <c>false</c>.</returns>
    private static bool CheckDesignMode(System.Windows.Controls.Image image, Uri? sourceUri, Stream? sourceStream)
    {
        if (!IsInDesignMode(image) || GetAnimateInDesignMode(image))
        {
            return true;
        }

        try
        {
            if (sourceStream is not null)
            {
                SetStaticImage(image, sourceStream);
            }
            else if (sourceUri is not null)
            {
                image.Source = new BitmapImage { UriSource = sourceUri };
            }
        }
        catch
        {
            image.Source = null!;
        }

        return false;
    }

    /// <summary>Detaches, disposes and clears the image's current animator, if present.</summary>
    /// <param name="image">The image that owns the attached animator.</param>
    private static void ClearAnimatorCore(System.Windows.Controls.Image image)
    {
        var animator = GetAnimator(image);
        if (animator is null)
        {
            return;
        }

        animator.AnimationCompleted -= AnimatorAnimationCompleted;
        animator.AnimationStarted -= AnimatorAnimationStarted;
        animator.Error -= AnimatorError;
        animator.Dispose();
        SetAnimator(image, null);
    }

    /// <summary>Resolves a relative source URI against the image's base URI.</summary>
    /// <param name="image">The image that carries the source and base URI.</param>
    /// <returns>The absolute URI, or null if the image has no source URI.</returns>
    /// <exception cref="InvalidOperationException">The source URI is relative and the image has no base URI.</exception>
    private static Uri? GetAbsoluteUri(System.Windows.Controls.Image image)
    {
        var uri = GetSourceUri(image);
        if (uri is null)
        {
            return null;
        }

        if (!uri.IsAbsoluteUri)
        {
            var baseUri = ((IUriContext)image).BaseUri;
            if (baseUri is not null)
            {
                uri = new(baseUri, uri);
            }
            else
            {
                throw new InvalidOperationException("Relative URI can't be resolved");
            }
        }

        return uri;
    }

    /// <summary>Reads the identifier for the object's current load.</summary>
    /// <param name="obj">The object that carries the load sequence number.</param>
    /// <returns>The attached sequence number. Its initial value is zero.</returns>
    private static int GetSeqNum(DependencyObject obj) => (int)obj.GetValue(SeqNumProperty);

    /// <summary>Removes the one-time load handler and initializes the image source.</summary>
    /// <param name="sender">The image that joined the visual tree.</param>
    /// <param name="e">The WPF load event data.</param>
    private static void Image_Loaded(object sender, RoutedEventArgs e)
    {
        var image = (System.Windows.Controls.Image)sender;
        image.Loaded -= Image_Loaded;
        InitAnimation(image);
    }

    /// <summary>Invalidates the current load, clears playback and arranges to reload when the image returns.</summary>
    /// <param name="sender">The image that left the visual tree.</param>
    /// <param name="e">The WPF unload event data.</param>
    private static void Image_Unloaded(object sender, RoutedEventArgs e)
    {
        var image = (System.Windows.Controls.Image)sender;
        image.Unloaded -= Image_Unloaded;
        image.Loaded += Image_Loaded;
        var seqNum = GetSeqNum(image) + 1;
        SetSeqNum(image, seqNum);
        image.Source = null!;
        ClearAnimatorCore(image);

        // Removed forced GC.Collect and GC.WaitForPendingFinalizers for performance reasons.
    }

    /// <summary>Starts source loading for an attached image, or waits for the image to load first.</summary>
    /// <param name="image">The image to initialize. Its stream takes precedence over its URI.</param>
    private static void InitAnimation(System.Windows.Controls.Image image)
    {
        if (IsLoaded(image))
        {
            image.Unloaded += Image_Unloaded;
        }
        else
        {
            image.Loaded += Image_Loaded;
            return;
        }

        var seqNum = GetSeqNum(image) + 1;
        SetSeqNum(image, seqNum);

        image.Source = null!;
        ClearAnimatorCore(image);

        try
        {
            var stream = GetSourceStream(image);
            if (stream is not null)
            {
                _ = InitAnimationAsync(
                    image,
                    stream.AsBuffered(),
                    GetRepeatBehavior(image),
                    seqNum,
                    GetCacheFramesInMemory(image));
                return;
            }

            var uri = GetAbsoluteUri(image);
            if (uri is not null)
            {
                _ = InitAnimationAsync(image, uri, GetRepeatBehavior(image), seqNum, GetCacheFramesInMemory(image));
            }
        }
        catch (Exception ex)
        {
            OnError(image, ex, AnimationErrorKind.Loading);
        }
    }

    /// <summary>Loads a URI as a GIF, with download progress and a static fallback for other formats.</summary>
    /// <param name="image">The image that receives the loaded source.</param>
    /// <param name="sourceUri">The absolute URI to load.</param>
    /// <param name="repeatBehavior">The repeat rule to apply if the source is a GIF.</param>
    /// <param name="seqNum">The request number used to discard a GIF result after the source changes.</param>
    /// <param name="cacheFrameDataInMemory">Whether to keep decoded frame data for playback.</param>
    /// <returns>A task that ends after loading and applying the configured start behavior.</returns>
    private static async Task InitAnimationAsync(
        System.Windows.Controls.Image image,
        Uri sourceUri,
        RepeatBehavior repeatBehavior,
        int seqNum,
        bool cacheFrameDataInMemory)
    {
        if (!CheckDesignMode(image, sourceUri, null))
        {
            return;
        }

        try
        {
            var progress = new Progress<int>(percentage => OnDownloadProgress(image, percentage));
            var animator = await ImageAnimator.CreateAsync(
                sourceUri,
                repeatBehavior,
                progress,
                image,
                cacheFrameDataInMemory);

            // Check that the source hasn't changed while we were loading the animation
            if (GetSeqNum(image) != seqNum)
            {
                animator.Dispose();
                return;
            }

            SetAnimatorCore(image, animator);
            OnLoaded(image);
            await StartAsync(image, animator);
        }
        catch (InvalidSignatureException)
        {
            await SetStaticImageAsync(image, sourceUri);
            OnLoaded(image);
        }
        catch (Exception ex)
        {
            OnError(image, ex, AnimationErrorKind.Loading);
        }
    }

    /// <summary>Loads a stream as a GIF, with a static fallback for other formats.</summary>
    /// <param name="image">The image that receives the loaded source.</param>
    /// <param name="stream">The buffered source stream.</param>
    /// <param name="repeatBehavior">The repeat rule to apply if the source is a GIF.</param>
    /// <param name="seqNum">The request number used to discard a GIF result after the source changes.</param>
    /// <param name="cacheFrameDataInMemory">Whether to keep decoded frame data for playback.</param>
    /// <returns>A task that ends after loading and applying the configured start behavior.</returns>
    private static async Task InitAnimationAsync(
        System.Windows.Controls.Image image,
        Stream stream,
        RepeatBehavior repeatBehavior,
        int seqNum,
        bool cacheFrameDataInMemory)
    {
        if (!CheckDesignMode(image, null, stream))
        {
            return;
        }

        try
        {
            var animator = await ImageAnimator.CreateAsync(stream, repeatBehavior, image, cacheFrameDataInMemory);

            // Check that the source hasn't changed while we were loading the animation
            if (GetSeqNum(image) != seqNum)
            {
                animator.Dispose();
                return;
            }

            SetAnimatorCore(image, animator);
            OnLoaded(image);
            await StartAsync(image, animator);
        }
        catch (InvalidSignatureException)
        {
            SetStaticImage(image, stream);
            OnLoaded(image);
        }
        catch (Exception ex)
        {
            OnError(image, ex, AnimationErrorKind.Loading);
        }
    }

    /// <summary>Checks whether WPF is creating the object in a designer.</summary>
    /// <param name="obj">The object whose designer state is checked.</param>
    /// <returns><c>true</c> when the object is in design mode; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsInDesignMode(DependencyObject obj) => DesignerProperties.GetIsInDesignMode(obj);

    /// <summary>Checks the element's WPF load state.</summary>
    /// <param name="element">The element whose load state is checked.</param>
    /// <returns><c>true</c> if the element is loaded; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsLoaded(FrameworkElement element) => element.IsLoaded;

    /// <summary>Raises the animation behavior's routed load event.</summary>
    /// <param name="sender">The image whose source finished loading.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnLoaded(System.Windows.Controls.Image sender) => sender.RaiseEvent(new(LoadedEvent, sender));

    /// <summary>Asks the current animator to refresh its repeat setting.</summary>
    /// <param name="o">The object whose attached repeat setting changed.</param>
    /// <param name="e">The property change data.</param>
    private static void RepeatBehaviorChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
    {
        _ = e;

        GetAnimator(o)?.OnRepeatBehaviorChanged();
    }

    /// <summary>Stores or clears the attached animator.</summary>
    /// <param name="obj">The object that holds the animator.</param>
    /// <param name="value">The animator to attach, or null to clear it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SetAnimator(DependencyObject obj, Animator? value) => obj.SetValue(AnimatorProperty, value);

    /// <summary>Installs the animator, forwards its events and assigns its bitmap as the image source.</summary>
    /// <param name="image">The image that will show the animator's bitmap.</param>
    /// <param name="animator">The initialized animator to install.</param>
    private static void SetAnimatorCore(System.Windows.Controls.Image image, Animator animator)
    {
        SetAnimator(image, animator);
        animator.Error += AnimatorError;
        animator.AnimationStarted += AnimatorAnimationStarted;
        animator.AnimationCompleted += AnimatorAnimationCompleted;
        image.Source = animator.Bitmap;
    }

    /// <summary>Records the current load sequence number.</summary>
    /// <param name="obj">The object that tracks its load sequence.</param>
    /// <param name="value">The number that identifies the current load.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SetSeqNum(DependencyObject obj, int value) => obj.SetValue(SeqNumProperty, value);

    /// <summary>Displays a static bitmap from a stream and reports failures through the error event.</summary>
    /// <param name="image">The image that receives the bitmap.</param>
    /// <param name="stream">The seekable stream to read from the beginning.</param>
    private static void SetStaticImage(System.Windows.Controls.Image image, Stream stream)
    {
        try
        {
            SetStaticImageCore(image, stream);
        }
        catch (Exception ex)
        {
            OnError(image, ex, AnimationErrorKind.Loading);
        }
    }

    /// <summary>Loads a static bitmap from a URI and reports download progress or errors.</summary>
    /// <param name="image">The image that receives the bitmap.</param>
    /// <param name="sourceUri">The URI of the static source.</param>
    /// <returns>A task that ends when the bitmap is displayed or a load error is reported.</returns>
    private static async Task SetStaticImageAsync(System.Windows.Controls.Image image, Uri sourceUri)
    {
        try
        {
            var progress = new Progress<int>(percentage => OnDownloadProgress(image, percentage));
#if NET8_0_OR_GREATER
            await using var stream = await UriLoader.GetStreamFromUriAsync(sourceUri, progress);
#else
            using var stream = await UriLoader.GetStreamFromUriAsync(sourceUri, progress);
#endif
            SetStaticImageCore(image, stream);
        }
        catch (Exception ex)
        {
            OnError(image, ex, AnimationErrorKind.Loading);
        }
    }

    /// <summary>Decodes the full static bitmap before assigning it to the image.</summary>
    /// <param name="image">The image that receives the decoded bitmap.</param>
    /// <param name="stream">The seekable stream. The method rewinds it before decoding.</param>
    private static void SetStaticImageCore(System.Windows.Controls.Image image, Stream stream)
    {
        _ = stream.Seek(0, SeekOrigin.Begin);
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.StreamSource = stream;
        bmp.EndInit();
        image.Source = bmp;
    }

    /// <summary>Reloads the image after its source or frame cache setting changes.</summary>
    /// <param name="o">The object with the changed setting. Non-image objects are ignored.</param>
    /// <param name="e">The property change data.</param>
    private static void SourceChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (o is not System.Windows.Controls.Image image)
        {
            return;
        }

        InitAnimation(image);
    }

    /// <summary>Starts playback if requested. Otherwise, displays the first frame without starting playback.</summary>
    /// <param name="image">The image whose automatic start setting controls playback.</param>
    /// <param name="animator">The animator installed on the image.</param>
    /// <returns>A task that ends after playback starts or the first frame is shown.</returns>
    private static async Task StartAsync(System.Windows.Controls.Image image, Animator animator)
    {
        if (GetAutoStart(image))
        {
            animator.Play();
        }
        else
        {
            await animator.ShowFirstFrameAsync();
        }
    }
}

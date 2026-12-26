// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Adds GIF playback and load events to an image through attached properties.</summary>
public static partial class AnimationBehavior
{
    /// <summary>The animate in design mode property.</summary>
    public static readonly DependencyProperty AnimateInDesignModeProperty = DependencyProperty.RegisterAttached(
        "AnimateInDesignMode",
        typeof(bool),
        typeof(AnimationBehavior),
        new(false, AnimateInDesignModeChanged));

    /// <summary>The animation duration property.</summary>
    public static readonly DependencyProperty AnimationDurationProperty = DependencyProperty.RegisterAttached(
        "AnimationDuration",
        typeof(Duration?),
        typeof(AnimationBehavior),
        new(null, SpeedChanged));

    /// <summary>The animation speed ratio property.</summary>
    public static readonly DependencyProperty AnimationSpeedRatioProperty = DependencyProperty.RegisterAttached(
        "AnimationSpeedRatio",
        typeof(double?),
        typeof(AnimationBehavior),
        new(null, SpeedChanged));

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

    /// <summary>The handlers that an element holds for the events of the images inside it.</summary>
    private static readonly DependencyProperty HandlersProperty = DependencyProperty.RegisterAttached(
        "Handlers",
        typeof(object),
        typeof(AnimationBehavior),
        new(null));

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
        GetHandlers(d)?.Completed += handler;

    /// <summary>Adds the animation started handler.</summary>
    /// <param name="d">The UI element that receives the start event. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for playback start.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddAnimationStartedHandler(DependencyObject d, AnimationStartedEventHandler handler) =>
        GetHandlers(d)?.Started += handler;

    /// <summary>Adds the download progress handler.</summary>
    /// <param name="d">The UI element that receives download updates. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for progress updates.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddDownloadProgressHandler(DependencyObject d, DownloadProgressEventHandler handler) =>
        GetHandlers(d)?.DownloadProgress += handler;

    /// <summary>Adds the error handler.</summary>
    /// <param name="d">The UI element that receives animation errors. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for errors.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddErrorHandler(DependencyObject d, AnimationErrorEventHandler handler) =>
        GetHandlers(d)?.Error += handler;

    /// <summary>Adds the loaded handler.</summary>
    /// <param name="d">The UI element that receives the image load event. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for image loading.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddLoadedHandler(DependencyObject d, AnimationLoadedEventHandler handler) =>
        GetHandlers(d)?.Loaded += handler;

    /// <summary>Reads whether the image animates in a designer.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns><c>true</c> to animate in the designer; otherwise, <c>false</c>, the default.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static bool GetAnimateInDesignMode(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (bool)obj.GetValue(AnimateInDesignModeProperty);
    }

    /// <summary>Reads the requested duration of one pass through the frames.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns>The duration, or null to use the delays in the GIF.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static Duration? GetAnimationDuration(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (Duration?)obj.GetValue(AnimationDurationProperty);
    }

    /// <summary>Reads the playback speed multiplier.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns>The multiplier, or null for normal speed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static double? GetAnimationSpeedRatio(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (double?)obj.GetValue(AnimationSpeedRatioProperty);
    }

    /// <summary>Returns the playback controller attached to an image.</summary>
    /// <param name="obj">The object that carries the attached animator.</param>
    /// <returns>The current animator, or null if no animation is attached.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static Animator? GetAnimator(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (Animator?)obj.GetValue(AnimatorProperty);
    }

    /// <summary>Reads whether playback starts after the image loads.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns><c>true</c> to start playback, the default. <c>false</c> shows the first frame.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static bool GetAutoStart(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (bool)obj.GetValue(AutoStartProperty);
    }

    /// <summary>Reads whether to decode and hold frame data before playback.</summary>
    /// <param name="element">The object that carries the attached setting.</param>
    /// <returns><c>true</c> to keep frame data in memory. <c>false</c>, the default, decodes frames as needed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is null.</exception>
    public static bool GetCacheFramesInMemory(DependencyObject element)
    {
        ArgumentExceptionHelper.ThrowIfNull(element);

        return (bool)element.GetValue(CacheFramesInMemoryProperty);
    }

    /// <summary>Reads the playback repeat setting.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns>The requested repeat behavior. The default follows the source GIF's repeat count.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static RepeatBehavior GetRepeatBehavior(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (RepeatBehavior)obj.GetValue(RepeatBehaviorProperty);
    }

    /// <summary>Returns the stream chosen as the animation source.</summary>
    /// <param name="obj">The object that carries the attached source.</param>
    /// <returns>The source stream, or null if no stream is set.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static Stream? GetSourceStream(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (Stream?)obj.GetValue(SourceStreamProperty);
    }

    /// <summary>Returns the configured image URI before base URI resolution.</summary>
    /// <param name="image">The image that carries the attached source.</param>
    /// <returns>The configured URI, or null if none is set.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> is null.</exception>
    public static Uri? GetSourceUri(Microsoft.UI.Xaml.Controls.Image image)
    {
        ArgumentExceptionHelper.ThrowIfNull(image);

        return (Uri?)image.GetValue(SourceUriProperty);
    }

    /// <summary>Removes the animation completed handler.</summary>
    /// <param name="d">The UI element that holds the completion callback. Other objects are ignored.</param>
    /// <param name="handler">The completion callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveAnimationCompletedHandler(DependencyObject d, AnimationCompletedEventHandler handler) =>
        GetHandlers(d)?.Completed -= handler;

    /// <summary>Removes the animation started handler.</summary>
    /// <param name="d">The UI element that holds the start callback. Other objects are ignored.</param>
    /// <param name="handler">The playback start callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveAnimationStartedHandler(DependencyObject d, AnimationStartedEventHandler handler) =>
        GetHandlers(d)?.Started -= handler;

    /// <summary>Removes the download progress handler.</summary>
    /// <param name="d">The UI element that holds the download callback. Other objects are ignored.</param>
    /// <param name="handler">The download progress callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveDownloadProgressHandler(DependencyObject d, DownloadProgressEventHandler handler) =>
        GetHandlers(d)?.DownloadProgress -= handler;

    /// <summary>Removes the error handler.</summary>
    /// <param name="d">The UI element that holds the error callback. Other objects are ignored.</param>
    /// <param name="handler">The error callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveErrorHandler(DependencyObject d, AnimationErrorEventHandler handler) =>
        GetHandlers(d)?.Error -= handler;

    /// <summary>Removes the loaded handler.</summary>
    /// <param name="d">The UI element that holds the load callback. Other objects are ignored.</param>
    /// <param name="handler">The image load callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveLoadedHandler(DependencyObject d, AnimationLoadedEventHandler handler) =>
        GetHandlers(d)?.Loaded -= handler;

    /// <summary>Sets whether the image animates in a designer.</summary>
    /// <param name="obj">The object that receives the attached setting.</param>
    /// <param name="value"><c>true</c> for playback in the designer; otherwise, <c>false</c> for a static preview.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetAnimateInDesignMode(DependencyObject obj, bool value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(AnimateInDesignModeProperty, value);
    }

    /// <summary>Sets the duration of one pass through the frames.</summary>
    /// <param name="obj">The object that receives the attached setting.</param>
    /// <param name="value">The duration, or null to use the delays in the GIF.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetAnimationDuration(DependencyObject obj, Duration? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(AnimationDurationProperty, value);
    }

    /// <summary>Sets the playback speed multiplier.</summary>
    /// <param name="obj">The object that receives the attached setting.</param>
    /// <param name="value">The multiplier, or null for normal speed. Two plays twice as fast.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetAnimationSpeedRatio(DependencyObject obj, double? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(AnimationSpeedRatioProperty, value);
    }

    /// <summary>Sets whether playback starts when the image loads.</summary>
    /// <param name="obj">The object that receives the attached setting.</param>
    /// <param name="value"><c>true</c> to start playback after loading; otherwise, <c>false</c> to show the first frame.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetAutoStart(DependencyObject obj, bool value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(AutoStartProperty, value);
    }

    /// <summary>Sets how frame data is decoded and reloads the source if the setting changes.</summary>
    /// <param name="element">The object that receives the attached setting.</param>
    /// <param name="value"><c>true</c> to preload frame data; otherwise, <c>false</c> to decode frames as needed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is null.</exception>
    public static void SetCacheFramesInMemory(DependencyObject element, bool value)
    {
        ArgumentExceptionHelper.ThrowIfNull(element);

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
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(RepeatBehaviorProperty, value);
    }

    /// <summary>Sets the source stream and reloads the image when it changes.</summary>
    /// <param name="obj">The object that receives the attached source.</param>
    /// <param name="value">The image stream. A stream takes precedence over a configured URI.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetSourceStream(DependencyObject obj, Stream? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(SourceStreamProperty, value);
    }

    /// <summary>Sets the source address and reloads the image when it changes.</summary>
    /// <param name="image">The image that receives the attached source.</param>
    /// <param name="value">The image address, or null for no source. A source stream takes precedence.</param>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> is null.</exception>
    public static void SetSourceUri(Microsoft.UI.Xaml.Controls.Image image, Uri? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(image);

        image.SetValue(SourceUriProperty, value);
    }
}

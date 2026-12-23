// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Animations;
#else
namespace CrissCross.WinUI.UI.Animations;
#endif

/// <summary>Animates elements as they enter a frame when the device supports hardware acceleration.</summary>
/// <example>
/// <code lang="csharp">
/// TransitionAnimationProvider.ApplyTransition(MyFrameworkElement, Transition.FadeIn, 500);
/// </code>
/// </example>
public static class TransitionAnimationProvider
{
    /// <summary>The shortest transition the provider will run, in milliseconds.</summary>
    private const int MinimumDurationMilliseconds = 10;

    /// <summary>The longest transition the provider will run, in milliseconds.</summary>
    private const int MaximumDurationMilliseconds = 10_000;

    /// <summary>The distance a vertical slide starts below the final position, in device-independent pixels.</summary>
    private const double VerticalSlideOffset = 30D;

    /// <summary>The distance a horizontal slide starts from the final position, in device-independent pixels.</summary>
    private const double HorizontalSlideOffset = 50D;

    /// <summary>Starts the requested entrance animation on a WinUI element.</summary>
    /// <param name="element">The element to animate. It must be a <see cref="UIElement"/>.</param>
    /// <param name="type">The entrance animation. Use <see cref="Transition.None"/> to skip it.</param>
    /// <param name="duration">The duration in milliseconds. The method caps it at 10,000 milliseconds.</param>
    /// <returns><c>true</c> if the animation starts; otherwise, <c>false</c>.</returns>
    /// <remarks>The method skips animations shorter than 10 milliseconds or when hardware acceleration is unavailable.</remarks>
    public static bool ApplyTransition(object element, Transition type, int duration)
    {
        if (element is not UIElement uiElement
            || GetDuration(duration) is not { } length
            || GetEntrance(type) is not var (offsetX, offsetY, fades)
            || !HardwareAcceleration.IsSupported(RenderingTier.PartialAcceleration))
        {
            return false;
        }

        EntranceStoryboard.Begin(
            uiElement,
            offsetX,
            offsetY,
            fades,
            length,
            new CubicEase { EasingMode = EasingMode.EaseOut });
        return true;
    }

    /// <summary>Gets the length of a transition.</summary>
    /// <param name="milliseconds">The requested duration.</param>
    /// <returns>The capped duration, or null if the request is too short to show.</returns>
    internal static TimeSpan? GetDuration(int milliseconds) => milliseconds < MinimumDurationMilliseconds
        ? null
        : TimeSpan.FromMilliseconds(Math.Min(milliseconds, MaximumDurationMilliseconds));

    /// <summary>Gets where an element starts and whether it fades in.</summary>
    /// <param name="type">The entrance animation.</param>
    /// <returns>The distances from the final position and the fade, or null if the type has no animation.</returns>
    internal static (double OffsetX, double OffsetY, bool Fades)? GetEntrance(Transition type) => type switch
    {
        Transition.FadeIn => (0D, 0D, true),
        Transition.FadeInWithSlide => (0D, VerticalSlideOffset, true),
        Transition.SlideBottom => (0D, VerticalSlideOffset, false),
        Transition.SlideRight => (HorizontalSlideOffset, 0D, false),
        Transition.SlideLeft => (-HorizontalSlideOffset, 0D, false),
        _ => null,
    };
}

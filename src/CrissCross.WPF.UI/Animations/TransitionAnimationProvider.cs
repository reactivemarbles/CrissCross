// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Animations;
#else
namespace CrissCross.WPF.UI.Animations;
#endif

/// <summary>Animates elements as they enter a frame when the device supports hardware acceleration.</summary>
/// <example>
/// <code lang="csharp">
/// TransitionAnimationProvider.ApplyTransition(MyFrameworkElement, Transition.FadeIn, 500);
/// </code>
/// </example>
public static class TransitionAnimationProvider
{
    /// <summary>The fraction of each animation spent slowing down.</summary>
    private const double DefaultDecelerationRatio = 0.7D;

    /// <summary>The shortest transition the provider will run, in milliseconds.</summary>
    private const int MinimumDurationMilliseconds = 10;

    /// <summary>The longest transition the provider will run, in milliseconds.</summary>
    private const int MaximumDurationMilliseconds = 10_000;

    /// <summary>The distance a vertical slide starts below the final position, in device-independent pixels.</summary>
    private const double VerticalSlideOffset = 30D;

    /// <summary>The distance a horizontal slide starts from the final position, in device-independent pixels.</summary>
    private const double HorizontalSlideOffset = 50D;

    /// <summary>The midpoint of the element on each transform axis.</summary>
    private const double TransformOriginCenter = 0.5D;

    /// <summary>Starts the requested entrance animation on a WPF element.</summary>
    /// <param name="element">The element to animate. It must be a <see cref="UIElement"/>.</param>
    /// <param name="type">The entrance animation. Use <see cref="Transition.None"/> to skip it.</param>
    /// <param name="duration">The duration in milliseconds. The method caps it at 10,000 milliseconds.</param>
    /// <returns><c>true</c> if the animation starts; otherwise, <c>false</c>.</returns>
    /// <remarks>The method skips animations shorter than 10 milliseconds or when hardware acceleration is unavailable.</remarks>
    public static bool ApplyTransition(object element, Transition type, int duration)
    {
        if (type == Transition.None)
        {
            return false;
        }

        // Disable transitions for non-accelerated devices.
        if (!HardwareAcceleration.IsSupported(RenderingTier.PartialAcceleration))
        {
            return false;
        }

        if (element is not UIElement uiElement)
        {
            return false;
        }

        if (duration < MinimumDurationMilliseconds)
        {
            return false;
        }

        if (duration > MaximumDurationMilliseconds)
        {
            duration = MaximumDurationMilliseconds;
        }

        var timespanDuration = new Duration(TimeSpan.FromMilliseconds(duration));

        return type switch
        {
            Transition.FadeIn => ApplyTransition(uiElement, timespanDuration, FadeInTransition),
            Transition.FadeInWithSlide => ApplyTransition(uiElement, timespanDuration, FadeInWithSlideTransition),
            Transition.SlideBottom => ApplyTransition(uiElement, timespanDuration, SlideBottomTransition),
            Transition.SlideRight => ApplyTransition(uiElement, timespanDuration, SlideRightTransition),
            Transition.SlideLeft => ApplyTransition(uiElement, timespanDuration, SlideLeftTransition),
            _ => false,
        };
    }

    /// <summary>Runs the animation selected for the transition.</summary>
    /// <param name="uiElement">The animated UI element.</param>
    /// <param name="duration">The animation duration.</param>
    /// <param name="transition">The transition action.</param>
    /// <returns><see langword="true"/> after applying the transition.</returns>
    private static bool ApplyTransition(UIElement uiElement, Duration duration, Action<UIElement, Duration> transition)
    {
        transition(uiElement, duration);
        return true;
    }

    /// <summary>Fades the element from transparent to opaque.</summary>
    /// <param name="animatedUiElement">The element whose opacity changes.</param>
    /// <param name="duration">The time from transparent to opaque.</param>
    private static void FadeInTransition(UIElement animatedUiElement, Duration duration)
    {
        var opacityDoubleAnimation = new DoubleAnimation { Duration = duration, DecelerationRatio = DefaultDecelerationRatio, From = 0.0, To = 1.0, };

        animatedUiElement.BeginAnimation(UIElement.OpacityProperty, opacityDoubleAnimation);
    }

    /// <summary>Fades in the element as it slides up from below.</summary>
    /// <param name="animatedUiElement">The element whose opacity and vertical position change.</param>
    /// <param name="duration">The time for both animations.</param>
    private static void FadeInWithSlideTransition(UIElement animatedUiElement, Duration duration)
    {
        var translateDoubleAnimation = new DoubleAnimation { Duration = duration, DecelerationRatio = DefaultDecelerationRatio, From = VerticalSlideOffset, To = 0, };

        if (animatedUiElement.RenderTransform is not TranslateTransform)
        {
            animatedUiElement.SetCurrentValue(UIElement.RenderTransformProperty, new TranslateTransform(0, 0));
        }

        if (!animatedUiElement.RenderTransformOrigin.Equals(new(TransformOriginCenter, TransformOriginCenter)))
        {
            animatedUiElement.SetCurrentValue(
                UIElement.RenderTransformOriginProperty,
                new Point(TransformOriginCenter, TransformOriginCenter));
        }

        animatedUiElement.RenderTransform.BeginAnimation(TranslateTransform.YProperty, translateDoubleAnimation);

        var opacityDoubleAnimation = new DoubleAnimation { Duration = duration, DecelerationRatio = DefaultDecelerationRatio, From = 0.0, To = 1.0, };

        animatedUiElement.BeginAnimation(UIElement.OpacityProperty, opacityDoubleAnimation);
    }

    /// <summary>Slides the element into place from below.</summary>
    /// <param name="animatedUiElement">The element whose vertical position changes.</param>
    /// <param name="duration">The time to reach the final position.</param>
    private static void SlideBottomTransition(UIElement animatedUiElement, Duration duration)
    {
        var translateDoubleAnimation = new DoubleAnimation { Duration = duration, DecelerationRatio = DefaultDecelerationRatio, From = VerticalSlideOffset, To = 0, };

        if (animatedUiElement.RenderTransform is not TranslateTransform)
        {
            animatedUiElement.SetCurrentValue(UIElement.RenderTransformProperty, new TranslateTransform(0, 0));
        }

        if (!animatedUiElement.RenderTransformOrigin.Equals(new(TransformOriginCenter, TransformOriginCenter)))
        {
            animatedUiElement.SetCurrentValue(
                UIElement.RenderTransformOriginProperty,
                new Point(TransformOriginCenter, TransformOriginCenter));
        }

        animatedUiElement.RenderTransform.BeginAnimation(TranslateTransform.YProperty, translateDoubleAnimation);
    }

    /// <summary>Slides the element into place from the right.</summary>
    /// <param name="animatedUiElement">The element whose horizontal position changes.</param>
    /// <param name="duration">The time to reach the final position.</param>
    private static void SlideRightTransition(UIElement animatedUiElement, Duration duration)
    {
        var translateDoubleAnimation = new DoubleAnimation { Duration = duration, DecelerationRatio = DefaultDecelerationRatio, From = HorizontalSlideOffset, To = 0, };

        if (animatedUiElement.RenderTransform is not TranslateTransform)
        {
            animatedUiElement.SetCurrentValue(UIElement.RenderTransformProperty, new TranslateTransform(0, 0));
        }

        if (!animatedUiElement.RenderTransformOrigin.Equals(new(TransformOriginCenter, TransformOriginCenter)))
        {
            animatedUiElement.SetCurrentValue(
                UIElement.RenderTransformOriginProperty,
                new Point(TransformOriginCenter, TransformOriginCenter));
        }

        animatedUiElement.RenderTransform.BeginAnimation(TranslateTransform.XProperty, translateDoubleAnimation);
    }

    /// <summary>Slides the element into place from the left.</summary>
    /// <param name="animatedUiElement">The element whose horizontal position changes.</param>
    /// <param name="duration">The time to reach the final position.</param>
    private static void SlideLeftTransition(UIElement animatedUiElement, Duration duration)
    {
        var translateDoubleAnimation = new DoubleAnimation { Duration = duration, DecelerationRatio = DefaultDecelerationRatio, From = -HorizontalSlideOffset, To = 0, };

        if (animatedUiElement.RenderTransform is not TranslateTransform)
        {
            animatedUiElement.SetCurrentValue(UIElement.RenderTransformProperty, new TranslateTransform(0, 0));
        }

        if (!animatedUiElement.RenderTransformOrigin.Equals(new(TransformOriginCenter, TransformOriginCenter)))
        {
            animatedUiElement.SetCurrentValue(
                UIElement.RenderTransformOriginProperty,
                new Point(TransformOriginCenter, TransformOriginCenter));
        }

        animatedUiElement.RenderTransform.BeginAnimation(TranslateTransform.XProperty, translateDoubleAnimation);
    }
}

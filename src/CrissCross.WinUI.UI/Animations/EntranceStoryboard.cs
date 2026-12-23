// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Animations;
#else
namespace CrissCross.WinUI.UI.Animations;
#endif

/// <summary>Builds the animations that move and fade an element as it enters a frame.</summary>
internal static class EntranceStoryboard
{
    /// <summary>Animates an element to its normal place and opacity, then releases both properties.</summary>
    /// <param name="element">The element to animate.</param>
    /// <param name="offsetX">The horizontal distance from the final position at the start.</param>
    /// <param name="offsetY">The vertical distance from the final position at the start.</param>
    /// <param name="fades">True to start transparent.</param>
    /// <param name="duration">The length of the animation.</param>
    /// <param name="easing">The easing of the movement and the fade.</param>
    internal static void Begin(
        UIElement element,
        double offsetX,
        double offsetY,
        bool fades,
        TimeSpan duration,
        EasingFunctionBase easing)
    {
        var storyboard = new Storyboard();
        if (fades)
        {
            storyboard.Children.Add(Create(element, nameof(UIElement.Opacity), 0D, element.Opacity, duration, easing));
        }

        if (offsetX != 0D || offsetY != 0D)
        {
            if (element.RenderTransform is not TranslateTransform transform)
            {
                transform = new();
                element.RenderTransform = transform;
            }

            if (offsetX != 0D)
            {
                storyboard.Children.Add(Create(transform, nameof(TranslateTransform.X), offsetX, 0D, duration, easing));
            }

            if (offsetY != 0D)
            {
                storyboard.Children.Add(Create(transform, nameof(TranslateTransform.Y), offsetY, 0D, duration, easing));
            }
        }

        storyboard.Begin();
    }

    /// <summary>Creates the animation of one property. The property returns to its own value at the end.</summary>
    /// <param name="target">The object to animate.</param>
    /// <param name="property">The property name.</param>
    /// <param name="from">The first value.</param>
    /// <param name="to">The last value.</param>
    /// <param name="duration">The length of the animation.</param>
    /// <param name="easing">The easing.</param>
    /// <returns>The animation.</returns>
    private static DoubleAnimation Create(
        DependencyObject target,
        string property,
        double from,
        double to,
        TimeSpan duration,
        EasingFunctionBase easing)
    {
        var animation = new DoubleAnimation { From = from, To = to, Duration = new(duration), EasingFunction = easing };
        animation.FillBehavior = FillBehavior.Stop;
        Storyboard.SetTarget(animation, target);
        Storyboard.SetTargetProperty(animation, property);
        return animation;
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CrissCross.Plot.Interactivity;
using SkiaSharp;
using SkiaSharp.Views.Maui;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Provides MAUI input conversions and plot input processing.</summary>
internal static class MauiPlotExtensions
{
    /// <summary>Converts a pan gesture position to plot pixels.</summary>
    /// <param name="e">The pan event data.</param>
    extension(PanUpdatedEventArgs e)
    {
        /// <summary>Converts the accumulated pan distance to pixels.</summary>
        /// <returns>The pan position in pixels.</returns>
        internal Pixel ToPixel() => new(e.TotalX, e.TotalY);
    }

    /// <summary>Converts MAUI point positions to plot pixels.</summary>
    /// <param name="point">The MAUI point to convert.</param>
    extension(Point point)
    {
        /// <summary>Converts a point to pixels.</summary>
        /// <returns>The converted point.</returns>
        internal Pixel ToPixel() => new(point.X, point.Y);

        /// <summary>Converts a normalized point to scaled pixels.</summary>
        /// <param name="width">The width of the drawing area.</param>
        /// <param name="height">The height of the drawing area.</param>
        /// <returns>The converted point.</returns>
        internal Pixel ToPixelScaled(float width, float height) => new(point.X * width, point.Y * height);
    }

    /// <summary>Converts Skia point positions to plot pixels.</summary>
    /// <param name="point">The Skia point to convert.</param>
    extension(SKPoint point)
    {
        /// <summary>Converts a Skia point to pixels.</summary>
        /// <returns>The converted point.</returns>
        internal Pixel ToPixel() => new(point.X, point.Y);
    }

    /// <summary>Processes MAUI and Skia input events for the plot.</summary>
    /// <param name="processor">The plot input processor.</param>
    extension(UserInputProcessor processor)
    {
        /// <summary>Processes a pan gesture update.</summary>
        /// <param name="plot">The plot control.</param>
        /// <param name="e">The pan event data.</param>
        internal void ProcessPanUpdated(MauiPlot plot, PanUpdatedEventArgs e)
        {
            // The gesture only gives the distance moved, so every position is measured from one fixed point.
            // The distance is not set when the gesture ends, so the last position is kept for that.
            Pixel start = new(1, 1);
            plot.LastPixel = e.StatusType switch
            {
                GestureStatus.Started => start,
                GestureStatus.Running => start + e.ToPixel(),
                _ => plot.LastPixel,
            };

            IUserAction action = e.StatusType switch
            {
                GestureStatus.Started => new Interactivity.UserActions.LeftMouseDown(plot.LastPixel),
                GestureStatus.Running => new Interactivity.UserActions.MouseMove(plot.LastPixel),
                GestureStatus.Completed or GestureStatus.Canceled => new Interactivity.UserActions.LeftMouseUp(plot.LastPixel),
                _ => default(Interactivity.UserActions.Unknown),
            };

            processor.Process(action);
        }

        /// <summary>Processes a touch or mouse event from the drawing surface.</summary>
        /// <param name="e">The touch event data.</param>
        internal void ProcessTouch(SKTouchEventArgs e)
        {
            switch (e.ActionType)
            {
                case SKTouchAction.Pressed:
                {
                    processor.ProcessMouseDown(e);
                    break;
                }

                case SKTouchAction.Moved:
                {
                    processor.ProcessMouseMove(e);
                    break;
                }

                case SKTouchAction.Released:
                {
                    processor.ProcessMouseUp(e);
                    break;
                }

                case SKTouchAction.WheelChanged:
                {
                    processor.ProcessWheelChanged(e);
                    break;
                }

                case SKTouchAction.Cancelled:
                {
                    processor.ProcessLostFocus();
                    break;
                }

                default:
                    return;
            }

            // Without this, some platforms do not send the rest of a drag after the press.
            e.Handled = true;
        }

        /// <summary>Processes a pinch gesture update.</summary>
        /// <param name="plot">The plot control.</param>
        /// <param name="e">The pinch event data.</param>
        /// <param name="width">The width of the drawing area.</param>
        /// <param name="height">The height of the drawing area.</param>
        internal void ProcessPinchUpdated(MauiPlot plot, PinchGestureUpdatedEventArgs e, float width, float height)
        {
            if (e.Status != GestureStatus.Running || !processor.IsEnabled)
            {
                return;
            }

            var pixel = e.ScaleOrigin.ToPixelScaled(width, height);
            MouseAxisManipulation.MouseWheelZoom(plot.Plot, e.Scale, e.Scale, pixel, false);
            plot.Refresh();
        }

        /// <summary>Processes a desktop pointer press.</summary>
        /// <param name="e">The touch event data.</param>
        internal void ProcessMouseDown(SKTouchEventArgs e)
        {
            var pixel = e.Location.ToPixel();
            IUserAction action = e.MouseButton switch
            {
                SKMouseButton.Left => new Interactivity.UserActions.LeftMouseDown(pixel),
                SKMouseButton.Middle => new Interactivity.UserActions.MiddleMouseDown(pixel),
                SKMouseButton.Right => new Interactivity.UserActions.RightMouseDown(pixel),
                _ => default(Interactivity.UserActions.Unknown),
            };

            processor.Process(action);
        }

        /// <summary>Processes a desktop pointer release.</summary>
        /// <param name="e">The touch event data.</param>
        internal void ProcessMouseUp(SKTouchEventArgs e)
        {
            var pixel = e.Location.ToPixel();
            IUserAction action = e.MouseButton switch
            {
                SKMouseButton.Left => new Interactivity.UserActions.LeftMouseUp(pixel),
                SKMouseButton.Middle => new Interactivity.UserActions.MiddleMouseUp(pixel),
                SKMouseButton.Right => new Interactivity.UserActions.RightMouseUp(pixel),
                _ => default(Interactivity.UserActions.Unknown),
            };

            processor.Process(action);
        }

        /// <summary>Processes desktop pointer movement.</summary>
        /// <param name="e">The touch event data.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ProcessMouseMove(SKTouchEventArgs e) => processor.Process(new Interactivity.UserActions.MouseMove(e.Location.ToPixel()));

        /// <summary>Processes a desktop mouse-wheel update.</summary>
        /// <param name="e">The touch event data.</param>
        internal void ProcessWheelChanged(SKTouchEventArgs e)
        {
            var pixel = e.Location.ToPixel();
            IUserAction action = e.WheelDelta switch
            {
                > 0 => new Interactivity.UserActions.MouseWheelUp(pixel),
                _ => new Interactivity.UserActions.MouseWheelDown(pixel),
            };

            processor.Process(action);
        }
    }
}

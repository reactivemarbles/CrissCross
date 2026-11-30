// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Shows a rating as a row of stars. The user can change the rating with the pointer.</summary>
[System.Diagnostics.DebuggerDisplay("RatingControl: {Value}")]
public class RatingControl : TemplatedControl
{
    /// <summary>Property for <see cref="Value"/>.</summary>
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<RatingControl, double>(
        nameof(Value),
        0.0);

    /// <summary>Property for <see cref="MaxRating"/>.</summary>
    public static readonly StyledProperty<int> MaxRatingProperty = AvaloniaProperty.Register<RatingControl, int>(
        nameof(MaxRating),
        5);

    /// <summary>Property for <see cref="HalfStarEnabled"/>.</summary>
    public static readonly StyledProperty<bool> HalfStarEnabledProperty = AvaloniaProperty.Register<
        RatingControl,
        bool
    >(nameof(HalfStarEnabled), true);

    /// <summary>Property for <see cref="StarSize"/>.</summary>
    public static readonly StyledProperty<double> StarSizeProperty = AvaloniaProperty.Register<RatingControl, double>(
        nameof(StarSize),
        24.0);

    /// <summary>Property for <see cref="StarSpacing"/>.</summary>
    public static readonly StyledProperty<double> StarSpacingProperty = AvaloniaProperty.Register<
        RatingControl,
        double
    >(nameof(StarSpacing), 4.0);

    /// <summary>Property for <see cref="FilledBrush"/>.</summary>
    public static readonly StyledProperty<IBrush> FilledBrushProperty = AvaloniaProperty.Register<
        RatingControl,
        IBrush
    >(nameof(FilledBrush), Brushes.Gold);

    /// <summary>Property for <see cref="UnfilledBrush"/>.</summary>
    public static readonly StyledProperty<IBrush> UnfilledBrushProperty = AvaloniaProperty.Register<
        RatingControl,
        IBrush
    >(nameof(UnfilledBrush), Brushes.Gray);

    /// <summary>Property for <see cref="IsReadOnly"/>.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<RatingControl, bool>(
        nameof(IsReadOnly),
        false);

    /// <summary>Increment used for half-star ratings.</summary>
    private const double HalfStarIncrement = 0.5D;

    /// <summary>The template panel that holds the stars.</summary>
    private global::Avalonia.Controls.StackPanel? _starsPanel;

    /// <summary>
    /// Gets or sets the rating, in stars. The default is 0. The property setter limits the value to the range from 0 to <see cref="MaxRating"/>.
    /// </summary>
    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, Math.Clamp(value, 0, MaxRating));
    }

    /// <summary>Gets or sets the highest rating, which is also the number of stars. The default is 5.</summary>
    public int MaxRating
    {
        get => GetValue(MaxRatingProperty);
        set => SetValue(MaxRatingProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether half of a star can be selected. The default is <see langword="true"/>.</summary>
    public bool HalfStarEnabled
    {
        get => GetValue(HalfStarEnabledProperty);
        set => SetValue(HalfStarEnabledProperty, value);
    }

    /// <summary>Gets or sets the width and height of each star, in device-independent pixels. The default is 24.</summary>
    public double StarSize
    {
        get => GetValue(StarSizeProperty);
        set => SetValue(StarSizeProperty, value);
    }

    /// <summary>Gets or sets the space after each star, in device-independent pixels. The default is 4.</summary>
    public double StarSpacing
    {
        get => GetValue(StarSpacingProperty);
        set => SetValue(StarSpacingProperty, value);
    }

    /// <summary>Gets or sets the brush for the filled part of the stars. The default is gold.</summary>
    public IBrush FilledBrush
    {
        get => GetValue(FilledBrushProperty);
        set => SetValue(FilledBrushProperty, value);
    }

    /// <summary>Gets or sets the brush for the unfilled part of the stars. The default is gray.</summary>
    public IBrush UnfilledBrush
    {
        get => GetValue(UnfilledBrushProperty);
        set => SetValue(UnfilledBrushProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether pointer input is ignored. The default is <see langword="false"/>.</summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnApplyTemplate(e);

        _starsPanel = e.NameScope.Find<global::Avalonia.Controls.StackPanel>("PART_StarsPanel");
        UpdateStars();
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentNullException.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (
            change.Property != ValueProperty
            && change.Property != MaxRatingProperty
            && change.Property != FilledBrushProperty
            && change.Property != UnfilledBrushProperty
            && change.Property != StarSizeProperty
            && change.Property != StarSpacingProperty)
        {
            return;
        }

        UpdateStars();
    }

    /// <inheritdoc/>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnPointerPressed(e);

        if (IsReadOnly || _starsPanel is null)
        {
            return;
        }

        var position = e.GetPosition(_starsPanel);
        UpdateValueFromPosition(position);
    }

    /// <inheritdoc/>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnPointerMoved(e);

        if (IsReadOnly || _starsPanel is null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        var position = e.GetPosition(_starsPanel);
        UpdateValueFromPosition(position);
    }

    /// <summary>Sets the rating from a pointer position. Does nothing if the star panel is missing or has no width.</summary>
    /// <param name="position">The pointer position relative to the star panel.</param>
    private void UpdateValueFromPosition(Point position)
    {
        if (_starsPanel is null || _starsPanel.Bounds.Width == 0)
        {
            return;
        }

        var starIndex = position.X / (StarSize + StarSpacing);

        if (HalfStarEnabled)
        {
            var fractionalPart = starIndex - Math.Floor(starIndex);
            Value =
                fractionalPart < HalfStarIncrement
                    ? Math.Floor(starIndex) + HalfStarIncrement
                    : Math.Ceiling(starIndex);
        }
        else
        {
            Value = Math.Ceiling(starIndex);
        }

        Value = Math.Clamp(Value, 0, MaxRating);
    }

    /// <summary>Draws the stars again to match the current rating, count, size, spacing and brushes.</summary>
    private void UpdateStars()
    {
        if (_starsPanel is null)
        {
            return;
        }

        _starsPanel.Children.Clear();

        for (var i = 0; i < MaxRating; i++)
        {
            var fillPercentage = Math.Clamp(Value - i, 0, 1);

            var starContainer = new global::Avalonia.Controls.Grid { Width = StarSize, Height = StarSize, Margin = new(0, 0, StarSpacing, 0), };

            // Background (unfilled) star
            var unfilledStar = CreateStarPath(UnfilledBrush);
            starContainer.Children.Add(unfilledStar);

            // Foreground (filled) star with clip
            if (fillPercentage > 0)
            {
                var filledStar = CreateStarPath(FilledBrush);
                filledStar.Clip = new RectangleGeometry(new Rect(0, 0, StarSize * fillPercentage, StarSize));
                starContainer.Children.Add(filledStar);
            }

            _starsPanel.Children.Add(starContainer);
        }
    }

    /// <summary>Creates a five-pointed star shape at the current star size.</summary>
    /// <param name="fill">The brush that fills the star.</param>
    /// <returns>The new star shape.</returns>
    private global::Avalonia.Controls.Shapes.Path CreateStarPath(IBrush fill)
    {
        // Five-pointed star path
        return new global::Avalonia.Controls.Shapes.Path
        {
            Data = Geometry.Parse("M 12,0 L 15,9 L 24,9 L 17,15 L 20,24 L 12,18 L 4,24 L 7,15 L 0,9 L 9,9 Z"),
            Fill = fill,
            Stretch = Stretch.Uniform,
            Width = StarSize,
            Height = StarSize,
        };
    }
}

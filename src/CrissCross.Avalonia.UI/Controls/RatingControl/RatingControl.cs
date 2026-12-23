// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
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
        coerce: static (control, value) => CoerceRating(value, ((RatingControl)control).MaxRating));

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

    /// <summary>The outline of a star, shared by every star.</summary>
    private static readonly Geometry Star = Geometry.Parse("M 12,0 L 15,9 L 24,9 L 17,15 L 20,24 L 12,18 L 4,24 L 7,15 L 0,9 L 9,9 Z");

    /// <summary>The template panel that holds the stars.</summary>
    private global::Avalonia.Controls.StackPanel? _starsPanel;

    /// <summary>Gets or sets the rating, in stars. The default is 0. The property setter limits the value to the range from 0 to <see cref="MaxRating"/>.</summary>
    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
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

    /// <summary>Works out the rating at a position. Whole ratings and halves both round up, so the star under the pointer is included.</summary>
    /// <param name="position">The distance from the left edge of the first star.</param>
    /// <param name="starWidth">The width of a star and the space after it.</param>
    /// <param name="allowHalves">Whether half stars can be chosen.</param>
    /// <returns>The rating, which may be out of range.</returns>
    internal static double GetRating(double position, double starWidth, bool allowHalves)
    {
        const double halvesPerStar = 2;
        var stars = position / starWidth;
        return allowHalves ? Math.Ceiling(stars * halvesPerStar) / halvesPerStar : Math.Ceiling(stars);
    }

    /// <summary>Keeps a rating between zero and the largest one.</summary>
    /// <param name="value">The requested rating.</param>
    /// <param name="largest">The largest rating.</param>
    /// <returns>The rating to use.</returns>
    internal static double CoerceRating(double value, int largest) => double.IsNaN(value) ? 0 : Math.Clamp(value, 0, Math.Max(0, largest));

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        base.OnApplyTemplate(e);

        _starsPanel = e.NameScope.Find<global::Avalonia.Controls.StackPanel>("PART_StarsPanel");
        CreateStars();
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (change.Property == MaxRatingProperty)
        {
            CoerceValue(ValueProperty);
        }

        if (change.Property == ValueProperty)
        {
            UpdateFill();
        }
        else if (change.Property == MaxRatingProperty
            || change.Property == FilledBrushProperty
            || change.Property == UnfilledBrushProperty
            || change.Property == StarSizeProperty
            || change.Property == StarSpacingProperty)
        {
            CreateStars();
        }
    }

    /// <inheritdoc/>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        base.OnPointerPressed(e);

        if (IsReadOnly || _starsPanel is null)
        {
            return;
        }

        SetCurrentValue(ValueProperty, GetRating(e.GetPosition(_starsPanel).X, StarSize + StarSpacing, HalfStarEnabled));
    }

    /// <inheritdoc/>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        base.OnPointerMoved(e);

        if (IsReadOnly || _starsPanel is null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        SetCurrentValue(ValueProperty, GetRating(e.GetPosition(_starsPanel).X, StarSize + StarSpacing, HalfStarEnabled));
    }

    /// <summary>Creates every star again, after a change to their number, size or colors.</summary>
    private void CreateStars()
    {
        if (_starsPanel is null)
        {
            return;
        }

        _starsPanel.Children.Clear();
        for (var i = 0; i < MaxRating; i++)
        {
            _starsPanel.Children.Add(new global::Avalonia.Controls.Grid
            {
                Width = StarSize,
                Height = StarSize,
                Margin = new(0, 0, StarSpacing, 0),
                Children = { CreateStar(UnfilledBrush), CreateStar(FilledBrush) },
            });
        }

        UpdateFill();
    }

    /// <summary>Shows as much of each filled star as the rating covers.</summary>
    private void UpdateFill()
    {
        if (_starsPanel is null)
        {
            return;
        }

        for (var i = 0; i < _starsPanel.Children.Count; i++)
        {
            var filled = ((global::Avalonia.Controls.Grid)_starsPanel.Children[i]).Children[^1];
            var fraction = Math.Clamp(Value - i, 0, 1);
            filled.IsVisible = fraction > 0;
            filled.Clip = fraction < 1 ? new RectangleGeometry(new(0, 0, StarSize * fraction, StarSize)) : null;
        }
    }

    /// <summary>Creates a five-pointed star.</summary>
    /// <param name="fill">The color of the star.</param>
    /// <returns>The star.</returns>
    private global::Avalonia.Controls.Shapes.Path CreateStar(IBrush fill) =>
        new() { Data = Star, Fill = fill, Stretch = Stretch.Uniform, Width = StarSize, Height = StarSize };
}

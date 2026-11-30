// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a five-star rating and lets the user choose it with the pointer or arrow keys.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(RatingControl), "RatingControl.bmp")]
[TemplatePart(Name = "PART_Star1", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star2", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star3", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star4", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star5", Type = typeof(SymbolIcon))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class RatingControl : System.Windows.Controls.ContentControl
{
    /// <summary>Property for <see cref="Value"/>.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(RatingControl),
        new(0.0D, OnValuePropertyChanged));

    /// <summary>Property for <see cref="MaxRating"/>.</summary>
    public static readonly DependencyProperty MaxRatingProperty = DependencyProperty.Register(
        nameof(MaxRating),
        typeof(int),
        typeof(RatingControl),
        new(StarCount));

    /// <summary>Property for <see cref="HalfStarEnabled"/>.</summary>
    public static readonly DependencyProperty HalfStarEnabledProperty = DependencyProperty.Register(
        nameof(HalfStarEnabled),
        typeof(bool),
        typeof(RatingControl),
        new(true));

    /// <summary>Routed event for <see cref="ValueChanged"/>.</summary>
    public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(ValueChanged),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(RatingControl));

    /// <summary>Provides the number of stars displayed by the control.</summary>
    private const int StarCount = 5;

    /// <summary>Provides the number of selectable rating units per star.</summary>
    private const int RatingUnitsPerStar = 2;

    /// <summary>Provides the half-star rating increment.</summary>
    private const double HalfStarValue = 0.5D;

    /// <summary>Provides the percentage scale used for pointer offsets.</summary>
    private const int PercentageScale = 100;

    /// <summary>Provides the percentage represented by one selectable rating unit.</summary>
    private const int PercentagePerRatingUnit = PercentageScale / (StarCount * RatingUnitsPerStar);

    /// <summary>Provides the first star index.</summary>
    private const int FirstStarIndex = 0;

    /// <summary>Provides the second star index.</summary>
    private const int SecondStarIndex = 1;

    /// <summary>Provides the third star index.</summary>
    private const int ThirdStarIndex = 2;

    /// <summary>Provides the fourth star index.</summary>
    private const int FourthStarIndex = 3;

    /// <summary>Provides the fifth star index.</summary>
    private const int FifthStarIndex = 4;

    /// <summary>The fixed upper limit used by input and rendering.</summary>
    private const double MaxValue = StarCount;

    /// <summary>The lower limit, which represents no selected stars.</summary>
    private const double MinValue = 0.0D;

    /// <summary>The percentage points added to the pointer offset before it is rounded to a rating unit.</summary>
    private const int OffsetTolerance = 8;

    /// <summary>The symbol used for empty and fully filled stars.</summary>
    private const SymbolRegular StarSymbol = SymbolRegular.Star28;

    /// <summary>The symbol used for a half-filled star.</summary>
    private const SymbolRegular StarHalfSymbol = SymbolRegular.StarHalf28;

    /// <summary>The first star from the current template.</summary>
    private SymbolIcon? _symbolIconStarOne;

    /// <summary>The second star from the current template.</summary>
    private SymbolIcon? _symbolIconStarTwo;

    /// <summary>The third star from the current template.</summary>
    private SymbolIcon? _symbolIconStarThree;

    /// <summary>The fourth star from the current template.</summary>
    private SymbolIcon? _symbolIconStarFour;

    /// <summary>The fifth star from the current template.</summary>
    private SymbolIcon? _symbolIconStarFive;

    /// <summary>Occurs when the rating changes to a different value.</summary>
    public event EventHandler<RoutedEventArgs> ValueChanged
    {
        add => AddHandler(ValueChangedEvent, value);
        remove => RemoveHandler(ValueChangedEvent, value);
    }

    /// <summary>Describes how much of one star is filled.</summary>
    private enum StarValue
    {
        /// <summary>Represents the Empty value.</summary>
        Empty = 0,

        /// <summary>Represents the HalfFilled value.</summary>
        HalfFilled = 1,

        /// <summary>Represents the Filled value.</summary>
        Filled = 2,
    }

    /// <summary>Gets or sets the rating. The control clamps it to the range from zero to five.</summary>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the configured maximum rating. The current input handling still uses the fixed five-star limit.</summary>
    public int MaxRating
    {
        get => (int)GetValue(MaxRatingProperty);
        set => SetValue(MaxRatingProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can select half stars.</summary>
    public bool HalfStarEnabled
    {
        get => (bool)GetValue(HalfStarEnabledProperty);
        set => SetValue(HalfStarEnabledProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Is called when Template is changed.</summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (GetTemplateChild("PART_Star1") is SymbolIcon starOne)
        {
            _symbolIconStarOne = starOne;
        }

        if (GetTemplateChild("PART_Star2") is SymbolIcon starTwo)
        {
            _symbolIconStarTwo = starTwo;
        }

        if (GetTemplateChild("PART_Star3") is SymbolIcon starThree)
        {
            _symbolIconStarThree = starThree;
        }

        if (GetTemplateChild("PART_Star4") is SymbolIcon starFour)
        {
            _symbolIconStarFour = starFour;
        }

        if (GetTemplateChild("PART_Star5") is SymbolIcon starFive)
        {
            _symbolIconStarFive = starFive;
        }

        UpdateStarsFromValue();
    }

    /// <summary>Is called when <see cref="Value" /> changes.</summary>
    /// <param name="oldValue">The prior rating used to decide whether to raise the change event.</param>
    protected virtual void OnValueChanged(double oldValue)
    {
        if (Value > MaxValue)
        {
            Value = MaxValue;

            return;
        }

        if (Value < MinValue)
        {
            Value = MinValue;

            return;
        }

        if (!DoubleComparison.AreClose(Value, oldValue))
        {
            RaiseEvent(new(ValueChangedEvent));
        }

        UpdateStarsFromValue();
    }

    /// <summary>Is called when mouse is moved away from the control.</summary>
    /// <param name="e">The <see cref="T:System.Windows.Input.MouseEventArgs" /> that contains the event data.</param>
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);

        UpdateStarsFromValue();
    }

    /// <summary>Is called when mouse is moved around the control.</summary>
    /// <param name="e">The <see cref="T:System.Windows.Input.MouseEventArgs" /> that contains the event data.</param>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (e is null)
        {
            return;
        }

        var currentPossition = e.GetPosition(this);
        var mouseOffset = currentPossition.X * PercentageScale / ActualWidth;

        if (e.LeftButton == MouseButtonState.Pressed)
        {
            return;
        }

        UpdateStarsOnMousePreview(mouseOffset);
    }

    /// <summary>Is called when mouse is cliked down.</summary>
    /// <param name="e">The <see cref="T:System.Windows.Input.MouseButtonEventArgs" /> that contains the event data.
    /// This event data reports details about the mouse button that was pressed and the handled state.</param>
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        if (e is null)
        {
            return;
        }

        var currentPossition = e.GetPosition(this);
        var mouseOffset = currentPossition.X * PercentageScale / ActualWidth;

        if (e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        UpdateStarsOnMouseClick(mouseOffset);
    }

    /// <summary>Is called after lifting a keyboard key.</summary>
    /// <param name="e">The <see cref="T:System.Windows.Input.KeyEventArgs" /> that contains the event data.</param>
    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        if (e is null)
        {
            return;
        }

        if ((e.Key == Key.Right || e.Key == Key.Up) && Value < MaxValue)
        {
            Value += HalfStarEnabled ? HalfStarValue : 1;
        }

        if ((e.Key != Key.Left && e.Key != Key.Down) || Value <= MinValue)
        {
            return;
        }

        Value -= HalfStarEnabled ? HalfStarValue : 1;
    }

    /// <summary>Passes the prior rating to the control so it can validate the new one and refresh its stars.</summary>
    /// <param name="d">The rating control whose value changed.</param>
    /// <param name="e">The old and new property values.</param>
    private static void OnValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not RatingControl ratingControl)
        {
            return;
        }

        ratingControl.OnValueChanged((double)e.OldValue);
    }

    /// <summary>Previews the stars under the pointer without committing a rating.</summary>
    /// <param name="offsetPercentage">The pointer offset as a percentage of the control width.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateStarsOnMousePreview(double offsetPercentage) =>
        SetStarsPresence(ExtractValueFromOffset(offsetPercentage));

    /// <summary>Commits the rating represented by the clicked position.</summary>
    /// <param name="offsetPercentage">The click offset as a percentage of the control width.</param>
    private void UpdateStarsOnMouseClick(double offsetPercentage)
    {
        var currentValue = ExtractValueFromOffset(offsetPercentage);

        Value = currentValue / (double)RatingUnitsPerStar;
    }

    /// <summary>Shows the committed rating instead of the current pointer preview.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateStarsFromValue() => SetStarsPresence(ExtractValueFromOffset(Value * PercentageScale / MaxValue));

    /// <summary>Fills the stars up to the given count of half-star units.</summary>
    /// <param name="index">The number of half-star units to show.</param>
    private void SetStarsPresence(int index)
    {
        for (var starIndex = FirstStarIndex; starIndex < StarCount; starIndex++)
        {
            var filledThreshold = (starIndex + 1) * RatingUnitsPerStar;
            var starValue = StarValue.Empty;
            if (index >= filledThreshold)
            {
                starValue = StarValue.Filled;
            }
            else if (index == filledThreshold - 1)
            {
                starValue = StarValue.HalfFilled;
            }

            UpdateStar(starIndex, starValue);
        }
    }

    /// <summary>Updates the glyph and fill of one template star, if present.</summary>
    /// <param name="starIndex">The zero-based position of the star.</param>
    /// <param name="starValue">The requested empty, half-filled or filled state.</param>
    private void UpdateStar(int starIndex, StarValue starValue)
    {
        var selectedIcon = starIndex switch
        {
            SecondStarIndex => _symbolIconStarTwo,
            ThirdStarIndex => _symbolIconStarThree,
            FourthStarIndex => _symbolIconStarFour,
            FifthStarIndex => _symbolIconStarFive,
            _ => _symbolIconStarOne,
        };

        if (selectedIcon is null)
        {
            return;
        }

        selectedIcon.Filled = starValue == StarValue.Filled;
        selectedIcon.Symbol = starValue == StarValue.HalfFilled ? StarHalfSymbol : StarSymbol;
    }

    /// <summary>Converts a position across the control into selectable rating units.</summary>
    /// <param name="offset">The horizontal position as a percentage of the width.</param>
    /// <returns>The count in half-star units. With half stars disabled, the result represents whole stars only.</returns>
    private int ExtractValueFromOffset(double offset)
    {
        var starValue = (int)(offset + OffsetTolerance) / PercentagePerRatingUnit;

        if (!HalfStarEnabled)
        {
            if (starValue < RatingUnitsPerStar)
            {
                return 0;
            }

            if (starValue % RatingUnitsPerStar != 0)
            {
                starValue++;
            }
        }

        return starValue;
    }
}

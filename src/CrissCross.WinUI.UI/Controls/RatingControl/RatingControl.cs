// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a star rating and lets the user choose it with the pointer or arrow keys.</summary>
[TemplatePart(Name = StarsContainerPart, Type = typeof(Panel))]
[TemplatePart(Name = "PART_Star1", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star2", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star3", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star4", Type = typeof(SymbolIcon))]
[TemplatePart(Name = "PART_Star5", Type = typeof(SymbolIcon))]
[TemplateVisualState(Name = "HasContent", GroupName = "ContentStates")]
[TemplateVisualState(Name = "NoContent", GroupName = "ContentStates")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class RatingControl : ContentControl
{
    /// <summary>Property for <see cref="Value"/>.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(RatingControl),
        new(0D, static (d, e) => ((RatingControl)d).OnValueChanged((double)e.OldValue)));

    /// <summary>Property for <see cref="MaxRating"/>.</summary>
    public static readonly DependencyProperty MaxRatingProperty = DependencyProperty.Register(
        nameof(MaxRating),
        typeof(int),
        typeof(RatingControl),
        new(DefaultMaxRating, static (d, _) => ((RatingControl)d).OnMaxRatingChanged()));

    /// <summary>Property for <see cref="HalfStarEnabled"/>.</summary>
    public static readonly DependencyProperty HalfStarEnabledProperty = DependencyProperty.Register(
        nameof(HalfStarEnabled),
        typeof(bool),
        typeof(RatingControl),
        new(true, static (d, _) => ((RatingControl)d).UpdateStarsFromValue()));

    /// <summary>The name of the panel that holds the stars.</summary>
    private const string StarsContainerPart = "StarsContainer";

    /// <summary>The number of stars in the template.</summary>
    private const int DefaultMaxRating = 5;

    /// <summary>The number of selectable rating units per star.</summary>
    private const int UnitsPerStar = 2;

    /// <summary>The rating of half a star.</summary>
    private const double HalfStarValue = 0.5D;

    /// <summary>The percentage of the full width.</summary>
    private const double PercentageScale = 100D;

    /// <summary>The part of a rating unit that is added to the pointer offset before it is rounded down.</summary>
    private const double UnitTolerance = 0.8D;

    /// <summary>The stars of the current template.</summary>
    private readonly List<SymbolIcon> _stars = [];

    /// <summary>The panel that holds the stars.</summary>
    private Panel? _starsContainer;

    /// <summary>The rating of the last change event.</summary>
    private double _lastValue;

    /// <summary>Initializes a new instance of the <see cref="RatingControl"/> class.</summary>
    public RatingControl()
    {
        DefaultStyleKey = typeof(RatingControl);
        IsEnabledChanged += (_, _) => UpdateStates();
    }

    /// <summary>Occurs when the rating changes to a different value.</summary>
    public event EventHandler<RoutedEventArgs>? ValueChanged;

    /// <summary>Gets or sets the rating. The control clamps it to the range from zero to <see cref="MaxRating"/>.</summary>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the number of stars, which is also the highest rating.</summary>
    /// <value>The number of stars. The default is 5. The control shows at least one star.</value>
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

    /// <summary>Gets the number of stars to show.</summary>
    private int StarCount => Math.Max(1, MaxRating);

    /// <summary>Converts a position across the stars into rating units.</summary>
    /// <param name="percentage">The horizontal position as a percentage of the width.</param>
    /// <param name="starCount">The number of stars.</param>
    /// <param name="isHalfStarEnabled">Whether half stars can be selected.</param>
    /// <returns>The number of half stars. It is even when half stars are disabled.</returns>
    internal static int GetUnits(double percentage, int starCount, bool isHalfStarEnabled)
    {
        var maximum = starCount * UnitsPerStar;
        var units = (int)Math.Clamp(Math.Floor((percentage * maximum / PercentageScale) + UnitTolerance), 0D, maximum);
        if (isHalfStarEnabled)
        {
            return units;
        }

        return units < UnitsPerStar ? 0 : units + (units % UnitsPerStar);
    }

    /// <summary>Selects the symbol of a star.</summary>
    /// <param name="index">The zero-based position of the star.</param>
    /// <param name="units">The rating in half stars.</param>
    /// <returns>The symbol, and whether it is filled.</returns>
    internal static (SymbolRegular Symbol, bool IsFilled) GetStar(int index, int units)
    {
        var filledUnits = (index + 1) * UnitsPerStar;
        return units == filledUnits - 1
            ? (SymbolRegular.StarHalf28, false)
            : (SymbolRegular.Star28, units >= filledUnits);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _stars.Clear();
        _starsContainer = GetTemplateChild(StarsContainerPart) as Panel;
        for (var number = 1; number <= DefaultMaxRating; number++)
        {
            if (GetTemplateChild(string.Create(CultureInfo.InvariantCulture, $"PART_Star{number}")) is not SymbolIcon star)
            {
                continue;
            }

            _stars.Add(star);
        }

        UpdateStarCount();
        UpdateStates();
    }

    /// <summary>Limits a new rating, shows it and reports it.</summary>
    /// <param name="oldValue">The rating before the change.</param>
    protected virtual void OnValueChanged(double oldValue)
    {
        var limited = double.IsNaN(Value) ? _lastValue : Math.Clamp(Value, 0D, StarCount);
        if (!DoubleComparison.AreClose(Value, limited))
        {
            Value = limited;
            return;
        }

        UpdateStarsFromValue();
        if (DoubleComparison.AreClose(limited, _lastValue))
        {
            return;
        }

        _lastValue = limited;
        ValueChanged?.Invoke(this, new());
    }

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateStates();
    }

    /// <summary>Shows the committed rating when the pointer leaves the control.</summary>
    /// <param name="e">The pointer event data.</param>
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        UpdateStarsFromValue();
    }

    /// <summary>Previews the rating below the pointer.</summary>
    /// <param name="e">The pointer event data.</param>
    protected override void OnPointerMoved(PointerRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnPointerMoved(e);
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        ShowUnits(GetPointerUnits(e));
    }

    /// <summary>Commits the rating below the pointer when the primary button is pressed.</summary>
    /// <param name="e">The pointer event data.</param>
    protected override void OnPointerPressed(PointerRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnPointerPressed(e);
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _ = Focus(FocusState.Pointer);
        Value = GetPointerUnits(e) / (double)UnitsPerStar;
        e.Handled = true;
    }

    /// <summary>Changes the rating by one step when an arrow key is released.</summary>
    /// <param name="e">The key event data.</param>
    protected override void OnKeyUp(KeyRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnKeyUp(e);
        var direction = e.Key switch
        {
            VirtualKey.Right or VirtualKey.Up => 1D,
            VirtualKey.Left or VirtualKey.Down => -1D,
            _ => 0D,
        };
        if (direction == 0D)
        {
            return;
        }

        Value += direction * (HalfStarEnabled ? HalfStarValue : 1D);
        e.Handled = true;
    }

    /// <summary>Limits the rating to the new maximum and shows the new number of stars.</summary>
    private void OnMaxRatingChanged()
    {
        UpdateStarCount();
        Value = Math.Min(Value, StarCount);
    }

    /// <summary>Gets the rating below the pointer.</summary>
    /// <param name="e">The pointer event data.</param>
    /// <returns>The rating in half stars.</returns>
    private int GetPointerUnits(PointerRoutedEventArgs e)
    {
        FrameworkElement area = _starsContainer is null ? this : _starsContainer;
        var width = area.ActualWidth;
        return width <= 0D
            ? 0
            : GetUnits(e.GetCurrentPoint(area).Position.X * PercentageScale / width, StarCount, HalfStarEnabled);
    }

    /// <summary>Shows as many stars as the maximum rating.</summary>
    private void UpdateStarCount()
    {
        if (_starsContainer is not null)
        {
            while (_stars.Count < StarCount)
            {
                var star = new SymbolIcon(SymbolRegular.Star28);
                star.SetBinding(SymbolIcon.FontSizeProperty, new Binding { Source = this, Path = new(nameof(FontSize)) });
                star.SetBinding(ForegroundProperty, new Binding { Source = this, Path = new(nameof(Foreground)) });
                _stars.Add(star);
                _starsContainer.Children.Add(star);
            }
        }

        for (var index = 0; index < _stars.Count; index++)
        {
            _stars[index].Visibility = index < StarCount ? Visibility.Visible : Visibility.Collapsed;
        }

        UpdateStarsFromValue();
    }

    /// <summary>Shows the committed rating instead of the pointer preview.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateStarsFromValue() =>
        ShowUnits(GetUnits(Value * PercentageScale / StarCount, StarCount, HalfStarEnabled));

    /// <summary>Fills the stars.</summary>
    /// <param name="units">The rating in half stars.</param>
    private void ShowUnits(int units)
    {
        for (var index = 0; index < _stars.Count; index++)
        {
            (_stars[index].Symbol, _stars[index].Filled) = GetStar(index, units);
        }
    }

    /// <summary>Applies the visual states.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, IsEnabled ? "Normal" : "Disabled", false);
        _ = VisualStateManager.GoToState(this, Content is null ? "NoContent" : "HasContent", false);
    }
}

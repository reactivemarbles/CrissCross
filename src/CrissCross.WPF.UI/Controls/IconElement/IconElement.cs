// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Documents;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides shared layout and foreground handling for WPF icons.</summary>
[System.Diagnostics.DebuggerDisplay("IconElement: {Foreground}")]
[TypeConverter(typeof(IconElementConverter))]
public abstract class IconElement : FrameworkElement
{
    /// <summary>Identifies the <see cref="Foreground"/> dependency property.</summary>
    public static readonly DependencyProperty ForegroundProperty = TextElement.ForegroundProperty.AddOwner(
        typeof(IconElement),
        new FrameworkPropertyMetadata(
            SystemColors.ControlTextBrush,
            FrameworkPropertyMetadataOptions.Inherits,
            static (d, args) => ((IconElement)d).OnForegroundChanged(args)));

    /// <summary>The grid that contains the icon's visual, created when layout first needs it.</summary>
    private Grid? _layoutRoot;

    /// <summary>Initializes static members of the <see cref="IconElement"/> class.</summary>
    static IconElement()
    {
        FocusableProperty.OverrideMetadata(typeof(IconElement), new FrameworkPropertyMetadata(false));
        KeyboardNavigation.IsTabStopProperty.OverrideMetadata(
            typeof(IconElement),
            new FrameworkPropertyMetadata(false));
    }

    /// <summary>Gets or sets the foreground brush used to render the icon.</summary>
    /// <value>A brush that can inherit from the parent. The default is the system control text brush.</value>
    [Bindable(true)]
    [Category("Appearance")]
    public Brush Foreground
    {
        get => (Brush)GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>Gets the number of visual child elements within this element.</summary>
    protected override int VisualChildrenCount => 1;

    /// <summary>Turns an icon source into a visual when a dependency property needs an icon.</summary>
    /// <param name="o">The dependency object required by the WPF callback. The conversion does not use it.</param>
    /// <param name="baseValue">An icon source, an existing icon element, or null.</param>
    /// <returns>A new icon for a source. An existing icon or null passes through unchanged.</returns>
    /// <exception cref="ArgumentException">The supplied value is neither an icon source nor an icon element and is not null.</exception>
    public static object? Coerce(DependencyObject o, object? baseValue) =>
        baseValue switch
        {
            IconSourceElement iconSourceElement => iconSourceElement.CreateIconElement(),
            IconElement or null => baseValue,
            _ => throw new ArgumentException(
                message: $"Expected either '{typeof(IconSourceElement)}' or '{typeof(IconElement)}' "
                    + $"but got '{baseValue.GetType()}'.",
                paramName: nameof(baseValue)),
        };

    /// <summary>Creates the visual that draws the icon.</summary>
    /// <returns>The element to place in the shared layout grid.</returns>
    protected abstract UIElement InitializeChildren();

    /// <summary>Lets derived icons respond to a change in the foreground brush.</summary>
    /// <param name="args">The property change data with the old and new brushes.</param>
    protected virtual void OnForegroundChanged(DependencyPropertyChangedEventArgs args) { }

    /// <summary>Returns the icon's only visual child, creating it if needed.</summary>
    /// <param name="index">The child index. Only zero is valid.</param>
    /// <returns>The layout grid that contains the icon's visual.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The requested index is not zero.</exception>
    protected override Visual GetVisualChild(int index)
    {
        if (index != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "IconElement should have only 1 child");
        }

        EnsureLayoutRoot();
        return _layoutRoot!;
    }

    /// <summary>Measures the shared grid that holds the icon visual.</summary>
    /// <param name="availableSize">The available size. Use positive infinity for a dimension with no limit.</param>
    /// <returns>The size requested by the grid after measuring its icon visual.</returns>
    protected override Size MeasureOverride(Size availableSize)
    {
        EnsureLayoutRoot();

        _layoutRoot!.Measure(availableSize);
        return _layoutRoot.DesiredSize;
    }

    /// <summary>Arranges the grid at the origin of the allocated area.</summary>
    /// <param name="finalSize">The size that the parent assigned to the icon.</param>
    /// <returns>The allocated size, unchanged.</returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        EnsureLayoutRoot();

        _layoutRoot!.Arrange(new(default, finalSize));
        return finalSize;
    }

    /// <summary>Creates the layout grid and attaches the icon visual once.</summary>
    private void EnsureLayoutRoot()
    {
        if (_layoutRoot is not null)
        {
            return;
        }

        _layoutRoot = new Grid { Background = Brushes.Transparent, SnapsToDevicePixels = true };

        _ = _layoutRoot.Children.Add(InitializeChildren());

        AddVisualChild(_layoutRoot);
    }
}

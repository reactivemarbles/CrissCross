// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Represents PickerControlBase.</summary>
/// <seealso cref="UserControl" />
/// <seealso cref="IColorStateStorage" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class PickerControlBase : UserControl, IColorStateStorage
{
    /// <summary>The color state property.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(PickerControlBase),
        new(new ColorState(new(0, 0, 0), 1, new(0, 0, 0), new(0, 0, 0)), OnColorStatePropertyChange));

    /// <summary>The selected color property.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(PickerControlBase),
        new(Colors.Black, OnSelectedColorPropertyChange));

    /// <summary>The bindable color model property.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(PickerControlBase),
        new((object?)null));

    /// <summary>The color changed event.</summary>
    public static readonly RoutedEvent ColorChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(ColorChanged),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(PickerControlBase));

    /// <summary>The impossible alpha channel used to seed the previous color sentinel.</summary>
    private const byte PreviousColorSentinelChannel = 5;

    /// <summary>Stores the _ignoreColorPropertyChange value.</summary>
    private bool _ignoreColorPropertyChange;

    /// <summary>Stores the _ignoreColorChange value.</summary>
    private bool _ignoreColorChange;

    /// <summary>Stores the _previousColor value.</summary>
    private Color _previousColor = System.Windows.Media.Color.FromArgb(
        PreviousColorSentinelChannel,
        PreviousColorSentinelChannel,
        PreviousColorSentinelChannel,
        PreviousColorSentinelChannel);

    /// <summary>Occurs when [color changed].</summary>
    public event EventHandler<RoutedEventArgs> ColorChanged
    {
        add => AddHandler(ColorChangedEvent, value);
        remove => RemoveHandler(ColorChangedEvent, value);
    }

    /// <summary>Gets or sets the state of the color.</summary>
    /// <value>
    /// The state of the color.
    /// </value>
    public ColorState ColorState
    {
        get => (ColorState)GetValue(ColorStateProperty);
        set => SetCurrentValue(ColorStateProperty, value);
    }

    /// <summary>Gets or sets the color of the selected.</summary>
    /// <value>
    /// The color of the selected.
    /// </value>
    public Color SelectedColor
    {
        get => (Color)GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Gets or sets the color.</summary>
    /// <value>
    /// The color.
    /// </value>
    public NotifyableColor Color
    {
        get => (NotifyableColor)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Provides the OnColorStatePropertyChange member.</summary>
    /// <param name="d">The d value.</param>
    /// <param name="args">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnColorStatePropertyChange(DependencyObject d, DependencyPropertyChangedEventArgs args) =>
        ((PickerControlBase)d).Color.UpdateEverything((ColorState)args.OldValue);

    /// <summary>Provides the OnSelectedColorPropertyChange member.</summary>
    /// <param name="d">The d value.</param>
    /// <param name="args">The event arguments.</param>
    private static void OnSelectedColorPropertyChange(DependencyObject d, DependencyPropertyChangedEventArgs args)
    {
        var sender = (PickerControlBase)d;
        if (sender._ignoreColorPropertyChange)
        {
            return;
        }

        var newValue = (Color)args.NewValue;
        sender._ignoreColorChange = true;
        sender.Color.A = newValue.A;
        sender.Color.RGB_R = newValue.R;
        sender.Color.RGB_G = newValue.G;
        sender.Color.RGB_B = newValue.B;
        sender._ignoreColorChange = false;
    }
}

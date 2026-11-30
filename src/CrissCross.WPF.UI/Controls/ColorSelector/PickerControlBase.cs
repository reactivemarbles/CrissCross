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

/// <summary>Keeps a WPF color picker's selected color and editable components in sync.</summary>
/// <seealso cref="UserControl" />
/// <seealso cref="IColorStateStorage" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class PickerControlBase : UserControl, IColorStateStorage
{
    /// <summary>Identifies the dependency property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(PickerControlBase),
        new(new ColorState(new(0, 0, 0), 1, new(0, 0, 0), new(0, 0, 0)), OnColorStatePropertyChange));

    /// <summary>Identifies the dependency property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(PickerControlBase),
        new(Colors.Black, OnSelectedColorPropertyChange));

    /// <summary>Identifies the dependency property for the editable <see cref="Color"/> model.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(PickerControlBase),
        new((object?)null));

    /// <summary>Identifies the <see cref="ColorChanged"/> event that bubbles up the control tree.</summary>
    public static readonly RoutedEvent ColorChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(ColorChanged),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(PickerControlBase));

    /// <summary>The byte used for all four components before the picker reports a color.</summary>
    private const byte PreviousColorSentinelChannel = 5;

    /// <summary>Prevents a selection written by the picker from updating the model again.</summary>
    private bool _ignoreColorPropertyChange;

    /// <summary>Prevents intermediate component changes from replacing the incoming selection.</summary>
    private bool _ignoreColorChange;

    /// <summary>The last reported color, used to avoid raising the same change twice in a row.</summary>
    private Color _previousColor = System.Windows.Media.Color.FromArgb(
        PreviousColorSentinelChannel,
        PreviousColorSentinelChannel,
        PreviousColorSentinelChannel,
        PreviousColorSentinelChannel);

    /// <summary>Occurs when the picker reports a different color in <see cref="ColorRoutedEventArgs"/>.</summary>
    public event EventHandler<RoutedEventArgs> ColorChanged
    {
        add => AddHandler(ColorChangedEvent, value);
        remove => RemoveHandler(ColorChangedEvent, value);
    }

    /// <summary>Gets or sets the component values for the picker's color models.</summary>
    /// <value>The stored color components. The default represents opaque black.</value>
    public ColorState ColorState
    {
        get => (ColorState)GetValue(ColorStateProperty);
        set => SetCurrentValue(ColorStateProperty, value);
    }

    /// <summary>Gets or sets the selected color. Changing it updates the opacity and RGB components.</summary>
    /// <value>The selection as a WPF color. The default is black.</value>
    public Color SelectedColor
    {
        get => (Color)GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Gets or sets the color model that supplies editable components to WPF bindings.</summary>
    /// <value>The model that reads and writes the picker's stored color state.</value>
    public NotifyableColor Color
    {
        get => (NotifyableColor)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Reports component changes when the picker receives a new color state.</summary>
    /// <param name="d">The picker whose stored state changed.</param>
    /// <param name="args">The property change data that includes the prior color state.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnColorStatePropertyChange(DependencyObject d, DependencyPropertyChangedEventArgs args) =>
        ((PickerControlBase)d).Color.UpdateEverything((ColorState)args.OldValue);

    /// <summary>Copies an incoming selection into the editable color model without feeding changes back into the selection.</summary>
    /// <param name="d">The picker whose selection changed.</param>
    /// <param name="args">The property change data that includes the incoming WPF color.</param>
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

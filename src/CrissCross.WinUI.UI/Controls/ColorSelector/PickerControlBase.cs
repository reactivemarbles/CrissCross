// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Keeps a color picker's selected color and editable components in sync.</summary>
/// <seealso cref="IColorStateStorage" />
[DebuggerDisplay("PickerControlBase: {SelectedColor}")]
public partial class PickerControlBase : Microsoft.UI.Xaml.Controls.Control, IColorStateStorage
{
    /// <summary>Identifies the dependency property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(PickerControlBase),
        new(
            new ColorState(new(0, 0, 0), 1, new(0, 0, 0), new(0, 0, 0)),
            static (d, e) => ((PickerControlBase)d).OnColorStateChanged((ColorState)e.OldValue)));

    /// <summary>Identifies the dependency property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(PickerControlBase),
        new(Colors.Black, static (d, e) => ((PickerControlBase)d).OnSelectedColorChanged((Windows.UI.Color)e.NewValue)));

    /// <summary>Identifies the dependency property for the editable <see cref="Color"/> model.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(PickerControlBase),
        new(null));

    /// <summary>The last reported color, used to report each color once.</summary>
    private Windows.UI.Color _reportedColor = Colors.Black;

    /// <summary>Occurs when the picker has a different color. The selected color is already up to date.</summary>
    public event EventHandler<ColorRoutedEventArgs>? ColorChanged;

    /// <summary>Gets or sets the component values for the picker's color models.</summary>
    /// <value>The stored color components. The default represents opaque black.</value>
    public ColorState ColorState
    {
        get => (ColorState)GetValue(ColorStateProperty);
        set => SetValue(ColorStateProperty, value);
    }

    /// <summary>Gets or sets the selected color. Changing it updates the opacity and RGB components.</summary>
    /// <value>The selection. The default is black.</value>
    public Windows.UI.Color SelectedColor
    {
        get => (Windows.UI.Color)GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Gets or sets the color model that supplies editable components to bindings.</summary>
    /// <value>The model that reads and writes the picker's stored color state.</value>
    public NotifyableColor Color
    {
        get
        {
            if (GetValue(ColorProperty) is NotifyableColor color)
            {
                return color;
            }

            color = new(this);
            SetValue(ColorProperty, color);
            return color;
        }

        set => SetValue(ColorProperty, value);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // Reading the model creates it, which connects the bindings of the template.
        _ = Color;
    }

    /// <summary>Runs after any component of the color changes, and before the picker reports the color.</summary>
    private protected virtual void OnComponentsChanged()
    {
    }

    /// <summary>Reports component changes, and then the new color.</summary>
    /// <param name="oldState">The state before the change.</param>
    private void OnColorStateChanged(ColorState oldState)
    {
        (GetValue(ColorProperty) as NotifyableColor)?.UpdateEverything(oldState);
        OnComponentsChanged();
        var color = PickerColors.ToColor(ColorState);
        if (color == _reportedColor)
        {
            return;
        }

        _reportedColor = color;
        SelectedColor = color;
        ColorChanged?.Invoke(this, new(color));
    }

    /// <summary>Copies a color that the application selects to the stored state in one step.</summary>
    /// <param name="color">The new color.</param>
    private void OnSelectedColorChanged(Windows.UI.Color color)
    {
        // The state is more exact than the color, so a color that it already describes must not replace it.
        if (color == PickerColors.ToColor(ColorState))
        {
            return;
        }

        ColorState = PickerColors.WithColor(ColorState, color);
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Windows.Input;

#if !CRISSCROSS_WINUI
using Dock = System.Windows.Controls.Dock;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shared properties and behavior of the CheckBoxModern control.</summary>
public partial class CheckBoxModern
{
    /// <summary>Property for <see cref="WarningVisible"/>.</summary>
    public static readonly DependencyProperty WarningVisibleProperty = DependencyProperty.Register(
        nameof(WarningVisible),
        typeof(Visibility),
        typeof(CheckBoxModern),
        new(Visibility.Collapsed));

    /// <summary>Property for <see cref="UncheckedSymbol"/>.</summary>
    public static readonly DependencyProperty UncheckedSymbolProperty = DependencyProperty.Register(
        nameof(UncheckedSymbol),
        typeof(Icons),
        typeof(CheckBoxModern),
        new(Icons.None, UpdateTickSymbol));

    /// <summary>Property for <see cref="TickText"/>.</summary>
    public static readonly DependencyProperty TickTextProperty = DependencyProperty.Register(
        nameof(TickText),
        typeof(string),
        typeof(CheckBoxModern),
        new(string.Empty));

    /// <summary>Property for <see cref="Text"/>.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(CheckBoxModern),
        new(string.Empty));

    /// <summary>Property for <see cref="DisabledState"/>.</summary>
    public static readonly DependencyProperty DisabledStateProperty = DependencyProperty.Register(
        nameof(DisabledState),
        typeof(DisabledState),
        typeof(CheckBoxModern),
        new(DisabledState.Ignore));

    /// <summary>Property for <see cref="CheckedSymbol"/>.</summary>
    public static readonly DependencyProperty CheckedSymbolProperty = DependencyProperty.Register(
        nameof(CheckedSymbol),
        typeof(Icons),
        typeof(CheckBoxModern),
        new(Icons.Tick, UpdateTickSymbol));

    /// <summary>Property for <see cref="BoxSize"/>.</summary>
    public static readonly DependencyProperty BoxSizeProperty = DependencyProperty.Register(
        nameof(BoxSize),
        typeof(double),
        typeof(CheckBoxModern),
        new(40D, UpdateBoxSize));

    /// <summary>Property for <see cref="AutoTextFontSize"/>.</summary>
    public static readonly DependencyProperty AutoTextFontSizeProperty = DependencyProperty.Register(
        nameof(AutoTextFontSize),
        typeof(bool),
        typeof(CheckBoxModern),
        new(false, UpdateFontSize));

    /// <summary>Gets or sets a value indicating whether the label font size follows the box size.</summary>
    /// <value>True to size the label to 60% of the box size; otherwise, false. The default is false.</value>
    /// <remarks>Turning automatic sizing off restores the label size saved when it was turned on.</remarks>
    [Description("Gets or sets a value indicating whether [automatic text font size].")]
    [Category("Common")]
    public bool AutoTextFontSize
    {
        get => (bool)GetValue(AutoTextFontSizeProperty);
        set => SetValue(AutoTextFontSizeProperty, value);
    }

    /// <summary>Gets or sets the width and height of the check indicator.</summary>
    /// <value>The size in device-independent pixels. The default is 40.</value>
    /// <remarks>Changing the box size resets the symbol font size to match it.</remarks>
    [Description("Gets or sets the size of the box.")]
    [Category("Common")]
    public double BoxSize
    {
        get => (double)GetValue(BoxSizeProperty);
        set => SetValue(BoxSizeProperty, value);
    }

    /// <summary>Gets or sets the fill of the check indicator when unchecked.</summary>
    /// <value>The brush. Input and enabled-state changes can replace it.</value>
    public Brush CheckBackground
    {
        get => (Brush)GetValue(CheckBackgroundProperty);
        set => SetValue(CheckBackgroundProperty, value);
    }

    /// <summary>Gets or sets the fill of the check indicator when checked.</summary>
    public Brush IsCheckedBackground
    {
        get => (Brush)GetValue(IsCheckedBackgroundProperty);
        set => SetValue(IsCheckedBackgroundProperty, value);
    }

    /// <summary>Gets or sets the font size of the check symbol.</summary>
    /// <value>The font size in device-independent pixels. The default is 40.</value>
    /// <remarks>Set this after setting <see cref="BoxSize"/> if the symbol needs a different size from the box.</remarks>
    [Description(
        "Gets the size of the CheckBox tick font. Reset this when changing the box size "
            + "to update the font size automatically.")]
    [Category("Common")]
    public double CheckBoxTickFontSize
    {
        get => (double)GetValue(CheckBoxTickFontSizeProperty);
        set => SetValue(CheckBoxTickFontSizeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the box is checked. The default is false.</summary>
    /// <remarks>Assignments update the displayed symbol. Bindings to this property are two-way by default.</remarks>
    [Description("Gets or sets a value indicating whether the value of the box is checked")]
    [Category("Common")]
    public bool Checked
    {
        get => (bool)GetValue(CheckedProperty);
        set => SetValue(CheckedProperty, value);
    }

    /// <summary>Gets or sets the symbol displayed when the box is checked. The default is a tick.</summary>
    [Description(" Gets or sets the checked symbol.")]
    [Category("Common")]
    public Icons CheckedSymbol
    {
        get => (Icons)GetValue(CheckedSymbolProperty);
        set => SetValue(CheckedSymbolProperty, value);
    }

    /// <summary>Gets or sets the command that runs when the control accepts a check request.</summary>
    /// <remarks>The control checks whether the command can run using null. It runs the command with the parameter or the check result.</remarks>
#if CRISSCROSS_WINUI
    public ICommand? Command
#else
    public ICommand Command
#endif
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the value passed to the command. If null, the control passes the check result.</summary>
#if CRISSCROSS_WINUI
    public object? CommandParameter
#else
    public object CommandParameter
#endif
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Gets or sets the checked state the control requests after it becomes disabled.</summary>
    /// <value><c>Ignore</c> to keep the state, <c>Checked</c> to request a check, or <c>UnChecked</c> to request a clear. The default is <c>Ignore</c>.</value>
    /// <remarks>The control waits 100 milliseconds. It skips the request if it has become enabled and remains enabled.</remarks>
    [Description("Gets or sets a value used when the box disabled of Ignored, Checked or UnChecked")]
    [Category("Common")]
    public DisabledState DisabledState
    {
        get => (DisabledState)GetValue(DisabledStateProperty);
        set => SetValue(DisabledStateProperty, value);
    }

    /// <summary>Gets or sets where the check indicator sits relative to the label. The default is left.</summary>
    [Description("Gets or sets the dock side.")]
    [Category("Common")]
    public Dock DockSide
    {
        get => (Dock)GetValue(DockSideProperty);
        set => SetValue(DockSideProperty, value);
    }

    /// <summary>Gets the stream of check results. Subscribers present at load also receive the initial checked state.</summary>
    /// <remarks>The stream reports accepted requests. Assigning <see cref="Checked"/> directly does not publish a result.</remarks>
    [Description("Gets or sets the is checked.")]
    [Category("Common")]
    public IObservable<CheckBoxResultEventArgs> IsChecked => _isChecked;

    /// <summary>Gets or sets a value indicating whether the check indicator is round rather than square.</summary>
    /// <value>True for a round, radio-button appearance; otherwise, false. The default is false.</value>
    /// <remarks>This setting changes the appearance only. It does not group this control with other controls.</remarks>
    [Description("Gets or sets the is checked.")]
    [Category("Common")]
    public bool RadioButtonStyle
    {
        get => (bool)GetValue(RadioButtonStyleProperty);
        set => SetValue(RadioButtonStyleProperty, value);
    }

    /// <summary>Gets or sets the outline brush for the round check indicator. The default is black.</summary>
    [Description("Gets or sets the stroke of the border.")]
    public Brush Stroke
    {
        get => (Brush)GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    /// <summary>Gets or sets the outline thickness for the square check indicator.</summary>
    /// <value>The thickness in device-independent pixels. The default is 1.</value>
    [Description("Gets or sets the stroke thickness of the border. Reset this when using a radio button")]
    [Category("Common")]
    public double StrokeThickness
    {
        get => (double)GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    /// <summary>Gets or sets the label shown beside the check indicator. The default is an empty string.</summary>
    [Description("Gets or sets the Text of the Check box")]
    [Category("Common")]
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Gets the font character for the symbol that matches the current checked state.</summary>
    [Description("Gets or sets the tick text.")]
    [Category("Common")]
    public string TickText
    {
        get => (string)GetValue(TickTextProperty);
        private set => SetValue(TickTextProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether accepted check requests leave the box unchecked.</summary>
    /// <value>True to keep the box unchecked without suppressing the command or check result; otherwise, false.</value>
    [Description("Gets or sets a value indicating whether [trigger disabled].")]
    [Category("Common")]
    public bool TriggerDisabled { get; set; }

    /// <summary>Gets or sets the symbol shown when the box is unchecked. The default is no symbol.</summary>
    [Description(" Gets or sets the unchecked symbol.")]
    [Category("Common")]
    public Icons UncheckedSymbol
    {
        get => (Icons)GetValue(UncheckedSymbolProperty);
        set => SetValue(UncheckedSymbolProperty, value);
    }

    /// <summary>Gets the visibility of the action-disallowed warning shown over the control.</summary>
    [Description("Gets the warning visible.")]
    [Category("Common")]
    public Visibility WarningVisible
    {
        get => (Visibility)GetValue(WarningVisibleProperty);
        private set => SetValue(WarningVisibleProperty, value);
    }

    /// <summary>Maps an icon to the Wingdings 2 character that draws it.</summary>
    /// <param name="icon">The icon to display.</param>
    /// <returns>The font character, or an empty string if the icon has no mapping.</returns>
    public static string GetIcon(Icons icon) =>
        icon switch
        {
            Icons.Tick => "P",
            Icons.Cross => "O",
            Icons.StopSign => "X",
            Icons.Bin => "3",
            Icons.Hand => "N",
            Icons.ThumbsDown => "=",
            Icons.ZeroCircle => "i",
            Icons.OneCircle => "j",
            Icons.TwoCircle => "k",
            Icons.ThreeCircle => "l",
            Icons.FourCircle => "m",
            Icons.FiveCircle => "n",
            Icons.SixCircle => "o",
            Icons.SevenCircle => "p",
            Icons.EightCircle => "q",
            Icons.NineCircle => "r",
            Icons.TenCircle => "s",
            Icons.ZeroSolid => "t",
            Icons.OneSolid => "u",
            Icons.TwoSolid => "v",
            Icons.ThreeSolid => "w",
            Icons.FourSolid => "x",
            Icons.FiveSolid => "y",
            Icons.SixSolid => "z",
            Icons.SevenSolid => "{",
            Icons.EightSolid => "|",
            Icons.NineSolid => "}",
            Icons.TenSolid => "~",
            _ => string.Empty,
        };

    /// <summary>Resizes the check symbol and, if automatic sizing is on, the label.</summary>
    /// <param name="d">The check box whose size changed.</param>
    /// <param name="e">The property change containing the new box size.</param>
    private static void UpdateBoxSize(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not CheckBoxModern cb)
        {
            return;
        }

        cb.CheckBoxTickFontSize = (double)e.NewValue;
        if (!cb.AutoTextFontSize)
        {
            return;
        }

        cb.FontSize = cb.BoxSize * AutomaticFontSizeScale;
    }

    /// <summary>Scales the label when automatic sizing is enabled, or restores the saved font size when it is disabled.</summary>
    /// <param name="d">The check box whose automatic sizing setting changed.</param>
    /// <param name="e">The property change containing the new sizing setting.</param>
    private static void UpdateFontSize(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not CheckBoxModern cb)
        {
            return;
        }

        if ((bool)e.NewValue)
        {
            cb._lastFontSize = cb.FontSize;
            cb.FontSize = cb.BoxSize * AutomaticFontSizeScale;
        }
        else
        {
            cb.FontSize = cb._lastFontSize;
        }
    }

    /// <summary>Refreshes the glyph for the current checked state when either configured symbol changes.</summary>
    /// <param name="d">The check box whose symbol changed.</param>
    /// <param name="eventArgs">The property change. The callback reads both symbols from the check box.</param>
    private static void UpdateTickSymbol(DependencyObject d, DependencyPropertyChangedEventArgs eventArgs)
    {
        _ = eventArgs;

        if (d is not CheckBoxModern cb)
        {
            return;
        }

        cb.TickText = cb.Checked ? GetIcon(cb.CheckedSymbol) : GetIcon(cb.UncheckedSymbol);
    }

    /// <summary>Runs the command if allowed, updates the check state and publishes the accepted request.</summary>
    /// <param name="userClicked">True for a request from a user click; otherwise, false.</param>
    /// <param name="result">The requested checked state.</param>
    private void UpdateValue(bool userClicked, bool result)
    {
        var userStatus = new CheckBoxResultEventArgs(userClicked, result);

        if (Command is not null)
        {
            if (Command.CanExecute(null))
            {
                Command.Execute(CommandParameter ?? userStatus);
            }
            else if (DisabledState == DisabledState.Ignore)
            {
                return;
            }
        }

        Checked = !TriggerDisabled && result;
        if (_isChecked?.HasObservers == true)
        {
            _isChecked.OnNext(userStatus);
        }

        ValueChanged?.Invoke(this, userStatus);
    }
}

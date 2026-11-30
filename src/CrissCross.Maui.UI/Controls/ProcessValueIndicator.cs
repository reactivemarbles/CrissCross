// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Shows a reading from an industrial process, with its range bar, signal quality and alarm state.</summary>
[System.Diagnostics.DebuggerDisplay("ProcessValueIndicator: {State}")]
public class ProcessValueIndicator : ContentView
{
    /// <summary>Bindable property for <see cref="State"/>.</summary>
    public static readonly BindableProperty StateProperty;

    /// <summary>Bindable property for <see cref="Label"/>.</summary>
    public static readonly BindableProperty LabelProperty;

    /// <summary>Bindable property for <see cref="DisplayText"/>.</summary>
    public static readonly BindableProperty DisplayTextProperty;

    /// <summary>Bindable property for <see cref="StatusText"/>.</summary>
    public static readonly BindableProperty StatusTextProperty;

    /// <summary>Bindable property for <see cref="Percentage"/>.</summary>
    public static readonly BindableProperty PercentageProperty;

    /// <summary>Bindable property for <see cref="NormalizedValue"/>.</summary>
    public static readonly BindableProperty NormalizedValueProperty;

    /// <summary>Bindable property for <see cref="HasValidValue"/>.</summary>
    public static readonly BindableProperty HasValidValueProperty;

    /// <summary>Bindable property for <see cref="IsAlarm"/>.</summary>
    public static readonly BindableProperty IsAlarmProperty;

    /// <summary>Bindable property for <see cref="Status"/>.</summary>
    public static readonly BindableProperty StatusProperty;

    /// <summary>Bindable property for <see cref="NormalStatusColor"/>.</summary>
    public static readonly BindableProperty NormalStatusColorProperty;

    /// <summary>Bindable property for <see cref="AlarmStatusColor"/>.</summary>
    public static readonly BindableProperty AlarmStatusColorProperty;

    /// <summary>Bindable property for <see cref="BadQualityStatusColor"/>.</summary>
    public static readonly BindableProperty BadQualityStatusColorProperty;

    /// <summary>Bindable property for <see cref="InvalidConfigurationStatusColor"/>.</summary>
    public static readonly BindableProperty InvalidConfigurationStatusColorProperty;

    /// <summary>Bindable property for <see cref="RangeTrackColor"/>.</summary>
    public static readonly BindableProperty RangeTrackColorProperty;

    /// <summary>The smallest width of the filled part of the bar when the reading is above zero percent.</summary>
    private const double MinimumFilledBarWidth = 2;

    /// <summary>The largest percentage that the range bar shows.</summary>
    private const double MaximumPercentage = 100;

    /// <summary>The space between rows.</summary>
    private const double LayoutSpacing = 6;

    /// <summary>The height of the range bar.</summary>
    private const double RangeBarHeight = 8;

    /// <summary>The font size of the reading.</summary>
    private const double ValueFontSize = 22;

    /// <summary>The font size of the name and status text.</summary>
    private const double MetadataFontSize = 14;

    /// <summary>The state shown when <see cref="State"/> is not set. It has no value and marks the quality as bad.</summary>
    private static readonly ProcessValueState EmptyState = new(
        "Process value",
        null,
        string.Empty,
        0D,
        MaximumPercentage,
        new ProcessValueOptions { IsGoodQuality = false });

    /// <summary>Bindable property key for <see cref="Label"/>.</summary>
    private static readonly BindablePropertyKey LabelPropertyKey;

    /// <summary>Bindable property key for <see cref="DisplayText"/>.</summary>
    private static readonly BindablePropertyKey DisplayTextPropertyKey;

    /// <summary>Bindable property key for <see cref="StatusText"/>.</summary>
    private static readonly BindablePropertyKey StatusTextPropertyKey;

    /// <summary>Bindable property key for <see cref="Percentage"/>.</summary>
    private static readonly BindablePropertyKey PercentagePropertyKey;

    /// <summary>Bindable property key for <see cref="NormalizedValue"/>.</summary>
    private static readonly BindablePropertyKey NormalizedValuePropertyKey;

    /// <summary>Bindable property key for <see cref="HasValidValue"/>.</summary>
    private static readonly BindablePropertyKey HasValidValuePropertyKey;

    /// <summary>Bindable property key for <see cref="IsAlarm"/>.</summary>
    private static readonly BindablePropertyKey IsAlarmPropertyKey;

    /// <summary>Bindable property key for <see cref="Status"/>.</summary>
    private static readonly BindablePropertyKey StatusPropertyKey;

    /// <summary>The label that shows the name of the reading.</summary>
    private readonly Label _label = new() { FontAttributes = FontAttributes.Bold, FontSize = MetadataFontSize };

    /// <summary>The label that shows the value and unit.</summary>
    private readonly Label _value = new() { FontAttributes = FontAttributes.Bold, FontSize = ValueFontSize };

    /// <summary>The label that shows the condition text.</summary>
    private readonly Label _status = new() { FontSize = MetadataFontSize };

    /// <summary>The track of the range bar.</summary>
    private readonly Grid _bar = new() { HeightRequest = RangeBarHeight };

    /// <summary>The filled part of the range bar.</summary>
    private readonly BoxView _barFill = new() { HorizontalOptions = LayoutOptions.Start };

    /// <summary>Initializes static members of the <see cref="ProcessValueIndicator"/> class.</summary>
    static ProcessValueIndicator()
    {
        StateProperty = BindableProperty.Create(
            nameof(State),
            typeof(ProcessValueState),
            typeof(ProcessValueIndicator),
            propertyChanged: static (view, _, _) => ((ProcessValueIndicator)view).Refresh());
        LabelPropertyKey = CreateReadOnlyProperty(nameof(Label), EmptyState.Label);
        DisplayTextPropertyKey = CreateReadOnlyProperty(nameof(DisplayText), EmptyState.DisplayText);
        StatusTextPropertyKey = CreateReadOnlyProperty(nameof(StatusText), EmptyState.StatusText);
        PercentagePropertyKey = CreateReadOnlyProperty(nameof(Percentage), EmptyState.Percentage);
        NormalizedValuePropertyKey = CreateReadOnlyProperty(nameof(NormalizedValue), EmptyState.NormalizedValue);
        HasValidValuePropertyKey = CreateReadOnlyProperty(nameof(HasValidValue), EmptyState.HasValidValue);
        IsAlarmPropertyKey = CreateReadOnlyProperty(nameof(IsAlarm), EmptyState.IsAlarm);
        StatusPropertyKey = CreateReadOnlyProperty(nameof(Status), EmptyState.Status);
        LabelProperty = LabelPropertyKey.BindableProperty;
        DisplayTextProperty = DisplayTextPropertyKey.BindableProperty;
        StatusTextProperty = StatusTextPropertyKey.BindableProperty;
        PercentageProperty = PercentagePropertyKey.BindableProperty;
        NormalizedValueProperty = NormalizedValuePropertyKey.BindableProperty;
        HasValidValueProperty = HasValidValuePropertyKey.BindableProperty;
        IsAlarmProperty = IsAlarmPropertyKey.BindableProperty;
        StatusProperty = StatusPropertyKey.BindableProperty;
        NormalStatusColorProperty = CreateThemeColorProperty(nameof(NormalStatusColor));
        AlarmStatusColorProperty = CreateThemeColorProperty(nameof(AlarmStatusColor));
        BadQualityStatusColorProperty = CreateThemeColorProperty(nameof(BadQualityStatusColor));
        InvalidConfigurationStatusColorProperty = CreateThemeColorProperty(nameof(InvalidConfigurationStatusColor));
        RangeTrackColorProperty = CreateThemeColorProperty(nameof(RangeTrackColor));
    }

    /// <summary>Initializes a new instance of the <see cref="ProcessValueIndicator"/> class.</summary>
    public ProcessValueIndicator()
    {
        var layout = new VerticalStackLayout { Spacing = LayoutSpacing, Children = { _label, _value, _bar, _status } };
        _bar.Children.Add(_barFill);
        _bar.SizeChanged += (_, _) => RefreshBarWidth();
        Content = layout;
        Refresh();
    }

    /// <summary>Gets or sets the process reading to show. When <see langword="null"/>, the control shows an empty reading with bad quality.</summary>
    public ProcessValueState? State
    {
        get => (ProcessValueState?)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets the name of the measurement from <see cref="State"/>.</summary>
    public string Label
    {
        get => (string)GetValue(LabelProperty);
        private set => SetValue(LabelPropertyKey, value);
    }

    /// <summary>Gets the formatted measurement text from <see cref="State"/>.</summary>
    public string DisplayText
    {
        get => (string)GetValue(DisplayTextProperty);
        private set => SetValue(DisplayTextPropertyKey, value);
    }

    /// <summary>Gets the text that describes the condition of the reading from <see cref="State"/>.</summary>
    public string StatusText
    {
        get => (string)GetValue(StatusTextProperty);
        private set => SetValue(StatusTextPropertyKey, value);
    }

    /// <summary>Gets the position of the reading within its range as a percentage. The range bar limits it to 0 to 100.</summary>
    public double Percentage
    {
        get => (double)GetValue(PercentageProperty);
        private set => SetValue(PercentagePropertyKey, value);
    }

    /// <summary>Gets the position of the reading within its range as a fraction from <see cref="State"/>.</summary>
    public double NormalizedValue
    {
        get => (double)GetValue(NormalizedValueProperty);
        private set => SetValue(NormalizedValuePropertyKey, value);
    }

    /// <summary>Gets a value indicating whether the reading has a value that can be shown.</summary>
    public bool HasValidValue
    {
        get => (bool)GetValue(HasValidValueProperty);
        private set => SetValue(HasValidValuePropertyKey, value);
    }

    /// <summary>Gets a value indicating whether the reading is in alarm.</summary>
    public bool IsAlarm
    {
        get => (bool)GetValue(IsAlarmProperty);
        private set => SetValue(IsAlarmPropertyKey, value);
    }

    /// <summary>Gets the condition of the reading, such as an alarm or bad quality. It selects the status color.</summary>
    public ProcessValueStatus Status
    {
        get => (ProcessValueStatus)GetValue(StatusProperty);
        private set => SetValue(StatusPropertyKey, value);
    }

    /// <summary>Gets or sets the color of the status text and bar fill for readings without an alarm or fault. The default is <see langword="null"/>.</summary>
    public Color? NormalStatusColor
    {
        get => (Color?)GetValue(NormalStatusColorProperty);
        set => SetValue(NormalStatusColorProperty, value);
    }

    /// <summary>Gets or sets the color of the status text and bar fill for low and high alarms. The default is <see langword="null"/>.</summary>
    public Color? AlarmStatusColor
    {
        get => (Color?)GetValue(AlarmStatusColorProperty);
        set => SetValue(AlarmStatusColorProperty, value);
    }

    /// <summary>Gets or sets the color of the status text and bar fill for readings with bad quality. The default is <see langword="null"/>.</summary>
    public Color? BadQualityStatusColor
    {
        get => (Color?)GetValue(BadQualityStatusColorProperty);
        set => SetValue(BadQualityStatusColorProperty, value);
    }

    /// <summary>Gets or sets the color of the status text and bar fill when the reading is set up wrongly. The default is <see langword="null"/>.</summary>
    public Color? InvalidConfigurationStatusColor
    {
        get => (Color?)GetValue(InvalidConfigurationStatusColorProperty);
        set => SetValue(InvalidConfigurationStatusColorProperty, value);
    }

    /// <summary>Gets or sets the background color of the unfilled part of the range bar. The default is <see langword="null"/>.</summary>
    public Color? RangeTrackColor
    {
        get => (Color?)GetValue(RangeTrackColorProperty);
        set => SetValue(RangeTrackColorProperty, value);
    }

    /// <summary>Creates a read-only bindable property for a value taken from the state.</summary>
    /// <typeparam name="T">The property value type.</typeparam>
    /// <param name="name">The public property name.</param>
    /// <param name="defaultValue">The value used before one is set.</param>
    /// <returns>The key that allows the control to set the read-only property.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static BindablePropertyKey CreateReadOnlyProperty<T>(string name, T defaultValue) => BindableProperty.CreateReadOnly(
        name,
        typeof(T),
        typeof(ProcessValueIndicator),
        defaultValue);

    /// <summary>Creates a color property that reapplies the status colors when its value changes.</summary>
    /// <param name="name">The public property name.</param>
    /// <returns>The new bindable property.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static BindableProperty CreateThemeColorProperty(string name) => BindableProperty.Create(
        name,
        typeof(Color),
        typeof(ProcessValueIndicator),
        propertyChanged: static (view, _, _) => ((ProcessValueIndicator)view).ApplyStatusTheme());

    /// <summary>Updates the properties, labels, colors, bar and accessibility description from the state.</summary>
    private void Refresh()
    {
        var state = State ?? EmptyState;
        Label = state.Label;
        DisplayText = state.DisplayText;
        StatusText = state.StatusText;
        Percentage = state.Percentage;
        NormalizedValue = state.NormalizedValue;
        HasValidValue = state.HasValidValue;
        IsAlarm = state.IsAlarm;
        Status = state.Status;

        _label.Text = Label;
        _label.IsVisible = !string.IsNullOrWhiteSpace(Label);
        _value.Text = DisplayText;
        _status.Text = StatusText;
        ApplyStatusTheme();
        RefreshBarWidth();
        SemanticProperties.SetDescription(this, $"{Label} {DisplayText} {StatusText}".Trim());
    }

    /// <summary>Applies the colors that match the condition of the reading.</summary>
    private void ApplyStatusTheme()
    {
        var statusColor = Status switch
        {
            ProcessValueStatus.LowAlarm or ProcessValueStatus.HighAlarm => AlarmStatusColor,
            ProcessValueStatus.BadQuality => BadQualityStatusColor,
            ProcessValueStatus.InvalidConfiguration => InvalidConfigurationStatusColor,
            _ => NormalStatusColor,
        };

        _status.TextColor = statusColor;
        _barFill.Color = statusColor;
        _bar.BackgroundColor = RangeTrackColor;
    }

    /// <summary>Sets the width of the bar fill from the percentage. It does nothing before the bar has a width.</summary>
    private void RefreshBarWidth()
    {
        var width = _bar.Width;
        if (width <= 0)
        {
            return;
        }

        var fillWidth = width * Math.Clamp(Percentage, 0, MaximumPercentage) / MaximumPercentage;
        _barFill.WidthRequest = fillWidth <= 0 ? 0 : Math.Max(fillWidth, MinimumFilledBarWidth);
    }
}

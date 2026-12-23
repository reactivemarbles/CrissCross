// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using AppBarButton = CrissCross.Reactive.Avalonia.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.Reactive.Avalonia.UI.Controls.SymbolRegular;
using PortableColorPicker = CrissCross.Reactive.Avalonia.UI.Controls.ColorPicker;
#else
using AppBarButton = CrissCross.Avalonia.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.Avalonia.UI.Controls.SymbolRegular;
using PortableColorPicker = CrissCross.Avalonia.UI.Controls.ColorPicker;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Builds the popup where the user changes plot and data series settings.</summary>
public partial class LiveChart
{
    /// <summary>The padding around the popup content, in device-independent pixels.</summary>
    private const double PopupPadding = 16;

    /// <summary>The width of the popup content, in device-independent pixels.</summary>
    private const double PopupWidth = 420;

    /// <summary>The height of the color swatch and color picker, in device-independent pixels.</summary>
    private const double ColorPickerHeight = 32;

    /// <summary>The smallest value allowed for the popup's maximum height, in device-independent pixels.</summary>
    private const double MinimumPopupHeight = 220;

    /// <summary>The part of the chart height kept free for the toolbar when sizing the popup.</summary>
    private const double PopupHeightInset = 100;

    /// <summary>The space between settings sections.</summary>
    private const double SectionSpacing = 10;

    /// <summary>The space around numeric inputs and beside action buttons.</summary>
    private const double InputSpacing = 6;

    /// <summary>The space below labels.</summary>
    private const double LabelSpacing = 2;

    /// <summary>The space below descriptions.</summary>
    private const double DescriptionSpacing = 4;

    /// <summary>The value of the red and green channels of the popup background color.</summary>
    private const byte PopupBackgroundRedGreen = 37;

    /// <summary>The value of the blue channel of the popup background color.</summary>
    private const byte PopupBackgroundBlue = 38;

    /// <summary>The label of the settings that show data coordinates at the pointer.</summary>
    private const string PointerValuesLabel = "Pointer values";

    /// <summary>The popup action buttons whose icons show the current state, each with the function that picks its icon.</summary>
    private readonly List<(AppBarButton Button, Func<AppBarIcons> Icon)> _settingsActions = [];

    /// <summary>The most recently created settings popup, which may be closed, or null before the first one.</summary>
    private Popup? _settingsPopup;

    /// <summary>The time, in milliseconds, over which incoming reactive updates are grouped into a batch. Zero is the default.</summary>
    private double _batchWindowMilliseconds;

    /// <summary>The maximum number of updates in one batch. The default is 1.</summary>
    private int _maximumBatchSize = 1;

    /// <summary>The rule for choosing which data to keep when it exceeds its limit.</summary>
    private ReactivePlotOverflowStrategy _overflowStrategy;

    /// <summary>The rule for handling invalid reactive updates.</summary>
    private ReactivePlotErrorMode _errorMode;

    /// <summary>Gets all values of an enumeration to offer as choices in a setting.</summary>
    /// <typeparam name="T">The enumeration type.</typeparam>
    /// <returns>An array of the values that the enumeration defines.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static T[] GetSettingsChoices<T>()
        where T : struct, Enum =>
#if NET6_0_OR_GREATER
        Enum.GetValues<T>();
#else
        (T[])Enum.GetValues(typeof(T));
#endif

    /// <summary>Adds a labelled text box for a number. The text box is not bound to a setting.</summary>
    /// <param name="panel">The panel that receives the label and text box.</param>
    /// <param name="label">The text shown above the text box.</param>
    /// <param name="value">The starting number, written in the current culture's format.</param>
    /// <returns>The new text box, so the caller can read what the user types.</returns>
    private static TextBox AddValueInput(Panel panel, string label, double value)
    {
        panel.Children.Add(new TextBlock { Text = label, Foreground = Brushes.White, Margin = new(0, InputSpacing, 0, LabelSpacing) });
        var input = new TextBox { Text = value.ToString(CultureInfo.CurrentCulture), };
        panel.Children.Add(input);
        return input;
    }

    /// <summary>Tries to read a finite number from a text box, using the current culture's number format.</summary>
    /// <param name="input">The text box to read.</param>
    /// <param name="value">The number read from the text. Do not use it when the method returns <see langword="false"/>.</param>
    /// <returns><see langword="true"/> if the text is a number that is not NaN (not a number) or infinity; otherwise, <see langword="false"/>.</returns>
    private static bool TryReadFinite(TextBox input, out double value) =>
        double.TryParse(input.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
        && !double.IsNaN(value) && !double.IsInfinity(value);

    /// <summary>Adds a heading and an explanation for a setting.</summary>
    /// <param name="panel">The panel that receives the text.</param>
    /// <param name="label">The heading text. An empty string adds no heading.</param>
    /// <param name="description">The explanation, which wraps onto more lines as needed.</param>
    private static void AddDescription(Panel panel, string label, string description)
    {
        if (label.Length > 0)
        {
            panel.Children.Add(new TextBlock { Text = label, Foreground = Brushes.White, FontWeight = FontWeight.SemiBold, Margin = new(0, SectionSpacing, 0, LabelSpacing) });
        }

        panel.Children.Add(new TextBlock { Text = description, Foreground = Brushes.LightGray, TextWrapping = TextWrapping.Wrap, Margin = new(0, 0, 0, DescriptionSpacing) });
    }

    /// <summary>Adds a described check box that is bound both ways to a setting and writes each change at once.</summary>
    /// <param name="panel">The panel that receives the check box.</param>
    /// <param name="label">The heading and check box text.</param>
    /// <param name="description">The explanation of the setting.</param>
    /// <param name="source">The object that holds the setting.</param>
    /// <param name="property">The name of the property on <paramref name="source"/> to bind.</param>
    private static void AddBoundToggle(Panel panel, string label, string description, object source, string property)
    {
        AddDescription(panel, label, description);
        var toggle = new CheckBox { Content = label, Foreground = Brushes.White, };
        var binding = CreateSettingsBinding(source, property);
        binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
        _ = toggle.Bind(CheckBox.IsCheckedProperty, binding);
        panel.Children.Add(toggle);
    }

    /// <summary>Adds a described text box bound both ways to a setting. It checks and writes the value when it loses focus.</summary>
    /// <param name="panel">The panel that receives the text box.</param>
    /// <param name="label">The heading text.</param>
    /// <param name="description">The explanation of the setting.</param>
    /// <param name="source">The object that holds the setting.</param>
    /// <param name="property">The name of the property on <paramref name="source"/> to bind.</param>
    private static void AddBoundEditor(Panel panel, string label, string description, object source, string property)
    {
        AddDescription(panel, label, description);
        var editor = new TextBox { Margin = new(0, 0, 0, DescriptionSpacing) };
        _ = editor.Bind(TextBox.TextProperty, CreateSettingsBinding(source, property));
        panel.Children.Add(editor);
    }

    /// <summary>Adds a color swatch that opens a color picker with transparency control. The picker works on all platforms.</summary>
    /// <param name="panel">The panel that receives the swatch.</param>
    /// <param name="source">The series settings object. Its color property is updated as soon as the user picks a color.</param>
    private static void AddBoundColorPicker(Panel panel, object source)
    {
        const string description = "Select the color swatch to choose a series color and transparency. Changes apply immediately.";
        AddDescription(panel, "Color", description);
        var picker = new PortableColorPicker { MinHeight = ColorPickerHeight, Margin = new(0, 0, 0, DescriptionSpacing), IsAlphaEnabled = true };
        AutomationProperties.SetName(picker, "Series color");
        var binding = SettingsBinding.Create(source, nameof(ChartObjects.Color));
        binding.Mode = BindingMode.TwoWay;
        binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
        binding.Converter = new PlotSettingsColorConverter();
        _ = picker.Bind(PortableColorPicker.ColorProperty, binding);
        var swatch = new Button { Height = ColorPickerHeight, HorizontalAlignment = HorizontalAlignment.Stretch };
        AutomationProperties.SetName(swatch, "Series color");
        ToolTip.SetTip(swatch, description);
        swatch.Flyout = new Flyout { Content = picker };
        _ = picker.GetObservable(PortableColorPicker.ColorProperty).Subscribe(color => swatch.Background = new SolidColorBrush(color));
        panel.Children.Add(swatch);
    }

    /// <summary>Adds a described drop-down list that is bound both ways to a setting and writes each choice at once.</summary>
    /// <param name="panel">The panel that receives the list.</param>
    /// <param name="label">The heading text.</param>
    /// <param name="description">The explanation of the setting.</param>
    /// <param name="source">The object that holds the setting.</param>
    /// <param name="property">The name of the property on <paramref name="source"/> to bind.</param>
    /// <param name="choices">The values that the user can pick from.</param>
    private static void AddBoundChoice(Panel panel, string label, string description, object source, string property, Array choices)
    {
        AddDescription(panel, label, description);
        var editor = new ComboBox { ItemsSource = choices, };
        var binding = CreateSettingsBinding(source, property);
        binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
        _ = editor.Bind(SelectingItemsControl.SelectedItemProperty, binding);
        panel.Children.Add(editor);
    }

    /// <summary>Creates a two-way binding to a setting that checks the value before writing it.</summary>
    /// <param name="source">The object that holds the setting.</param>
    /// <param name="property">The name of the property on <paramref name="source"/> to bind.</param>
    /// <returns>A binding that writes when the control loses focus. The caller may change that trigger.</returns>
    private static global::Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindingExtension CreateSettingsBinding(object source, string property)
    {
        var binding = SettingsBinding.Create(source, property);
        binding.Mode = BindingMode.TwoWay;
        binding.UpdateSourceTrigger = UpdateSourceTrigger.LostFocus;
        binding.Converter = new SettingsValueConverter(property);
        return binding;
    }

    /// <summary>Adds the appearance, streaming and point limit editors that the series' plot type supports.</summary>
    /// <param name="series">The panel that holds the editors for this series.</param>
    /// <param name="settings">The settings of the reactive data series.</param>
    private static void AddReactiveAppearanceEditors(Panel series, ReactivePlotSeriesSettings settings)
    {
        AddBoundEditor(series, "Series name", "The label shown in the series selector and plot legend; the feed identity remains stable.", settings, nameof(ReactivePlotSeriesSettings.SeriesLabel));
        AddBoundColorPicker(series, settings);
        if (settings.PlotType != PlotType.Bar)
        {
            AddBoundEditor(series, "Line width", "Stroke thickness in pixels. Zero hides connecting lines.", settings, nameof(ReactivePlotSeriesSettings.LineWidth));
        }

        if (settings.PlotType == PlotType.Streamer)
        {
            AddBoundChoice(
                series,
                "Streaming display",
                "Scroll the sample window left or right, or overwrite a fixed window with a sweep moving left or right.",
                settings,
                nameof(ReactivePlotSeriesSettings.StreamerViewMode),
                GetSettingsChoices<StreamerViewMode>());
            AddBoundEditor(series, "Sample interval", "Positive numeric X-axis distance between streamed samples.", settings, nameof(ReactivePlotSeriesSettings.SamplePeriod));
        }

        if (settings.PlotType != PlotType.Bar)
        {
            AddBoundEditor(series, "Marker size", "Size of point symbols in pixels. Zero hides point symbols.", settings, nameof(ReactivePlotSeriesSettings.MarkerSize));
            AddBoundChoice(
                series,
                "Line and points",
                "Connect samples, show individual points, combine both, or hide both.",
                settings,
                nameof(ReactivePlotSeriesSettings.LineMode),
                GetSettingsChoices<PlotLineMode>());
        }

        if (settings.PlotType == PlotType.Area)
        {
            AddBoundChoice(
                series,
                "Baseline mode",
                "Fill the area down to zero or a custom Y reference, or turn off the fill.",
                settings,
                nameof(ReactivePlotSeriesSettings.BaselineMode),
                GetSettingsChoices<PlotBaselineMode>());
            AddBoundEditor(series, "Custom baseline", "The reference Y value used when the baseline mode is Custom.", settings, nameof(ReactivePlotSeriesSettings.Baseline));
        }

        AddBoundEditor(
            series,
            "Retained points",
            "Maximum retained samples. Empty uses source retention. Resizing a streamer clears its sample buffer.",
            settings,
            nameof(ReactivePlotSeriesSettings.MaxPoints));
    }

    /// <summary>Adds an app bar button with a heading and explanation. A click runs the action and then refreshes the state icons.</summary>
    /// <param name="panel">The panel that receives the button row.</param>
    /// <param name="label">The heading and accessible name. It also picks the icon when <paramref name="stateIcon"/> is null.</param>
    /// <param name="description">The explanation shown beside the button and used as its accessible help text.</param>
    /// <param name="action">The work to run when the user clicks the button.</param>
    /// <param name="stateIcon">A function that returns the icon for the feature's current state, or null for a fixed icon.</param>
    private void AddAction(Panel panel, string label, string description, Action action, Func<AppBarIcons>? stateIcon = null)
    {
        var icon = label switch
        {
            "Follow / explore data" => AppBarIcons.Lock,
            PointerValuesLabel => AppBarIcons.Target,
            "Plot legend" or "Series selector" => AppBarIcons.List,
            "Grid lines" => AppBarIcons.Grid,
            "Y-axis visibility" => AppBarIcons.ArrowUp,
            "Clear annotations" => AppBarIcons.Delete,
            "Add crosshair" => AppBarIcons.Add,
            "Apply fixed ranges" or "Fit axes now" => AppBarIcons.Zoom,
            "Light / dark plot" => AppBarIcons.FontColor,
            _ => AppBarIcons.Refresh,
        };
        var button = new AppBarButton { Icon = stateIcon?.Invoke() ?? icon, HorizontalAlignment = HorizontalAlignment.Left };
        AutomationProperties.SetName(button, label);
        AutomationProperties.SetHelpText(button, description);
        if (stateIcon is not null)
        {
            _settingsActions.Add((button, stateIcon));
        }

        button.Click += (_, _) =>
        {
            action();
            UpdateSettingsActionIcons();
        };
        var row = new DockPanel { Margin = new(0, DescriptionSpacing, 0, DescriptionSpacing) };
        DockPanel.SetDock(button, Dock.Left);
        row.Children.Add(button);
        var text = new StackPanel { Margin = new(InputSpacing, 0, 0, 0) };
        AddDescription(text, label, description);
        row.Children.Add(text);
        panel.Children.Add(row);
    }

    /// <summary>Opens the popup for settings of the whole plot and of each data series. If the popup is open, this method closes it instead.</summary>
    private void OpenPlotSettings()
    {
        if (_settingsPopup is { IsOpen: true })
        {
            _settingsPopup.IsOpen = false;
            return;
        }

        if (_settingsPopup is { } previousPopup)
        {
            _ = LayoutRoot.Children.Remove(previousPopup);
        }

        _settingsActions.Clear();
        var panel = new StackPanel { Margin = new(PopupPadding), Width = PopupWidth };
        AddDescription(panel, "Plot settings", "Changes apply immediately. Expand a series below to configure its attached feed.");
        AddPlotActions(panel);
        AddPlotEditors(panel);
        AddSeriesEditors(panel);

        _settingsPopup = new Popup
        {
            PlacementTarget = PlotSettings,
            Placement = PlacementMode.Bottom,
            IsLightDismissEnabled = true,
            Child = new Border
            {
                Background = new SolidColorBrush(global::Avalonia.Media.Color.FromRgb(PopupBackgroundRedGreen, PopupBackgroundRedGreen, PopupBackgroundBlue)),
                BorderBrush = Brushes.Gray,
                BorderThickness = new(1),
                Child = new ScrollViewer { MaxHeight = Math.Max(MinimumPopupHeight, Bounds.Height - PopupHeightInset), VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = panel },
            },
        };
        LayoutRoot.Children.Add(_settingsPopup);
        _settingsPopup.IsOpen = true;
    }

    /// <summary>Refreshes stateful action icons without rebuilding the popup.</summary>
    private void UpdateSettingsActionIcons()
    {
        foreach (var (button, icon) in _settingsActions)
        {
            button.Icon = icon();
        }
    }

    /// <summary>Adds a collapsible group of editors for each reactive data series, then for each other series.</summary>
    /// <param name="panel">The panel that receives the groups.</param>
    private void AddSeriesEditors(Panel panel)
    {
        foreach (var settings in ViewModel!.SeriesSettings)
        {
            var series = new StackPanel();
            AddDescription(series, settings.PlotType.ToString(), "Appearance and retention settings apply to this feed and persist as new data arrives.");
            AddBoundToggle(series, "Visible", "Display this series. Hiding it does not pause incoming data.", settings, nameof(ReactivePlotSeriesSettings.IsVisible));
            AddBoundToggle(
                series,
                "Pause feed",
                "Freeze this series until resumed. Snapshot feeds may then display their retained history.",
                settings,
                nameof(ReactivePlotSeriesSettings.IsPaused));
            if (settings.PlotType is PlotType.Signal or PlotType.SignalXY)
            {
                AddBoundToggle(
                    series,
                    PointerValuesLabel,
                    "Show the nearest sample and its coordinates as the pointer moves.",
                    settings,
                    nameof(ReactivePlotSeriesSettings.IsCrossHairVisible));
            }

            AddBoundToggle(series, "Include in plot legend", "Include the series name in the legend drawn inside the plot.", settings, nameof(ReactivePlotSeriesSettings.ShowInLegend));
            AddReactiveAppearanceEditors(series, settings);
            panel.Children.Add(new Expander { Header = settings.SeriesName, Content = series, Margin = new(0, SectionSpacing, 0, 0) });
        }

        AddLegacySeriesEditors(panel);
    }

    /// <summary>Checks whether a series name belongs to a reactive series, which has its own editors.</summary>
    /// <param name="name">The series name to compare with each reactive series label.</param>
    /// <returns><see langword="true"/> if a reactive series has that label; otherwise, <see langword="false"/>.</returns>
    private bool IsReactiveSeries(string? name)
    {
        foreach (var settings in ViewModel!.SeriesSettings)
        {
            if (settings.SeriesLabel == name)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Adds editors for legacy series, which are plot series that have no reactive series settings.</summary>
    /// <param name="panel">The panel that receives the editors.</param>
    private void AddLegacySeriesEditors(Panel panel)
    {
        foreach (var line in ViewModel!.PlotLinesCollectionUI)
        {
            var series = new StackPanel();
            var settings = line.ChartSettings;
            if (IsReactiveSeries(settings.ItemName))
            {
                continue;
            }

            AddBoundToggle(series, "Visible", "Display or hide the series while continuing to receive its data.", settings, nameof(ChartObjects.IsChecked));
            if (line is not SignalXY_UI)
            {
                AddBoundToggle(series, "Pause feed", "Stop accepting new samples until resumed; skipped samples are not replayed.", settings, nameof(ChartObjects.IsPaused));
            }

            if (line is SignalUI or SignalXY_UI)
            {
                AddBoundToggle(series, PointerValuesLabel, "Show nearest-point marker, crosshair, and coordinates for this series.", settings, nameof(ChartObjects.IsCrossHairVisible));
            }

            AddBoundEditor(series, "Series name", "The name shown in the series selector.", settings, nameof(ChartObjects.ItemName));
            AddBoundColorPicker(series, settings);
            AddBoundEditor(series, "Line width", "Thickness of connecting lines in pixels.", settings, nameof(ChartObjects.LineWidth));
            panel.Children.Add(new Expander { Header = settings.ItemName, Content = series, Margin = new(0, SectionSpacing, 0, 0) });
        }
    }

    /// <summary>Adds the plot action buttons, such as following data, fitting axes, appearance and annotations.</summary>
    /// <param name="panel">The panel that receives the buttons.</param>
    private void AddPlotActions(Panel panel)
    {
        AddAction(
            panel,
            "Follow / explore data",
            "Toggle mouse pan and zoom. Following data continuously fits the axes to incoming samples.",
            ExecuteLockUnlock,
            () => _locked ? AppBarIcons.Lock : AppBarIcons.View);
        AddAction(
            panel,
            PointerValuesLabel,
            "Toggle nearest-point markers and coordinates for signal feeds.",
            ExecuteMarkerOnOff,
            () => ViewModel!.CrossHairEnabled ? AppBarIcons.Target : AppBarIcons.Cancel);
        AddAction(panel, "Fit axes now", "Fit all axes to visible data once, preserving the current follow or exploration mode.", () =>
        {
            ViewModel!.AvaPlot1vm!.Plot.Axes.AutoScale();
            ViewModel.AvaPlot1vm.Refresh();
        });
        AddAppearanceActions(panel);
        AddAnnotationActions(panel);
    }

    /// <summary>Adds buttons for the theme, plot legend, grid lines, series selector and Y-axis visibility.</summary>
    /// <param name="panel">The panel that receives the buttons.</param>
    private void AddAppearanceActions(Panel panel)
    {
        AddAction(
            panel,
            "Light / dark plot",
            "Switch plot background, grid, axis, and legend colors between light and dark themes.",
            () => ViewModel!.ApplyTheme(ViewModel.CurrentTheme == ReactivePlotTheme.Dark ? ReactivePlotTheme.Light : ReactivePlotTheme.Dark),
            static () => AppBarIcons.FontColor);
        AddAction(
            panel,
            "Plot legend",
            "Show or hide the legend drawn inside the plot. Series can be excluded separately.",
            () =>
        {
            ViewModel!.AvaPlot1vm!.Plot.Legend.IsVisible = !ViewModel.AvaPlot1vm.Plot.Legend.IsVisible;
            ViewModel.AvaPlot1vm.Refresh();
        },
            () => ViewModel!.AvaPlot1vm!.Plot.Legend.IsVisible ? AppBarIcons.List : AppBarIcons.Cancel);
        AddAction(
            panel,
            "Grid lines",
            "Show or hide the major horizontal and vertical grid lines behind the data.",
            () =>
        {
            var grid = ViewModel!.AvaPlot1vm!.Plot.Grid;
            var show = grid.XAxisStyle.MajorLineStyle.Width == 0;
            grid.XAxisStyle.MajorLineStyle.Width = show ? 1 : 0;
            grid.YAxisStyle.MajorLineStyle.Width = show ? 1 : 0;
            ViewModel.AvaPlot1vm.Refresh();
        },
            () => ViewModel!.AvaPlot1vm!.Plot.Grid.XAxisStyle.MajorLineStyle.Width > 0 ? AppBarIcons.Grid : AppBarIcons.Cancel);
        AddAction(
            panel,
            "Series selector",
            "Show or hide the external series selector without affecting the legend inside the plot.",
            () =>
        {
            var show = !TopLegend.IsVisible && !RightLegend.IsVisible;
            TopLegend.IsVisible = show && LegendPosition == LegendPosition.Top;
            RightLegend.IsVisible = show && LegendPosition == LegendPosition.Right;
        },
            () => TopLegend.IsVisible || RightLegend.IsVisible ? AppBarIcons.View : AppBarIcons.Cancel);
        AddAction(
            panel,
            "Y-axis visibility",
            "Show or hide all configured vertical axes; data remains visible.",
            () =>
        {
            var show = !HasVisibleYAxis();
            foreach (var axis in ViewModel!.YAxisList)
            {
                axis.IsVisible = show;
            }

            ViewModel.AvaPlot1vm!.Refresh();
        },
            () => HasVisibleYAxis() ? AppBarIcons.ArrowUp : AppBarIcons.Cancel);
    }

    /// <summary>Adds buttons that add a crosshair and clear coordinate labels and crosshairs.</summary>
    /// <param name="panel">The panel that receives the buttons.</param>
    private void AddAnnotationActions(Panel panel)
    {
        AddAction(panel, "Add crosshair", "Add a crosshair that follows the pointer on the primary axes. Clear annotations removes added crosshairs.", () => ViewModel!.AddCrosshair());
        AddAction(panel, "Clear annotations", "Remove Ctrl+click coordinate labels and added pointer crosshairs without deleting feed data.", () =>
        {
            ViewModel!.ClearLabels();
            ViewModel.ClearAxisCrosshairs();
        });
    }

    /// <summary>Checks whether any of the chart's configured Y axes is visible.</summary>
    /// <returns><see langword="true"/> if at least one Y axis is visible; otherwise, <see langword="false"/>.</returns>
    private bool HasVisibleYAxis()
    {
        foreach (var axis in ViewModel!.YAxisList)
        {
            if (axis.IsVisible)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Adds editors that affect the whole plot: title, series selector, point limit, axis ranges and feed delivery.</summary>
    /// <param name="panel">The panel that receives the editors.</param>
    private void AddPlotEditors(Panel panel)
    {
        AddBoundEditor(panel, "Title", "Text displayed above the chart. A single space hides the title.", this, nameof(TitleContent));
        AddBoundChoice(
            panel,
            "Series selector position",
            "Place the external feed visibility selector above or beside the chart. Left hides the current selector.",
            this,
            nameof(LegendPosition),
            GetSettingsChoices<LegendPosition>());
        AddBoundToggle(panel, "Limit displayed points", "Display the most recent samples instead of the full retained history.", this, nameof(UseFixedNumberOfPoints));
        AddBoundEditor(panel, "Displayed point count", "Number of recent samples shown when the point limit is enabled; must be positive.", this, nameof(NumberPointsPlotted));
        AddAxisEditors(panel);
        AddBindingEditors(panel);
    }

    /// <summary>Adds a collapsible group where the user sets a fixed X range and a fixed range for one Y axis.</summary>
    /// <param name="panel">The panel that receives the group.</param>
    private void AddAxisEditors(Panel panel)
    {
        var content = new StackPanel();
        AddDescription(content, "Manual axis ranges", "Apply a fixed range and enable exploration. Date/time X limits use OLE Automation day values, matching the plot coordinates.");
        var left = AddValueInput(content, "X minimum", ViewModel!.XAxis1.Min);
        var right = AddValueInput(content, "X maximum", ViewModel.XAxis1.Max);
        var axis = new ComboBox
        {
            ItemsSource = ViewModel.YAxisList,
            ItemTemplate = new global::Avalonia.Controls.Templates.FuncDataTemplate<CrissCross.Plot.IYAxis>(static (item, _) => new TextBlock { Text = item?.Label.Text }),
        };
        content.Children.Add(axis);
        var bottom = AddValueInput(content, "Y minimum", 0);
        var top = AddValueInput(content, "Y maximum", 0);
        axis.SelectionChanged += (_, _) =>
        {
            if (axis.SelectedItem is not CrissCross.Plot.IYAxis selected)
            {
                return;
            }

            bottom.Text = selected.Min.ToString(CultureInfo.CurrentCulture);
            top.Text = selected.Max.ToString(CultureInfo.CurrentCulture);
        };
        axis.SelectedIndex = 0;
        var error = new TextBlock { Foreground = Brushes.OrangeRed, TextWrapping = TextWrapping.Wrap };
        AddAction(content, "Apply fixed ranges", "Set the X range and selected Y-axis range. Automatic following stops until Follow data is selected.", () =>
        {
            if (!TryReadFinite(left, out var xMinimum) || !TryReadFinite(right, out var xMaximum)
                || !TryReadFinite(bottom, out var yMinimum) || !TryReadFinite(top, out var yMaximum)
                || xMinimum >= xMaximum || yMinimum >= yMaximum || axis.SelectedItem is not CrissCross.Plot.IYAxis selected)
            {
                error.Text = "Enter finite numbers with each minimum smaller than its maximum, and select a Y axis.";
                return;
            }

            error.Text = string.Empty;
            _needLock = false;
            ExecuteLockUnlock();
            ViewModel.AvaPlot1vm!.Plot.Axes.SetLimitsX(xMinimum, xMaximum, ViewModel.XAxis1);
            ViewModel.AvaPlot1vm.Plot.Axes.SetLimitsY(yMinimum, yMaximum, selected);
            ViewModel.AvaPlot1vm.Refresh();
        });
        content.Children.Add(error);
        panel.Children.Add(new Expander { Header = "Axis ranges", Content = content, Margin = new(0, SectionSpacing, 0, 0) });
    }

    /// <summary>Adds a group for batching, overflow and invalid update settings. It adds nothing when the chart has no reactive plot sources.</summary>
    /// <param name="panel">The panel that receives the group.</param>
    private void AddBindingEditors(Panel panel)
    {
        if (ReactivePlotSources is null)
        {
            return;
        }

        var content = new StackPanel();
        AddDescription(
            content,
            "Feed connection",
            $"State: {_reactivePlotConnection?.CurrentState}. Applying reconnects feeds, clears history and resets series settings. Replay depends on the source.");
        AddDescription(
            content,
            "Batching",
            "Group updates for this many milliseconds, then dispatch them to the plot. Zero delivers updates immediately. The maximum batch size can deliver a batch before the time window ends.");
        var window = AddValueInput(content, "Batch window (milliseconds)", _batchWindowMilliseconds);
        var count = AddValueInput(content, "Maximum batch size", _maximumBatchSize);
        AddDescription(
            content,
            "Overflow policy",
            "DropOldest / KeepLatest retain recent data. DropNewest preserves older data. BlockSource behaves as DropOldest; it does not block producers.");
        var overflow = new ComboBox { ItemsSource = GetSettingsChoices<ReactivePlotOverflowStrategy>(), SelectedItem = _overflowStrategy };
        content.Children.Add(overflow);
        AddDescription(
            content,
            "Invalid updates",
            "StopSeries stops a failed feed. ContinueWithRetry accepts further updates but cannot restart a terminated source. IgnoreInvalidUpdates skips invalid envelopes.");
        var errors = new ComboBox { ItemsSource = GetSettingsChoices<ReactivePlotErrorMode>(), SelectedItem = _errorMode };
        content.Children.Add(errors);
        var error = new TextBlock { Foreground = Brushes.OrangeRed, TextWrapping = TextWrapping.Wrap };
        AddAction(content, "Apply and reconnect feeds", "Reconnect using the selected delivery policies; clear history and reset per-series configuration.", () =>
        {
            if (!TryReadFinite(window, out var milliseconds) || milliseconds < 0 || milliseconds > int.MaxValue
                || !int.TryParse(count.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var maximum) || maximum < 1)
            {
                error.Text = "Use a nonnegative batch window no greater than 2147483647 milliseconds and a positive integer batch size.";
                return;
            }

            _batchWindowMilliseconds = milliseconds;
            _maximumBatchSize = maximum;
            _overflowStrategy = (ReactivePlotOverflowStrategy)overflow.SelectedItem!;
            _errorMode = (ReactivePlotErrorMode)errors.SelectedItem!;
            ChangeReactivePlotSources(ReactivePlotSources);
            _settingsPopup!.IsOpen = false;
            OpenPlotSettings();
        });
        content.Children.Add(error);
        panel.Children.Add(new Expander { Header = "Feed delivery and overflow", Content = content, Margin = new(0, SectionSpacing, 0, 0) });
    }

    /// <summary>Checks and converts text typed by the user before the binding writes it to a setting.</summary>
    /// <param name="property">The name of the edited property, which decides the allowed number range.</param>
    private sealed class SettingsValueConverter(string property) : global::Avalonia.Data.Converters.IValueConverter
    {
        /// <inheritdoc />
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value;

        /// <inheritdoc />
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not string text)
            {
                return value;
            }

            if (targetType == typeof(string))
            {
                return text;
            }

            if (string.IsNullOrWhiteSpace(text) && Nullable.GetUnderlyingType(targetType) is not null)
            {
                return null;
            }

            if (!double.TryParse(text, NumberStyles.Float, culture, out var number) || !IsValidNumber(number))
            {
                return InvalidValue();
            }

            var type = Nullable.GetUnderlyingType(targetType) ?? targetType;
            return type == typeof(int) ? ConvertInteger(number) : number;
        }

        /// <summary>Converts a number to a 32-bit integer if it is within the integer range. Any fraction is cut off.</summary>
        /// <param name="number">The number read from the text.</param>
        /// <returns>The integer, or a data validation error notification when the number is out of range.</returns>
        private static object ConvertInteger(double number) => number is >= int.MinValue and <= int.MaxValue
            ? (object)(int)number
            : InvalidValue();

        /// <summary>Creates the error that tells the user the typed value is not allowed.</summary>
        /// <returns>A binding notification that holds a <see cref="FormatException"/> as a data validation error.</returns>
        private static BindingNotification InvalidValue() => new(new FormatException("Enter a finite value within the supported range."), BindingErrorType.DataValidationError);

        /// <summary>Checks that a number is finite and within the range allowed for the edited property.</summary>
        /// <param name="number">The number read from the text.</param>
        /// <returns><see langword="true"/> if the property accepts the number; otherwise, <see langword="false"/>.</returns>
        private bool IsValidNumber(double number)
        {
            if (!double.IsFinite(number))
            {
                return false;
            }

            return property switch
            {
                nameof(NumberPointsPlotted) or nameof(ReactivePlotSeriesSettings.MaxPoints) => number >= 1 && Math.Abs(number - Math.Truncate(number)) <= double.Epsilon,
                nameof(ChartObjects.LineWidth) or nameof(ReactivePlotSeriesSettings.MarkerSize) => number is >= 0 and <= float.MaxValue,
                nameof(ReactivePlotSeriesSettings.SamplePeriod) => number > 0,
                _ => true,
            };
        }
    }
}

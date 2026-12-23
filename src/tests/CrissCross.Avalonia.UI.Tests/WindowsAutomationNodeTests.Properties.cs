// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using Label = Avalonia.Controls.TextBlock;
using Viewer = Avalonia.Controls.ScrollViewer;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the values Windows reads from each kind of control.</summary>
public sealed partial class WindowsAutomationNodeTests
{
    /// <summary>The name of a button in the tables of cases.</summary>
    private const string ButtonCase = "button";

    /// <summary>The name of a slider in the tables of cases.</summary>
    private const string SliderCase = "slider";

    /// <summary>The name of a scroll viewer in the tables of cases.</summary>
    private const string ScrollCase = "scroll";

    /// <summary>The name of a list in the tables of cases.</summary>
    private const string ListCase = "list";

    /// <summary>The name of a check box in the tables of cases.</summary>
    private const string CheckCase = "check";

    /// <summary>The name of a combo box in the tables of cases.</summary>
    private const string ComboCase = "combo";

    /// <summary>The name of a read-only text box in the tables of cases.</summary>
    private const string TextCase = "text";

    /// <summary>The lowest value of the slider.</summary>
    private const double SliderMinimum = 2;

    /// <summary>The highest value of the slider.</summary>
    private const double SliderMaximum = 8;

    /// <summary>The value of the slider.</summary>
    private const double SliderValue = 4;

    /// <summary>The large step of the slider.</summary>
    private const double SliderLargeChange = 3;

    /// <summary>The width and height of the scroll viewer. Its content is narrower, and twice as high.</summary>
    private const double ViewportSize = 100;

    /// <summary>Checks each control type has the number Windows gives it.</summary>
    /// <param name="type">The control type.</param>
    /// <param name="expected">The number.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(AutomationControlType.Button, 50_000)]
    [Arguments(AutomationControlType.Calendar, 50_001)]
    [Arguments(AutomationControlType.CheckBox, 50_002)]
    [Arguments(AutomationControlType.ComboBox, 50_003)]
    [Arguments(AutomationControlType.Edit, 50_004)]
    [Arguments(AutomationControlType.Hyperlink, 50_005)]
    [Arguments(AutomationControlType.Image, 50_006)]
    [Arguments(AutomationControlType.ListItem, 50_007)]
    [Arguments(AutomationControlType.ComboBoxItem, 50_007)]
    [Arguments(AutomationControlType.List, 50_008)]
    [Arguments(AutomationControlType.Menu, 50_009)]
    [Arguments(AutomationControlType.MenuBar, 50_010)]
    [Arguments(AutomationControlType.MenuItem, 50_011)]
    [Arguments(AutomationControlType.ProgressBar, 50_012)]
    [Arguments(AutomationControlType.RadioButton, 50_013)]
    [Arguments(AutomationControlType.ScrollBar, 50_014)]
    [Arguments(AutomationControlType.Slider, 50_015)]
    [Arguments(AutomationControlType.Spinner, 50_016)]
    [Arguments(AutomationControlType.StatusBar, 50_017)]
    [Arguments(AutomationControlType.Tab, 50_018)]
    [Arguments(AutomationControlType.TabItem, 50_019)]
    [Arguments(AutomationControlType.Text, 50_020)]
    [Arguments(AutomationControlType.ToolBar, 50_021)]
    [Arguments(AutomationControlType.ToolTip, 50_022)]
    [Arguments(AutomationControlType.Tree, 50_023)]
    [Arguments(AutomationControlType.TreeItem, 50_024)]
    [Arguments(AutomationControlType.Custom, 50_025)]
    [Arguments(AutomationControlType.Group, 50_026)]
    [Arguments(AutomationControlType.Expander, 50_026)]
    [Arguments(AutomationControlType.None, 50_026)]
    [Arguments(AutomationControlType.Thumb, 50_027)]
    [Arguments(AutomationControlType.DataGrid, 50_028)]
    [Arguments(AutomationControlType.DataItem, 50_029)]
    [Arguments(AutomationControlType.Document, 50_030)]
    [Arguments(AutomationControlType.SplitButton, 50_031)]
    [Arguments(AutomationControlType.Window, 50_032)]
    [Arguments(AutomationControlType.Pane, 50_033)]
    [Arguments(AutomationControlType.ScrollViewer, 50_033)]
    [Arguments(AutomationControlType.Header, 50_034)]
    [Arguments(AutomationControlType.HeaderItem, 50_035)]
    [Arguments(AutomationControlType.Table, 50_036)]
    [Arguments(AutomationControlType.TitleBar, 50_037)]
    [Arguments(AutomationControlType.Separator, 50_038)]
    public async Task ControlType_HasItsWindowsNumber(AutomationControlType type, int expected)
    {
        const int controlType = 30_003;
        var control = new Border();
        using var host = new ControlHost(control);
        using var context = new WindowsAutomationContext(host.Window);
        await Assert.That(context.Node(new TypedPeer(control, type)).GetPropertyValue(controlType)).IsEqualTo(expected);
    }

    /// <summary>Checks each landmark has the number and the name Windows gives it.</summary>
    /// <param name="type">The landmark, or null for a control that is not one.</param>
    /// <param name="expected">The number.</param>
    /// <param name="name">The name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(AutomationLandmarkType.Form, 80_001, "form")]
    [Arguments(AutomationLandmarkType.Main, 80_002, "main")]
    [Arguments(AutomationLandmarkType.Navigation, 80_003, "navigation")]
    [Arguments(AutomationLandmarkType.Search, 80_004, "search")]
    [Arguments(AutomationLandmarkType.Banner, 80_000, "banner")]
    [Arguments(null, null, null)]
    public async Task Landmark_HasItsWindowsNumber(AutomationLandmarkType? type, int? expected, string? name)
    {
        const int landmarkType = 30_157;
        const int localizedLandmarkType = 30_158;
        var control = new Button();
        AutomationProperties.SetLandmarkType(control, type);
        using var host = new ControlHost(control);
        using var context = new WindowsAutomationContext(host.Window);
        var node = context.Node(ControlAutomationPeer.CreatePeerForElement(control));
        await Assert.That(node.GetPropertyValue(landmarkType) as int?).IsEqualTo(expected);
        await Assert.That(node.GetPropertyValue(localizedLandmarkType)).IsEqualTo(name);
    }

    /// <summary>Checks heading levels 1 to 9 are numbered, and any other level is no heading.</summary>
    /// <param name="level">The level.</param>
    /// <param name="expected">The number.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, 80_050)]
    [Arguments(1, 80_051)]
    [Arguments(9, 80_059)]
    [Arguments(10, 80_050)]
    public async Task Heading_HasItsWindowsNumber(int level, int expected)
    {
        const int headingLevel = 30_173;
        var control = new Button();
        AutomationProperties.SetHeadingLevel(control, level);
        using var host = new ControlHost(control);
        using var context = new WindowsAutomationContext(host.Window);
        await Assert.That(context.Node(ControlAutomationPeer.CreatePeerForElement(control)).GetPropertyValue(headingLevel)).IsEqualTo(expected);
    }

    /// <summary>Checks the values of real controls, and that a value a control does not have is missing.</summary>
    /// <param name="control">The kind of control.</param>
    /// <param name="property">The number Windows gives the property.</param>
    /// <param name="expected">The value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ButtonCase, 30_005, "Save")]
    [Arguments(ButtonCase, 30_006, "Ctrl+S")]
    [Arguments(ButtonCase, 30_007, "S")]
    [Arguments(ButtonCase, 30_008, false)]
    [Arguments(ButtonCase, 30_009, true)]
    [Arguments(ButtonCase, 30_010, true)]
    [Arguments(ButtonCase, 30_011, "save-button")]
    [Arguments(ButtonCase, 30_012, "Button")]
    [Arguments(ButtonCase, 30_013, "Saves the file")]
    [Arguments(ButtonCase, 30_016, true)]
    [Arguments(ButtonCase, 30_017, true)]
    [Arguments(ButtonCase, 30_018, null)]
    [Arguments(ButtonCase, 30_019, false)]
    [Arguments(ButtonCase, 30_021, "command")]
    [Arguments(ButtonCase, 30_022, false)]
    [Arguments(ButtonCase, 30_024, "Avalonia")]
    [Arguments(ButtonCase, 30_026, "ready")]
    [Arguments(ButtonCase, 30_135, 2)]
    [Arguments(ButtonCase, 30_031, true)]
    [Arguments(ButtonCase, 30_033, false)]
    [Arguments(ButtonCase, 30_040, false)]
    [Arguments(ButtonCase, 30_045, null)]
    [Arguments(ButtonCase, 30_047, null)]
    [Arguments(ButtonCase, 30_053, null)]
    [Arguments(ButtonCase, 30_059, null)]
    [Arguments(ButtonCase, 30_070, null)]
    [Arguments(ButtonCase, 30_086, null)]
    [Arguments(ButtonCase, 1, null)]
    [Arguments(SliderCase, 30_033, true)]
    [Arguments(SliderCase, 30_047, SliderValue)]
    [Arguments(SliderCase, 30_048, false)]
    [Arguments(SliderCase, 30_049, SliderMinimum)]
    [Arguments(SliderCase, 30_050, SliderMaximum)]
    [Arguments(SliderCase, 30_051, SliderLargeChange)]
    [Arguments(SliderCase, 30_052, 1D)]
    [Arguments(ScrollCase, 30_034, true)]
    [Arguments(ScrollCase, 30_057, false)]
    [Arguments(ScrollCase, 30_058, true)]
    [Arguments(ScrollCase, 30_055, 0D)]
    [Arguments(ScrollCase, 30_056, 50D)]
    [Arguments(ScrollCase, 30_054, 100D)]
    [Arguments(ListCase, 30_037, true)]
    [Arguments(ListCase, 30_060, true)]
    [Arguments(ListCase, 30_061, false)]
    [Arguments(CheckCase, 30_041, true)]
    [Arguments(CheckCase, 30_086, 1)]
    [Arguments(ComboCase, 30_028, true)]
    [Arguments(ComboCase, 30_070, 0)]
    [Arguments(TextCase, 30_043, true)]
    [Arguments(TextCase, 30_045, "content")]
    [Arguments(TextCase, 30_046, true)]
    [Arguments(TextCase, 30_019, false)]
    public async Task Value_ComesFromTheControl(string control, int property, object? expected)
    {
        var target = CreateControl(control);
        using var host = new ControlHost(target);
        using var context = new WindowsAutomationContext(host.Window);
        await Assert.That(context.Node(ControlAutomationPeer.CreatePeerForElement(target)).GetPropertyValue(property)).IsEqualTo(expected);
    }

    /// <summary>Checks a list gives its selected items, and each item its list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task List_GivesItsSelectedItems()
    {
        const int selection = 30_059;
        const int isSelected = 30_079;
        const int container = 30_080;
        const int hasSelectionItem = 30_036;
        var list = (ListBox)CreateControl(ListCase);
        using var host = new ControlHost(list);
        using var context = new WindowsAutomationContext(host.Window);
        var node = context.Node(ControlAutomationPeer.CreatePeerForElement(list));
        var selected = (IWindowsRawElementProviderSimple[])node.GetPropertyValue(selection)!;
        await Assert.That(selected.Length).IsEqualTo(1);
        var item = (WindowsAutomationNode)selected[0];
        await Assert.That(item.GetPropertyValue(isSelected) is true).IsTrue();
        await Assert.That(item.GetPropertyValue(hasSelectionItem) is true).IsTrue();
        await Assert.That(item.GetPropertyValue(container)).IsSameReferenceAs(node);
    }

    /// <summary>Checks the click point is the middle of the control, and a label is found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClickPoint_IsTheMiddle()
    {
        const int bounds = 30_001;
        const int clickPoint = 30_014;
        const int labeledBy = 30_018;
        const int width = 2;
        const int height = 3;
        const double half = 0.5;
        var label = new Label { Text = "Name" };
        var button = new Button { Content = "Go" };
        AutomationProperties.SetLabeledBy(button, label);
        using var host = new ControlHost(new StackPanel { Children = { label, button } });
        using var context = new WindowsAutomationContext(host.Window);
        var node = context.Node(ControlAutomationPeer.CreatePeerForElement(button));
        var rectangle = (double[])node.GetPropertyValue(bounds)!;
        var point = (double[])node.GetPropertyValue(clickPoint)!;
        await Assert.That(rectangle[width]).IsGreaterThan(0);
        await Assert.That(point[0]).IsEqualTo(rectangle[0] + (rectangle[width] * half)).Within(half);
        await Assert.That(point[1]).IsEqualTo(rectangle[1] + (rectangle[height] * half)).Within(half);
        await Assert.That(node.GetPropertyValue(labeledBy)).IsSameReferenceAs(context.Node(ControlAutomationPeer.CreatePeerForElement(label)));
    }

    /// <summary>Checks the values that belong to the process, not to the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProcessValues_AreTheProcessesOwn()
    {
        const int runtimeId = 30_000;
        const int processId = 30_002;
        const int localizedControlType = 30_004;
        const int culture = 30_015;
        var button = CreateControl(ButtonCase);
        using var host = new ControlHost(button);
        using var context = new WindowsAutomationContext(host.Window);
        var node = context.Node(ControlAutomationPeer.CreatePeerForElement(button));
        await Assert.That(((int[])node.GetPropertyValue(runtimeId)!)[1]).IsEqualTo(node.GetRuntimeId()[1]);
        await Assert.That(node.GetPropertyValue(processId)).IsEqualTo(Environment.ProcessId);
        await Assert.That(node.GetPropertyValue(culture)).IsEqualTo(System.Globalization.CultureInfo.CurrentCulture.LCID);
        await Assert.That(node.GetPropertyValue(localizedControlType)).IsEqualTo("button");
    }

    /// <summary>Creates a control for a table of cases.</summary>
    /// <param name="kind">The kind of control.</param>
    /// <returns>The control.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The kind is unknown.</exception>
    private static Control CreateControl(string kind) => kind switch
    {
        ButtonCase => CreateButton(),
        SliderCase => new Slider { Minimum = SliderMinimum, Maximum = SliderMaximum, Value = SliderValue, LargeChange = SliderLargeChange, SmallChange = 1 },
        ScrollCase => new Viewer { Width = ViewportSize, Height = ViewportSize, Content = new Border { Width = 1, Height = ViewportSize + ViewportSize } },
        ListCase => new ListBox { ItemsSource = new[] { "one", "two" }, SelectionMode = SelectionMode.Multiple, SelectedIndex = 1 },
        CheckCase => new CheckBox { IsChecked = true },
        ComboCase => new ComboBox { ItemsSource = new[] { "one", "two" } },
        TextCase => new TextBox { Text = "content", IsReadOnly = true },
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    /// <summary>Creates a button with every value a screen reader can ask for.</summary>
    /// <returns>The button.</returns>
    private static Button CreateButton()
    {
        var button = new Button { Content = "Go" };
        AutomationProperties.SetName(button, "Save");
        AutomationProperties.SetAcceleratorKey(button, "Ctrl+S");
        AutomationProperties.SetAccessKey(button, "S");
        AutomationProperties.SetAutomationId(button, "save-button");
        AutomationProperties.SetHelpText(button, "Saves the file");
        AutomationProperties.SetItemType(button, "command");
        AutomationProperties.SetItemStatus(button, "ready");
        AutomationProperties.SetLiveSetting(button, AutomationLiveSetting.Assertive);
        return button;
    }

    /// <summary>Describes a control as any control type.</summary>
    /// <param name="owner">The control.</param>
    /// <param name="type">The control type.</param>
    private sealed class TypedPeer(Control owner, AutomationControlType type) : ControlAutomationPeer(owner)
    {
        /// <inheritdoc/>
        protected override AutomationControlType GetAutomationControlTypeCore() => type;
    }
}

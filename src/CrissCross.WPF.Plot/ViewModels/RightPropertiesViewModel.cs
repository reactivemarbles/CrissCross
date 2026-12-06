// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Manages chart-object properties in the right properties panel.</summary>
/// <remarks>This class provides properties and commands for interacting with chart object settings, such as line
/// color, line width, item name, and visibility. It is intended for use in Windows 10.0.19041 or later environments.
/// The view model exposes collections of available line colors and visibility options, and provides a command to save
/// changes to the selected chart object. Thread safety and reactive property change notifications are handled via the
/// base class and reactive extensions.</remarks>
[System.Diagnostics.DebuggerDisplay("RightPropertiesViewModel: {SaveConfiguration}")]
[SupportedOSPlatform("windows")]
public partial class RightPropertiesViewModel : RxObject
{
    /// <summary>The chart item that the save command updates, or null when no item is selected.</summary>
    [Reactive]
    private ChartObjects? _selectedSetting;

    /// <summary>The line width to save to the selected item.</summary>
    [Reactive]
    private double _lineWidth;

    /// <summary>The line color to save to the selected item. A null or empty value leaves its color unchanged.</summary>
    [Reactive]
    private string? _lineColor;

    /// <summary>The name to save to the selected item. A null or empty value leaves its name unchanged.</summary>
    [Reactive]
    private string? _itemName;

    /// <summary>The visibility to save, "Visible" or "Invisible". A null or empty value leaves the visibility unchanged.</summary>
    [Reactive]
    private string? _itemVisibility;

    /// <summary>Initializes a new instance of the <see cref="RightPropertiesViewModel"/> class.</summary>
    /// <remarks>The constructor populates the LineColors and Visibilities collections with predefined values
    /// and configures the SaveConfiguration command to apply changes to the selected setting. This ensures that the
    /// view model is ready for use immediately after instantiation.</remarks>
    public RightPropertiesViewModel()
    {
        LineColors =
        [
            System.Drawing.Color.Blue.Name,
            System.Drawing.Color.Red.Name,
            System.Drawing.Color.Orange.Name,
            System.Drawing.Color.Yellow.Name,
            System.Drawing.Color.Green.Name,
            System.Drawing.Color.Brown.Name,
            System.Drawing.Color.Violet.Name,
            System.Drawing.Color.Pink.Name,
            System.Drawing.Color.Gray.Name,
        ];

        Visibilities = ["Visible", "Invisible"];

        SaveConfiguration = ReactiveCommand.Create(() =>
        {
            if (SelectedSetting is null)
            {
                return;
            }

            ApplyIfSpecified(ItemName, value => SelectedSetting.ItemName = value);

            SelectedSetting.LineWidth = LineWidth;

            ApplyIfSpecified(LineColor, value => SelectedSetting.Color = value);
            ApplyIfSpecified(ItemVisibility, value => SelectedSetting.Visibility = value);
        });
    }

    /// <summary>Gets the command that copies the edited values to the selected chart item.</summary>
    /// <remarks>The command copies the line width, and also the name, color and visibility if they are not empty.
    /// It does nothing if no item is selected. It does not write the settings to storage.
    /// You can run it from a button or menu item.</remarks>
    public ReactiveCommand<Unit, Unit> SaveConfiguration { get; }

    /// <summary>Gets or sets the color names that a user can choose for a line.</summary>
    /// <remarks>The list starts with Blue, Red, Orange, Yellow, Green, Brown, Violet, Pink and Gray.
    /// Change the list to offer other colors.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<string> LineColors { get; set; }
#else
    public ReactiveList<string> LineColors { get; set; }
#endif

    /// <summary>Gets or sets the visibility options that a user can choose for a chart item.</summary>
    /// <remarks>The list starts with "Visible" and "Invisible". The collection is observable, so listeners are told when its items change.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<string> Visibilities { get; set; }
#else
    public ReactiveList<string> Visibilities { get; set; }
#endif

    /// <summary>Applies a text value when it has content.</summary>
    /// <param name="value">The text value.</param>
    /// <param name="apply">The update action.</param>
    private static void ApplyIfSpecified(string? value, Action<string> apply)
    {
        if (value is not { Length: > 0 })
        {
            return;
        }

        apply(value);
    }
}

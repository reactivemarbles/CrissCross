// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>The view model for the right properties panel, where the user edits the settings of a chart object.</summary>
/// <remarks>Use it in MAUI desktop applications to change the line color, line width, item name and visibility. It lists
/// the available line colors and visibility options, and has a command that applies the changes to the selected chart
/// object. The base class and reactive extensions handle property change notifications and thread safety.</remarks>
[System.Diagnostics.DebuggerDisplay("RightPropertiesViewModel: {SaveConfiguration}")]
public partial class RightPropertiesViewModel : RxObject
{
    /// <summary>Gets or sets the chart object settings being edited, or <see langword="null"/> when nothing is selected.</summary>
    [Reactive]
    private ChartObjects? _selectedSetting;

    /// <summary>Gets or sets the line width to apply to the selected chart object.</summary>
    [Reactive]
    private double _lineWidth;

    /// <summary>Gets or sets the line color name to apply. A null or empty value leaves the color unchanged.</summary>
    [Reactive]
    private string? _lineColor;

    /// <summary>Gets or sets the item name to apply. A null or empty value leaves the name unchanged.</summary>
    [Reactive]
    private string? _itemName;

    /// <summary>Gets or sets the visibility option to apply. A null or empty value leaves the visibility unchanged.</summary>
    [Reactive]
    private string? _itemVisibility;

    /// <summary>Initializes a new instance of the <see cref="RightPropertiesViewModel"/> class.</summary>
    /// <remarks>The constructor fills <see cref="LineColors"/> and <see cref="Visibilities"/> with fixed values. It also
    /// creates the <see cref="SaveConfiguration"/> command, which applies changes to the selected setting. The view model
    /// is ready to use as soon as it is created.</remarks>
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

    /// <summary>Gets the command that applies the edited values to the selected chart object.</summary>
    /// <remarks>Bind the command to a button or menu item. It always applies the line width. It applies the item name,
    /// color and visibility only when they are not empty. It does nothing when nothing is selected. It does not write the
    /// settings to storage.</remarks>
    public ReactiveCommand<Unit, Unit> SaveConfiguration { get; }

    /// <summary>Gets the names of the colors that the user can choose for a line.</summary>
    /// <remarks>The list starts with blue, red, orange, yellow, green, brown, violet, pink and gray. Change the collection
    /// to offer other colors.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<string> LineColors { get; }
#else
    public ReactiveList<string> LineColors { get; }
#endif

    /// <summary>Gets the visibility options that the user can choose for a chart object.</summary>
    /// <remarks>The list starts with "Visible" and "Invisible". The collection reports changes to its listeners.</remarks>
#if NET6_0_OR_GREATER
    public QuaternaryList<string> Visibilities { get; }
#else
    public ReactiveList<string> Visibilities { get; }
#endif

    /// <summary>Runs an update only when the text value is not null or empty.</summary>
    /// <param name="value">The text value to check and pass to the update.</param>
    /// <param name="apply">The action that stores the value.</param>
    private static void ApplyIfSpecified(string? value, Action<string> apply)
    {
        if (value is not { Length: > 0 })
        {
            return;
        }

        apply(value);
    }
}

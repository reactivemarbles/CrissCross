// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks color binding units and redundant storage writes.</summary>
public sealed class NotifyableColorTests
{
    /// <summary>Each binding component writes once and ignores its repeated value.</summary>
    /// <param name="component">The component to edit.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(nameof(NotifyableColor.A))]
    [Arguments(nameof(NotifyableColor.RGB_R))]
    [Arguments(nameof(NotifyableColor.RGB_G))]
    [Arguments(nameof(NotifyableColor.RGB_B))]
    [Arguments(nameof(NotifyableColor.HSV_H))]
    [Arguments(nameof(NotifyableColor.HSV_S))]
    [Arguments(nameof(NotifyableColor.HSV_V))]
    [Arguments(nameof(NotifyableColor.HSL_H))]
    [Arguments(nameof(NotifyableColor.HSL_S))]
    [Arguments(nameof(NotifyableColor.HSL_L))]
    public async Task ComponentEdit_UsesPickerUnitsAndSkipsRepeatedWrites(string component)
    {
        const double proposed = 60D;
        const double byteScale = byte.MaxValue;
        const double percentageScale = 100D;
        var storage = new ColorStorage();
        using var color = new NotifyableColor(storage);
        var before = Read(color, component);
        Write(color, component, proposed);
        var after = Read(color, component);
        Write(color, component, proposed);
        var normalized = component switch
        {
            nameof(NotifyableColor.A) => storage.ColorState.A,
            nameof(NotifyableColor.RGB_R) => storage.ColorState.RGB_R,
            nameof(NotifyableColor.RGB_G) => storage.ColorState.RGB_G,
            nameof(NotifyableColor.RGB_B) => storage.ColorState.RGB_B,
            nameof(NotifyableColor.HSV_H) => storage.ColorState.HSV_H,
            nameof(NotifyableColor.HSV_S) => storage.ColorState.HSV_S,
            nameof(NotifyableColor.HSV_V) => storage.ColorState.HSV_V,
            nameof(NotifyableColor.HSL_H) => storage.ColorState.HSL_H,
            nameof(NotifyableColor.HSL_S) => storage.ColorState.HSL_S,
            _ => storage.ColorState.HSL_L,
        };
        var expected = component switch
        {
            nameof(NotifyableColor.A) or nameof(NotifyableColor.RGB_R) or nameof(NotifyableColor.RGB_G) or nameof(NotifyableColor.RGB_B) => proposed / byteScale,
            nameof(NotifyableColor.HSV_H) or nameof(NotifyableColor.HSL_H) => proposed,
            _ => proposed / percentageScale,
        };

        await Assert.That(before).IsEqualTo(0D);
        await Assert.That(after).IsEqualTo(proposed);
        await Assert.That(normalized).IsEqualTo(expected);
        await Assert.That(storage.Writes).IsEqualTo(1);
    }

    /// <summary>External updates notify changed bindings and identical states remain silent.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task UpdateEverything_ReportsEveryChangedComponentOnce()
    {
        const double channel = 0.5D;
        const double hue = 120D;
        var storage = new ColorStorage();
        using var color = new NotifyableColor(storage);
        var changes = new List<string>();
        color.PropertyChanged += (_, args) => changes.Add(args.PropertyName ?? string.Empty);
        storage.ColorState = new(new(channel, channel, channel), channel, new(hue, channel, channel), new(hue, channel, channel));
        color.UpdateEverything(default);
        var firstChanges = changes.ToArray();
        color.UpdateEverything(storage.ColorState);

        await Assert.That(firstChanges).IsEquivalentTo(new[]
        {
            nameof(NotifyableColor.A), nameof(NotifyableColor.RGB_R), nameof(NotifyableColor.RGB_G), nameof(NotifyableColor.RGB_B),
            nameof(NotifyableColor.HSV_H), nameof(NotifyableColor.HSV_S), nameof(NotifyableColor.HSV_V),
            nameof(NotifyableColor.HSL_H), nameof(NotifyableColor.HSL_S), nameof(NotifyableColor.HSL_L),
        });
        await Assert.That(changes.Count).IsEqualTo(firstChanges.Length);
    }

    /// <summary>Reads a picker component through its public binding property.</summary>
    /// <param name="color">The binding model.</param>
    /// <param name="component">The component name.</param>
    /// <returns>The component in picker units.</returns>
    private static double Read(NotifyableColor color, string component) => component switch
    {
        nameof(NotifyableColor.A) => color.A,
        nameof(NotifyableColor.RGB_R) => color.RGB_R,
        nameof(NotifyableColor.RGB_G) => color.RGB_G,
        nameof(NotifyableColor.RGB_B) => color.RGB_B,
        nameof(NotifyableColor.HSV_H) => color.HSV_H,
        nameof(NotifyableColor.HSV_S) => color.HSV_S,
        nameof(NotifyableColor.HSV_V) => color.HSV_V,
        nameof(NotifyableColor.HSL_H) => color.HSL_H,
        nameof(NotifyableColor.HSL_S) => color.HSL_S,
        _ => color.HSL_L,
    };

    /// <summary>Edits a picker component through its public binding property.</summary>
    /// <param name="color">The binding model.</param>
    /// <param name="component">The component name.</param>
    /// <param name="value">The proposed picker value.</param>
    private static void Write(NotifyableColor color, string component, double value)
    {
        switch (component)
        {
            case nameof(NotifyableColor.A):
            {
                color.A = value;
                break;
            }

            case nameof(NotifyableColor.RGB_R):
            {
                color.RGB_R = value;
                break;
            }

            case nameof(NotifyableColor.RGB_G):
            {
                color.RGB_G = value;
                break;
            }

            case nameof(NotifyableColor.RGB_B):
            {
                color.RGB_B = value;
                break;
            }

            case nameof(NotifyableColor.HSV_H):
            {
                color.HSV_H = value;
                break;
            }

            case nameof(NotifyableColor.HSV_S):
            {
                color.HSV_S = value;
                break;
            }

            case nameof(NotifyableColor.HSV_V):
            {
                color.HSV_V = value;
                break;
            }

            case nameof(NotifyableColor.HSL_H):
            {
                color.HSL_H = value;
                break;
            }

            case nameof(NotifyableColor.HSL_S):
            {
                color.HSL_S = value;
                break;
            }

            default:
            {
                color.HSL_L = value;
                break;
            }
        }
    }

    /// <summary>Counts writes to the picker backing store.</summary>
    private sealed class ColorStorage : IColorStateStorage
    {
        /// <summary>Gets the number of component commits.</summary>
        public int Writes { get; private set; }

        /// <inheritdoc/>
        public ColorState ColorState
        {
            get;
            set
            {
                field = value;
                Writes++;
            }
        }
    }
}

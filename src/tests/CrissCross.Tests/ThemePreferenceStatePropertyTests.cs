// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks every combination of chosen theme, system theme and contrast support.</summary>
public sealed class ThemePreferenceStatePropertyTests
{
    /// <summary>Checks the effective theme is always one the app can show, and follows the choice when it can.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EffectiveChoice_IsAlwaysSupported()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Enum<ThemeChoice>(), Gen.Enum<ThemeChoice>(), Gen.Bool), static input =>
        {
            var (selected, system, contrast) = input;
            var state = new ThemePreferenceState(selected, system, contrast);
            ThemeChoice[] available = [.. state.AvailableChoices];
            var systemIsConcrete = system != ThemeChoice.System && Array.Exists(available, choice => choice == system);
            var followsSelection = selected != ThemeChoice.System && Array.Exists(available, choice => choice == selected);
            return state.EffectiveChoice != ThemeChoice.System
                && Array.Exists(available, choice => choice == state.EffectiveChoice)
                && state.SystemChoice == (systemIsConcrete ? system : ThemeChoice.Light)
                && state.EffectiveChoice == (followsSelection ? selected : state.SystemChoice)
                && state.SupportsChoice(selected) == Array.Exists(available, choice => choice == selected)
                && state.IsHighContrastEffective == (state.EffectiveChoice == ThemeChoice.HighContrast);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks alarm status and scaling, including values that are not finite.</summary>
public sealed class ProcessValueStatePropertyTests
{
    /// <summary>The largest ordinary value.</summary>
    private const int Largest = 20;

    /// <summary>The allowed rounding error.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Generates whole numbers close together, so that values often equal a limit, and extreme values.</summary>
    private static readonly Gen<double> Number = Gen.OneOf(
        Gen.Int[-Largest, Largest].Select(static number => (double)number),
        Gen.Int[-Largest, Largest].Select(static number => (double)number),
        Gen.OneOf(double.NaN, double.PositiveInfinity, double.NegativeInfinity, double.MaxValue, double.MinValue));

    /// <summary>Checks the status against the documented order: configuration, quality, low alarm, high alarm.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Status_FollowsTheLimits()
    {
        var inputs = Gen.Select(Number.Nullable(), Number, Number, Number.Nullable(), Number.Nullable(), Gen.Bool);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (value, minimum, maximum, low, high, good) = input;
            var state = new ProcessValueState("Flow", value, null, minimum, maximum, new ProcessValueOptions { LowAlarmLimit = low, HighAlarmLimit = high, IsGoodQuality = good });
            var configured = double.IsFinite(minimum) && double.IsFinite(maximum) && minimum < maximum
                && double.IsFinite(low ?? 0) && double.IsFinite(high ?? 0) && !(low >= high);
            var readable = good && double.IsFinite(value ?? double.NaN);
            var expected = (configured, readable, value <= low, value >= high) switch
            {
                (false, _, _, _) => ProcessValueStatus.InvalidConfiguration,
                (_, false, _, _) => ProcessValueStatus.BadQuality,
                (_, _, true, _) => ProcessValueStatus.LowAlarm,
                (_, _, _, true) => ProcessValueStatus.HighAlarm,
                _ => ProcessValueStatus.Normal,
            };
            return state.Status == expected && state.NormalizedValue is >= 0 and <= 1;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks scaling is exact at both ends and turns back into the value in between.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NormalizedValue_ScalesTheRange()
    {
        var inputs = Gen.Select(Gen.Int[-Largest, Largest], Gen.Int[-Largest, Largest], Gen.Int[1, Largest]);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (value, minimum, span) = input;
            var state = new ProcessValueState("Flow", value, null, minimum, minimum + span);
            return Math.Abs(minimum + (state.NormalizedValue * span) - Math.Clamp(value, minimum, minimum + span)) < Tolerance;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}

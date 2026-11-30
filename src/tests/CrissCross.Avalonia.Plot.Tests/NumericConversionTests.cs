// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Checks numeric operators, numeric and date conversions, and boundary handling for plots.</summary>
public sealed class NumericConversionTests
{
    /// <summary>Verifies all double operators, including nonfinite values.</summary>
    /// <param name="a">The first operand.</param>
    /// <param name="b">The second operand.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(0D, 0D)]
    [Arguments(2.5, -4D)]
    [Arguments(double.MaxValue, double.MaxValue)]
    [Arguments(double.PositiveInfinity, double.NegativeInfinity)]
    [Arguments(double.NaN, 1D)]
    public async Task DoubleOperators_PreserveArithmetic(double a, double b)
    {
        await Assert.That(BitConverter.DoubleToInt64Bits(NumericConversion.CreateAddFunction<double>()(a, b))).IsEqualTo(BitConverter.DoubleToInt64Bits(a + b));
        await Assert.That(BitConverter.DoubleToInt64Bits(NumericConversion.CreateMultFunction<double>()(a, b))).IsEqualTo(BitConverter.DoubleToInt64Bits(a * b));
        await Assert.That(BitConverter.DoubleToInt64Bits(NumericConversion.CreateSubtractFunction<double>()(a, b))).IsEqualTo(BitConverter.DoubleToInt64Bits(a - b));
        await Assert.That(NumericConversion.CreateLessThanOrEqualFunction<double>()(a, b)).IsEqualTo(a <= b);
    }

    /// <summary>Verifies byte operators retain unchecked wrapping rather than integer promotion.</summary>
    /// <param name="a">The first operand.</param>
    /// <param name="b">The second operand.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments((byte)0, (byte)0)]
    [Arguments((byte)1, (byte)2)]
    [Arguments(byte.MaxValue, (byte)1)]
    [Arguments((byte)16, (byte)16)]
    [Arguments((byte)0, byte.MaxValue)]
    public async Task ByteOperators_PreserveWrapping(byte a, byte b)
    {
        await Assert.That(NumericConversion.CreateAddFunction<byte>()(a, b)).IsEqualTo(unchecked((byte)(a + b)));
        await Assert.That(NumericConversion.CreateMultFunction<byte>()(a, b)).IsEqualTo(unchecked((byte)(a * b)));
        await Assert.That(NumericConversion.CreateSubtractFunction<byte>()(a, b)).IsEqualTo(unchecked((byte)(a - b)));
        await Assert.That(NumericConversion.CreateLessThanOrEqualFunction<byte>()(a, b)).IsEqualTo(a <= b);
    }

    /// <summary>Verifies integer operators preserve unchecked arithmetic, including overflow.</summary>
    /// <param name="a">The first operand.</param>
    /// <param name="b">The second operand.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(0, 0)]
    [Arguments(7, -3)]
    [Arguments(int.MaxValue, 1)]
    [Arguments(int.MinValue, 1)]
    [Arguments(int.MaxValue, int.MaxValue)]
    public async Task IntegerOperators_PreserveArithmetic(int a, int b)
    {
        await Assert.That(NumericConversion.CreateAddFunction<int>()(a, b)).IsEqualTo(unchecked(a + b));
        await Assert.That(NumericConversion.CreateMultFunction<int>()(a, b)).IsEqualTo(unchecked(a * b));
        await Assert.That(NumericConversion.CreateSubtractFunction<int>()(a, b)).IsEqualTo(unchecked(a - b));
        await Assert.That(NumericConversion.CreateLessThanOrEqualFunction<int>()(a, b)).IsEqualTo(a <= b);
    }

    /// <summary>Verifies single-precision operators preserve floating-point special values.</summary>
    /// <param name="a">The first operand.</param>
    /// <param name="b">The second operand.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(0F, -0F)]
    [Arguments(2.5F, -4F)]
    [Arguments(float.MaxValue, float.MaxValue)]
    [Arguments(float.PositiveInfinity, float.NegativeInfinity)]
    [Arguments(float.NaN, 1F)]
    public async Task FloatOperators_PreserveArithmetic(float a, float b)
    {
        await Assert.That(BitConverter.SingleToInt32Bits(NumericConversion.CreateAddFunction<float>()(a, b))).IsEqualTo(BitConverter.SingleToInt32Bits(a + b));
        await Assert.That(BitConverter.SingleToInt32Bits(NumericConversion.CreateMultFunction<float>()(a, b))).IsEqualTo(BitConverter.SingleToInt32Bits(a * b));
        await Assert.That(BitConverter.SingleToInt32Bits(NumericConversion.CreateSubtractFunction<float>()(a, b))).IsEqualTo(BitConverter.SingleToInt32Bits(a - b));
        await Assert.That(NumericConversion.CreateLessThanOrEqualFunction<float>()(a, b)).IsEqualTo(a <= b);
    }

    /// <summary>Verifies expression fallback arithmetic remains available for other numeric types.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task LongOperators_PreserveFallback()
    {
        const long Multiplier = 2;
        const long WrappedProduct = -2;
        await Assert.That(NumericConversion.CreateAddFunction<long>()(long.MaxValue, 1)).IsEqualTo(long.MinValue);
        await Assert.That(NumericConversion.CreateMultFunction<long>()(long.MaxValue, Multiplier)).IsEqualTo(WrappedProduct);
        await Assert.That(NumericConversion.CreateSubtractFunction<long>()(long.MinValue, 1)).IsEqualTo(long.MaxValue);
        await Assert.That(NumericConversion.CreateLessThanOrEqualFunction<long>()(-1, 0)).IsTrue();
    }

    /// <summary>Verifies decimal arithmetic uses its native operators without changing results.</summary>
    /// <param name="first">The first operand.</param>
    /// <param name="second">The second operand.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(0, 0)]
    [Arguments(3, -2)]
    [Arguments(7, 7)]
    public async Task DecimalOperators_PreserveArithmetic(int first, int second)
    {
        decimal a = first;
        decimal b = second;
        await Assert.That(NumericConversion.CreateAddFunction<decimal>()(a, b)).IsEqualTo(a + b);
        await Assert.That(NumericConversion.CreateMultFunction<decimal>()(a, b)).IsEqualTo(a * b);
        await Assert.That(NumericConversion.CreateSubtractFunction<decimal>()(a, b)).IsEqualTo(a - b);
        await Assert.That(NumericConversion.CreateLessThanOrEqualFunction<decimal>()(a, b)).IsEqualTo(a <= b);
    }

    /// <summary>Verifies nullable decimal operators preserve lifted arithmetic and comparison semantics.</summary>
    /// <param name="first">The first operand, or null.</param>
    /// <param name="second">The second operand, or null.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(null, null)]
    [Arguments(null, 1)]
    [Arguments(1, null)]
    [Arguments(0, 0)]
    [Arguments(3, -2)]
    [Arguments(-2, 3)]
    public async Task NullableDecimalOperators_PreserveLiftedSemantics(int? first, int? second)
    {
        decimal? a = first;
        decimal? b = second;
        await Assert.That(NumericConversion.CreateAddFunction<decimal?>()(a, b)).IsEqualTo(a + b);
        await Assert.That(NumericConversion.CreateMultFunction<decimal?>()(a, b)).IsEqualTo(a * b);
        await Assert.That(NumericConversion.CreateSubtractFunction<decimal?>()(a, b)).IsEqualTo(a - b);
        await Assert.That(NumericConversion.CreateLessThanOrEqualFunction<decimal?>()(a, b)).IsEqualTo(a <= b);
    }

    /// <summary>Verifies lifted decimal arithmetic still reports overflow when both operands are present.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task NullableDecimalOperators_OverflowIsChecked()
    {
        var add = NumericConversion.CreateAddFunction<decimal?>();
        var multiply = NumericConversion.CreateMultFunction<decimal?>();
        var subtract = NumericConversion.CreateSubtractFunction<decimal?>();
        await Assert.That(() => add(decimal.MaxValue, 1)).Throws<OverflowException>();
        await Assert.That(() => multiply(decimal.MaxValue, decimal.MaxValue)).Throws<OverflowException>();
        await Assert.That(() => subtract(decimal.MinValue, 1)).Throws<OverflowException>();
        await Assert.That(add(decimal.MaxValue, null)).IsNull();
        await Assert.That(multiply(null, decimal.MaxValue)).IsNull();
        await Assert.That(subtract(decimal.MinValue, null)).IsNull();
    }

    /// <summary>Verifies nullable double expressions still use lifted arithmetic.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task NullableOperators_PreserveLiftedSemantics()
    {
        await Assert.That(NumericConversion.CreateAddFunction<double?>()(null, 1)).IsNull();
        await Assert.That(NumericConversion.CreateMultFunction<double?>()(1, null)).IsNull();
        await Assert.That(NumericConversion.CreateSubtractFunction<double?>()(null, null)).IsNull();
        await Assert.That(NumericConversion.CreateLessThanOrEqualFunction<double?>()(null, 1)).IsFalse();
        await Assert.That(NumericConversion.CreateAddFunction<double?>()(1, 1)).IsEqualTo(1D + 1D);
    }

    /// <summary>Verifies unsupported operators fail explicitly and decimal overflow remains checked.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task OperatorFactories_PreserveUnsupportedAndOverflowErrors()
    {
        await Assert.That(static () => NumericConversion.CreateAddFunction<object>()).Throws<InvalidOperationException>();
        await Assert.That(static () => NumericConversion.CreateMultFunction<object>()).Throws<InvalidOperationException>();
        await Assert.That(static () => NumericConversion.CreateSubtractFunction<object>()).Throws<InvalidOperationException>();
        await Assert.That(static () => NumericConversion.CreateLessThanOrEqualFunction<object>()).Throws<InvalidOperationException>();
        var add = NumericConversion.CreateAddFunction<decimal>();
        var multiply = NumericConversion.CreateMultFunction<decimal>();
        var subtract = NumericConversion.CreateSubtractFunction<decimal>();
        await Assert.That(() => add(decimal.MaxValue, 1)).Throws<OverflowException>();
        await Assert.That(() => multiply(decimal.MaxValue, decimal.MaxValue)).Throws<OverflowException>();
        await Assert.That(() => subtract(decimal.MinValue, 1)).Throws<OverflowException>();
        await Assert.That(NumericConversion.CreateLessThanOrEqualFunction<decimal>()(1, 1)).IsTrue();
    }

    /// <summary>Verifies every primitive conversion and the IConvertible fallback.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task GenericConversions_SupportPrimitiveTypes()
    {
        await VerifyConversion(1D);
        await VerifyConversion(1F);
        await VerifyConversion(1);
        await VerifyConversion(1U);
        await VerifyConversion(1L);
        await VerifyConversion(1UL);
        await VerifyConversion((short)1);
        await VerifyConversion((ushort)1);
        await VerifyConversion(1M);
        await VerifyConversion((byte)1);
        await VerifyConversion((sbyte)1);
        var text = "1";
        await Assert.That(NumericConversion.GenericToDouble(ref text)).IsEqualTo(1D);
        await Assert.That(NumericConversion.DoubleToGeneric<string>(1)).IsEqualTo(text);
    }

    /// <summary>Verifies sequence conversions preserve order and matching coordinate lengths.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task SequenceConversions_PreserveOrderAndValidateLengths()
    {
        const int NegativeValue = -2;
        int[] values = [NegativeValue, 0, 1];
        var converted = NumericConversion.GenericToDoubleArray(values);
        var enumerable = NumericConversion.GenericToDoubleArray((IEnumerable<int>)values);
        var restored = converted.ToGenericArray<int>();
        var restoredAlias = converted.DoubleToGeneric<int>();
        var coordinates = NumericConversion.GenericToCoordinates(values, values);
        await Assert.That(converted.Length).IsEqualTo(values.Length);
        await Assert.That(enumerable.Length).IsEqualTo(values.Length);
        for (var i = 0; i < values.Length; i++)
        {
            await Assert.That(converted[i]).IsEqualTo((double)values[i]);
            await Assert.That(enumerable[i]).IsEqualTo(converted[i]);
            await Assert.That(restored[i]).IsEqualTo(values[i]);
            await Assert.That(restoredAlias[i]).IsEqualTo(values[i]);
            await Assert.That(coordinates[i].X).IsEqualTo(converted[i]);
            await Assert.That(coordinates[i].Y).IsEqualTo(converted[i]);
            await Assert.That(NumericConversion.GenericToDouble((IReadOnlyList<int>)values, i)).IsEqualTo(converted[i]);
        }

        var x = NegativeValue;
        var y = 1;
        var point = NumericConversion.GenericToCoordinates(ref x, ref y);
        await Assert.That(point.X).IsEqualTo((double)x);
        await Assert.That(point.Y).IsEqualTo((double)y);
        await Assert.That(NumericConversion.GenericToDoubleArray(Array.Empty<int>()).Length).IsEqualTo(0);
        await Assert.That(static () => NumericConversion.GenericToDoubleArray((IEnumerable<int>)null!)).Throws<ArgumentNullException>();
        await Assert.That(() => NumericConversion.GenericToCoordinates(values, Array.Empty<int>())).Throws<ArgumentException>();
    }

    /// <summary>Checks that primitive clamp overloads include both bounds and keep values within the range unchanged.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="expected">The input or nearest bound expected after clamping to the range from 1 to 3.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(0, 1)]
    [Arguments(1, 1)]
    [Arguments(2, 2)]
    [Arguments(3, 3)]
    [Arguments(4, 3)]
    public async Task ClampOverloads_PreserveInclusiveBounds(int value, int expected)
    {
        const int UpperBound = 3;
        await Assert.That(NumericConversion.Clamp((sbyte)value, (sbyte)1, (sbyte)UpperBound)).IsEqualTo((sbyte)expected);
        await Assert.That(NumericConversion.Clamp((byte)value, (byte)1, (byte)UpperBound)).IsEqualTo((byte)expected);
        await Assert.That(NumericConversion.Clamp((short)value, (short)1, (short)UpperBound)).IsEqualTo((short)expected);
        await Assert.That(NumericConversion.Clamp((ushort)value, (ushort)1, (ushort)UpperBound)).IsEqualTo((ushort)expected);
        await Assert.That(NumericConversion.Clamp(value, 1, UpperBound)).IsEqualTo(expected);
        await Assert.That(NumericConversion.Clamp((uint)value, 1, UpperBound)).IsEqualTo((uint)expected);
        await Assert.That(NumericConversion.Clamp((long)value, 1, UpperBound)).IsEqualTo((long)expected);
        await Assert.That(NumericConversion.Clamp((ulong)value, 1, UpperBound)).IsEqualTo((ulong)expected);
        await Assert.That(NumericConversion.Clamp((float)value, 1, UpperBound)).IsEqualTo((float)expected);
        await Assert.That(NumericConversion.Clamp((double)value, 1, UpperBound)).IsEqualTo((double)expected);
        await Assert.That(NumericConversion.Clamp((decimal)value, 1, UpperBound)).IsEqualTo((decimal)expected);
        await Assert.That(NumericConversion.Clamp<int>(value, 1, UpperBound)).IsEqualTo(expected);
    }

    /// <summary>Checks that finite-value predicates reject infinities and NaN at both floating-point precisions.</summary>
    /// <param name="value">The double to check alone, in a pair with zero, and after conversion to a float.</param>
    /// <param name="expected">Whether the original double is finite.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(0D, true)]
    [Arguments(double.MaxValue, true)]
    [Arguments(double.NaN, false)]
    [Arguments(double.PositiveInfinity, false)]
    [Arguments(double.NegativeInfinity, false)]
    public async Task RealNumbers_RejectNonfiniteValues(double value, bool expected)
    {
        await Assert.That(NumericConversion.IsReal(value)).IsEqualTo(expected);
        await Assert.That(NumericConversion.AreReal(value, 0)).IsEqualTo(expected);
        await Assert.That(NumericConversion.AreReal(0, value)).IsEqualTo(expected);
        await Assert.That(NumericConversion.IsReal((float)value)).IsEqualTo(expected && value <= float.MaxValue);
    }

    /// <summary>Checks that date conversions round-trip valid dates and clamp to years 100 through 9999.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Dates_PreserveBoundariesAndRoundTrip()
    {
        const int MinimumYear = 100;
        const int MaximumYear = 9999;
        var minimum = new DateTime(MinimumYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var date = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var maximum = new DateTime(MaximumYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var number = NumericConversion.ToNumber(date);
        await Assert.That(NumericConversion.ToDateTime(number)).IsEqualTo(date);
        await Assert.That(NumericConversion.ToDateTime(double.NegativeInfinity)).IsEqualTo(minimum);
        await Assert.That(NumericConversion.ToDateTime(double.PositiveInfinity)).IsEqualTo(maximum);
        await Assert.That(NumericConversion.ToNumber(DateTime.MinValue)).IsEqualTo(minimum.ToOADate());
        await Assert.That(NumericConversion.GenericToDouble(ref date)).IsEqualTo(number);
        await Assert.That(NumericConversion.DoubleToGeneric<DateTime>(number)).IsEqualTo(date);
    }

    /// <summary>Checks that stepping by one bit pattern in either direction can be reversed.</summary>
    /// <param name="value">The positive finite double from which to step.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(1D)]
    [Arguments(double.MaxValue)]
    public async Task LargeDoubleSteps_PreserveAdjacentRepresentations(double value)
    {
        var incremented = NumericConversion.IncrementLargeDouble(value);
        var decremented = NumericConversion.DecrementLargeDouble(value);
        await Assert.That(BitConverter.DoubleToInt64Bits(incremented)).IsEqualTo(BitConverter.DoubleToInt64Bits(value) + 1);
        await Assert.That(BitConverter.DoubleToInt64Bits(decremented)).IsEqualTo(BitConverter.DoubleToInt64Bits(value) - 1);
        await Assert.That(NumericConversion.DecrementLargeDouble(incremented)).IsEqualTo(value);
        await Assert.That(NumericConversion.IncrementLargeDouble(decremented)).IsEqualTo(value);
    }

    /// <summary>Verifies scalar conversion in both directions without changing the source value.</summary>
    /// <typeparam name="T">The source and destination scalar type.</typeparam>
    /// <param name="value">The representation of one in the scalar type.</param>
    /// <returns>A task that completes after the conversion checks.</returns>
    private static async Task VerifyConversion<T>(T value)
    {
        await Assert.That(NumericConversion.GenericToDouble(ref value)).IsEqualTo(1D);
        NumericConversion.DoubleToGeneric(1, out T restored);
        await Assert.That(restored).IsEqualTo(value);
        await Assert.That(NumericConversion.DoubleToGeneric<T>(1)).IsEqualTo(value);
    }
}

// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>
/// Converts values between generic types and <see cref="double"/>, which plots use for coordinates.
/// It also provides arithmetic functions for generic types, range limiting, finite number checks and date conversion.
/// </summary>
[SuppressMessage("RoslynCommonAnalyzers", "SST1704", Justification = "NumericConversion is a public API name and must remain for compatibility.")]
public static class NumericConversion
{
    /// <summary>Gets the method implementation options used by numeric conversion methods.</summary>
    internal const MethodImplOptions ImplOptions =
#if NETCOREAPP
        MethodImplOptions.AggressiveOptimization
        | MethodImplOptions.AggressiveInlining;
#else
        MethodImplOptions.AggressiveInlining;
#endif

    /// <summary>The earliest year supported by plot date conversions.</summary>
    private const int MinimumDateTimeYear = 100;

    /// <summary>The first year outside the supported plot date range.</summary>
    private const int MaximumDateTimeYear = 10_000;

    /// <summary>The earliest supported OLE Automation date coordinate.</summary>
    private const double MinimumOADate = -657_435;

    /// <summary>The latest supported OLE Automation date coordinate.</summary>
    private const double MaximumOADate = 2_958_466;

    /// <summary>The highest representable year used for date bounds.</summary>
    private const int MaximumPlotDateTimeYear = 9_999;

    /// <summary>Converts an array of values to a new <see cref="double"/> array.</summary>
    /// <typeparam name="T">The type of values in the array.</typeparam>
    /// <param name="values">The values to convert. Each value is converted as <see cref="GenericToDouble{T}(ref T)"/> describes.</param>
    /// <returns>A new array of the same length that holds the converted values.</returns>
    [MethodImpl(ImplOptions)]
    public static double[] GenericToDoubleArray<T>(T[] values)
    {
        var values2 = new double[values.Length];

        for (int i = 0; i < values.Length; i++)
        {
            values2[i] = GenericToDouble(values, i);
        }

        return values2;
    }

    /// <summary>Converts a sequence of values to a new <see cref="double"/> array.</summary>
    /// <typeparam name="T">The type of values in the sequence.</typeparam>
    /// <param name="values">The values to convert. The sequence is read once.</param>
    /// <returns>A new array that holds the converted values in order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    [MethodImpl(ImplOptions)]
    public static double[] GenericToDoubleArray<T>(IEnumerable<T> values)
    {
        ArgumentChecks.ThrowIfNull(values, nameof(values));

        List<double> converted = [];
        foreach (var value in values)
        {
            var item = value;
            converted.Add(GenericToDouble(ref item));
        }

        return converted.ToArray();
    }

    /// <summary>
    /// Converts one value to a <see cref="double"/>. A <see cref="DateTime"/> is converted with <see cref="ToNumber(DateTime)"/>.
    /// Other types are converted with <see cref="Convert"/>.
    /// </summary>
    /// <typeparam name="T">The type of value to convert.</typeparam>
    /// <param name="value">The value to convert. It is passed by reference and is not changed.</param>
    /// <returns>The converted value. A <see langword="null"/> reference converts to zero.</returns>
    /// <exception cref="InvalidCastException">The type cannot be converted to a <see cref="double"/>.</exception>
    /// <exception cref="FormatException">The value is text that is not a valid number.</exception>
    [MethodImpl(ImplOptions)]
    public static double GenericToDouble<T>(ref T value) => value switch
    {
        double vDouble => vDouble,
        float vSingle => Convert.ToDouble(vSingle),
        int vInt32 => Convert.ToDouble(vInt32),
        uint vUint32 => Convert.ToDouble(vUint32),
        long vInt64 => Convert.ToDouble(vInt64),
        ulong vUint64 => Convert.ToDouble(vUint64),
        short vInt16 => Convert.ToDouble(vInt16),
        ushort vUint16 => Convert.ToDouble(vUint16),
        decimal vDecimal => Convert.ToDouble(vDecimal),
        byte vByte => Convert.ToDouble(vByte),
        DateTime vDateTime => ToNumber(vDateTime),
        _ => Convert.ToDouble(value),
    };

    /// <summary>Converts the value at one position in a list to a <see cref="double"/>.</summary>
    /// <typeparam name="T">The type of value in the list.</typeparam>
    /// <param name="list">The list that holds the value.</param>
    /// <param name="i">The zero-based position of the value.</param>
    /// <returns>The converted value.</returns>
    [MethodImpl(ImplOptions)]
    public static double GenericToDouble<T>(IReadOnlyList<T> list, int i)
    {
        var v = list[i];
        return GenericToDouble(ref v);
    }

    /// <summary>Converts the value at one position in an array to a <see cref="double"/>.</summary>
    /// <typeparam name="T">The type of value in the array.</typeparam>
    /// <param name="array">The array that holds the value.</param>
    /// <param name="i">The zero-based position of the value.</param>
    /// <returns>The converted value.</returns>
    [MethodImpl(ImplOptions)]
    public static double GenericToDouble<T>(T[] array, int i)
    {
        var v = array[i];
        return GenericToDouble(ref v);
    }

    /// <summary>Converts a pair of values to one <see cref="Coordinates"/> point.</summary>
    /// <typeparam name="T1">The type of the x value.</typeparam>
    /// <typeparam name="T2">The type of the y value.</typeparam>
    /// <param name="x">The x value to convert.</param>
    /// <param name="y">The y value to convert.</param>
    /// <returns>The converted coordinates.</returns>
    [MethodImpl(ImplOptions)]
    public static Coordinates GenericToCoordinates<T1, T2>(ref T1 x, ref T2 y) => new(GenericToDouble(ref x), GenericToDouble(ref y));

    /// <summary>Pairs a sequence of x values with a sequence of y values to make points.</summary>
    /// <typeparam name="T1">The type of the x values.</typeparam>
    /// <typeparam name="T2">The type of the y values.</typeparam>
    /// <param name="xs">The x values to convert.</param>
    /// <param name="ys">The y values to convert.</param>
    /// <returns>A new array with one point for each pair, in order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="xs"/> or <paramref name="ys"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The sequences do not contain the same number of values.</exception>
    [MethodImpl(ImplOptions)]
    public static Coordinates[] GenericToCoordinates<T1, T2>(IEnumerable<T1> xs, IEnumerable<T2> ys)
    {
        var xs2 = GenericToDoubleArray(xs);
        var ys2 = GenericToDoubleArray(ys);
        if (xs2.Length != ys2.Length)
        {
            throw new ArgumentException($"{nameof(xs)} and {nameof(ys)} must have equal length");
        }

        var coordinates = new Coordinates[xs2.Length];
        for (int i = 0; i < coordinates.Length; i++)
        {
            coordinates[i] = new(xs2[i], ys2[i]);
        }

        return coordinates;
    }

    /// <summary>
    /// Converts a <see cref="double"/> to type <typeparamref name="T"/>. Integer types are rounded to the nearest whole number, with halves going to the even number.
    /// A <see cref="DateTime"/> result treats the value as an OLE Automation date, which counts days from 30 December 1899.
    /// </summary>
    /// <typeparam name="T">The type of value to create.</typeparam>
    /// <param name="value">The value to convert.</param>
    /// <param name="v">Receives the converted value.</param>
    /// <exception cref="OverflowException">The value is outside the range of the target type.</exception>
    /// <exception cref="InvalidCastException">The target type does not support conversion from a <see cref="double"/>.</exception>
    /// <exception cref="ArgumentException">The target is a <see cref="DateTime"/> and the value is not a valid OLE Automation date.</exception>
    [MethodImpl(ImplOptions)]
    public static void DoubleToGeneric<T>(double value, out T v) => v = Type.GetTypeCode(typeof(T)) switch
    {
            TypeCode.Double => (T)(object)value,
            TypeCode.Single => (T)(object)Convert.ToSingle(value),
            TypeCode.Int32 => (T)(object)Convert.ToInt32(value),
            TypeCode.UInt32 => (T)(object)Convert.ToUInt32(value),
            TypeCode.Int64 => (T)(object)Convert.ToInt64(value),
            TypeCode.UInt64 => (T)(object)Convert.ToUInt64(value),
            TypeCode.Int16 => (T)(object)Convert.ToInt16(value),
            TypeCode.UInt16 => (T)(object)Convert.ToUInt16(value),
            TypeCode.Decimal => (T)(object)Convert.ToDecimal(value),
            TypeCode.Byte => (T)(object)Convert.ToByte(value),
            TypeCode.DateTime => (T)(object)DateTime.FromOADate(value),
                _ => (T)Convert.ChangeType(value, typeof(T)),
            };

            /// <summary>Converts a <see cref="double"/> to type <typeparamref name="T"/> and returns the result.</summary>
    /// <typeparam name="T">The type of value to create.</typeparam>
    /// <param name="value">The value to convert.</param>
    /// <returns>The converted value.</returns>
    /// <exception cref="OverflowException">The value is outside the range of the target type.</exception>
    /// <exception cref="InvalidCastException">The target type does not support conversion from a <see cref="double"/>.</exception>
    /// <exception cref="ArgumentException">The target is a <see cref="DateTime"/> and the value is not a valid OLE Automation date.</exception>
    [SuppressMessage("RoslynCommonAnalyzers", "SST2307", Justification = "The caller selects the target type through the required generic type argument.")]
    [MethodImpl(ImplOptions)]
    public static T DoubleToGeneric<T>(double value)
    {
        DoubleToGeneric(value, out T converted);
        return converted;
    }

    /// <summary>Adds methods that convert a <see cref="double"/> array to an array of another type.</summary>
    /// <param name="input">The array to convert.</param>
    extension(double[] input)
    {
        /// <summary>Converts every value in the array to type <typeparamref name="T"/>.</summary>
        /// <typeparam name="T">The target element type.</typeparam>
        /// <returns>A new array of the same length that holds the converted values.</returns>
        /// <exception cref="OverflowException">A value is outside the range of the target type.</exception>
        /// <exception cref="InvalidCastException">The target type does not support conversion from a <see cref="double"/>.</exception>
        [SuppressMessage("RoslynCommonAnalyzers", "SST2307", Justification = "The caller selects the target type through the required generic type argument.")]
        public T[] DoubleToGeneric<T>()
        {
            var result = new T[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                DoubleToGeneric(input[i], out result[i]);
            }

            return result;
        }

        /// <summary>Creates an array of type <typeparamref name="T"/> from the array. It gives the same result as <c>DoubleToGeneric</c> on the array.</summary>
        /// <typeparam name="T">The target element type.</typeparam>
        /// <returns>A new array of the same length that holds the converted values.</returns>
        /// <exception cref="OverflowException">A value is outside the range of the target type.</exception>
        /// <exception cref="InvalidCastException">The target type does not support conversion from a <see cref="double"/>.</exception>
        [SuppressMessage("RoslynCommonAnalyzers", "SST2307", Justification = "The caller selects the target type through the required generic type argument.")]
        public T[] ToGenericArray<T>()
        {
            var result = new T[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                DoubleToGeneric(input[i], out result[i]);
            }

            return result;
        }
    }

    /// <summary>Adds two byte values.</summary>
    /// <param name="a">The first value.</param>
    /// <param name="b">The second value.</param>
    /// <returns>The sum as a byte. A sum above 255 wraps around, so only the lowest 8 bits are kept.</returns>
    public static byte AddBytes(byte a, byte b) => (byte)(a + b);

    /// <summary>Multiplies two byte values.</summary>
    /// <param name="a">The first value.</param>
    /// <param name="b">The second value.</param>
    /// <returns>The product as a byte. A product above 255 wraps around, so only the lowest 8 bits are kept.</returns>
    public static byte Multiply(byte a, byte b) => (byte)(a * b);

    /// <summary>Subtracts the second byte value from the first.</summary>
    /// <param name="a">The value to subtract from.</param>
    /// <param name="b">The value to subtract.</param>
    /// <returns>The difference as a byte. A result below zero wraps around from 255.</returns>
    public static byte SubtractBytes(byte a, byte b) => (byte)(a - b);

    /// <summary>Determines whether one byte is less than or equal to another.</summary>
    /// <param name="a">The first value.</param>
    /// <param name="b">The second value.</param>
    /// <returns><see langword="true"/> if <paramref name="a"/> is less than or equal to <paramref name="b"/>; otherwise <see langword="false"/>.</returns>
    public static bool LessThanOrEqualBytes(byte a, byte b) => a <= b;

    /// <summary>
    /// Creates a function that adds two values of type <typeparamref name="T"/>. <see cref="int"/> and <see cref="byte"/> results wrap around on overflow.
    /// Types without a built-in version are compiled from an expression at run time.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>A function that returns the sum of its two arguments.</returns>
    /// <exception cref="InvalidOperationException">The type has no addition operator.</exception>
    [SuppressMessage("RoslynCommonAnalyzers", "SST2307", Justification = "The caller selects the operator value type through the required generic type argument.")]
    public static Func<T, T, T> CreateAddFunction<T>()
    {
        if (typeof(T) == typeof(double))
        {
            return (Func<T, T, T>)(object)(Func<double, double, double>)(static (a, b) => a + b);
        }

        if (typeof(T) == typeof(float))
        {
            return (Func<T, T, T>)(object)(Func<float, float, float>)(static (a, b) => a + b);
        }

        if (typeof(T) == typeof(int))
        {
            return (Func<T, T, T>)(object)(Func<int, int, int>)(static (a, b) => unchecked(a + b));
        }

        if (typeof(T) == typeof(byte))
        {
            return (Func<T, T, T>)(object)(Func<byte, byte, byte>)AddBytes;
        }

        if (typeof(T) == typeof(decimal))
        {
            return (Func<T, T, T>)(object)(Func<decimal, decimal, decimal>)(static (a, b) => a + b);
        }

        if (typeof(T) == typeof(decimal?))
        {
            return (Func<T, T, T>)(object)(Func<decimal?, decimal?, decimal?>)(static (a, b) => a + b);
        }

        var paramA = Expression.Parameter(typeof(T), "a");
        var paramB = Expression.Parameter(typeof(T), "b");
        var body = Expression.Add(paramA, paramB);
        return Expression.Lambda<Func<T, T, T>>(body, paramA, paramB).Compile();
    }

    /// <summary>
    /// Creates a function that multiplies two values of type <typeparamref name="T"/>. <see cref="int"/> and <see cref="byte"/> results wrap around on overflow.
    /// Types without a built-in version are compiled from an expression at run time.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>A function that returns the product of its two arguments.</returns>
    /// <exception cref="InvalidOperationException">The type has no multiplication operator.</exception>
    [SuppressMessage("RoslynCommonAnalyzers", "SST2307", Justification = "The caller selects the operator value type through the required generic type argument.")]
    public static Func<T, T, T> CreateMultFunction<T>()
    {
        if (typeof(T) == typeof(double))
        {
            return (Func<T, T, T>)(object)(Func<double, double, double>)(static (a, b) => a * b);
        }

        if (typeof(T) == typeof(float))
        {
            return (Func<T, T, T>)(object)(Func<float, float, float>)(static (a, b) => a * b);
        }

        if (typeof(T) == typeof(int))
        {
            return (Func<T, T, T>)(object)(Func<int, int, int>)(static (a, b) => unchecked(a * b));
        }

        if (typeof(T) == typeof(byte))
        {
            return (Func<T, T, T>)(object)(Func<byte, byte, byte>)Multiply;
        }

        if (typeof(T) == typeof(decimal))
        {
            return (Func<T, T, T>)(object)(Func<decimal, decimal, decimal>)(static (a, b) => a * b);
        }

        if (typeof(T) == typeof(decimal?))
        {
            return (Func<T, T, T>)(object)(Func<decimal?, decimal?, decimal?>)(static (a, b) => a * b);
        }

        var paramA = Expression.Parameter(typeof(T), "a");
        var paramB = Expression.Parameter(typeof(T), "b");
        var body = Expression.Multiply(paramA, paramB);
        return Expression.Lambda<Func<T, T, T>>(body, paramA, paramB).Compile();
    }

    /// <summary>
    /// Creates a function that subtracts one value of type <typeparamref name="T"/> from another. <see cref="int"/> and <see cref="byte"/> results wrap around on overflow.
    /// Types without a built-in version are compiled from an expression at run time.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>A function that returns its first argument minus its second argument.</returns>
    /// <exception cref="InvalidOperationException">The type has no subtraction operator.</exception>
    [SuppressMessage("RoslynCommonAnalyzers", "SST2307", Justification = "The caller selects the operator value type through the required generic type argument.")]
    public static Func<T, T, T> CreateSubtractFunction<T>()
    {
        if (typeof(T) == typeof(double))
        {
            return (Func<T, T, T>)(object)(Func<double, double, double>)(static (a, b) => a - b);
        }

        if (typeof(T) == typeof(float))
        {
            return (Func<T, T, T>)(object)(Func<float, float, float>)(static (a, b) => a - b);
        }

        if (typeof(T) == typeof(int))
        {
            return (Func<T, T, T>)(object)(Func<int, int, int>)(static (a, b) => unchecked(a - b));
        }

        if (typeof(T) == typeof(byte))
        {
            return (Func<T, T, T>)(object)(Func<byte, byte, byte>)SubtractBytes;
        }

        if (typeof(T) == typeof(decimal))
        {
            return (Func<T, T, T>)(object)(Func<decimal, decimal, decimal>)(static (a, b) => a - b);
        }

        if (typeof(T) == typeof(decimal?))
        {
            return (Func<T, T, T>)(object)(Func<decimal?, decimal?, decimal?>)(static (a, b) => a - b);
        }

        var paramA = Expression.Parameter(typeof(T), "a");
        var paramB = Expression.Parameter(typeof(T), "b");
        var body = Expression.Subtract(paramA, paramB);
        return Expression.Lambda<Func<T, T, T>>(body, paramA, paramB).Compile();
    }

    /// <summary>Creates a function that compares two values of type <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>A function that returns <see langword="true"/> when its first argument is less than or equal to its second.</returns>
    /// <exception cref="InvalidOperationException">The type has no less than or equal operator.</exception>
    [SuppressMessage("RoslynCommonAnalyzers", "SST2307", Justification = "The caller selects the operator value type through the required generic type argument.")]
    public static Func<T, T, bool> CreateLessThanOrEqualFunction<T>()
    {
        if (typeof(T) == typeof(double))
        {
            return (Func<T, T, bool>)(object)(Func<double, double, bool>)(static (a, b) => a <= b);
        }

        if (typeof(T) == typeof(float))
        {
            return (Func<T, T, bool>)(object)(Func<float, float, bool>)(static (a, b) => a <= b);
        }

        if (typeof(T) == typeof(int))
        {
            return (Func<T, T, bool>)(object)(Func<int, int, bool>)(static (a, b) => a <= b);
        }

        if (typeof(T) == typeof(byte))
        {
            return (Func<T, T, bool>)(object)(Func<byte, byte, bool>)LessThanOrEqualBytes;
        }

        if (typeof(T) == typeof(decimal))
        {
            return (Func<T, T, bool>)(object)(Func<decimal, decimal, bool>)(static (a, b) => a <= b);
        }

        if (typeof(T) == typeof(decimal?))
        {
            return (Func<T, T, bool>)(object)(Func<decimal?, decimal?, bool>)(static (a, b) => a <= b);
        }

        var paramA = Expression.Parameter(typeof(T), "a");
        var paramB = Expression.Parameter(typeof(T), "b");
        var body = Expression.LessThanOrEqual(paramA, paramB);
        return Expression.Lambda<Func<T, T, bool>>(body, paramA, paramB).Compile();
    }

    /// <summary>
    /// Limits a comparable value to a range. To clamp a value is to replace it with the nearest end of the range when it is outside.
    /// This method works on .NET versions that do not have <c>Math.Clamp</c>. Overloads for common number types run faster.
    /// </summary>
    /// <typeparam name="T">The comparable value type.</typeparam>
    /// <param name="input">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum. The method does not check that it is at least <paramref name="min"/>.</param>
    /// <returns><paramref name="min"/> if the value is below it, <paramref name="max"/> if the value is above it, otherwise the value.</returns>
    public static T Clamp<T>(T input, T min, T max)
        where T : IComparable
    {
        if (input.CompareTo(min) < 0)
        {
            return min;
        }

        return input.CompareTo(max) > 0 ? max : input;
    }

    /// <summary>Restricts a signed byte to an inclusive range.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum.</param>
    /// <returns>The clamped value.</returns>
    [MethodImpl(ImplOptions)]
    public static sbyte Clamp(sbyte value, sbyte min, sbyte max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    /// <summary>Restricts a byte to an inclusive range.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum.</param>
    /// <returns>The clamped value.</returns>
    [MethodImpl(ImplOptions)]
    public static byte Clamp(byte value, byte min, byte max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    /// <summary>Restricts a 16-bit signed integer to an inclusive range.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum.</param>
    /// <returns>The clamped value.</returns>
    [MethodImpl(ImplOptions)]
    public static short Clamp(short value, short min, short max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    /// <summary>Restricts a 16-bit unsigned integer to an inclusive range.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum.</param>
    /// <returns>The clamped value.</returns>
    [MethodImpl(ImplOptions)]
    public static ushort Clamp(ushort value, ushort min, ushort max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    /// <summary>Restricts a 32-bit signed integer to an inclusive range.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum.</param>
    /// <returns>The clamped value.</returns>
    [MethodImpl(ImplOptions)]
    public static int Clamp(int value, int min, int max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    /// <summary>Restricts a 32-bit unsigned integer to an inclusive range.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum.</param>
    /// <returns>The clamped value.</returns>
    [MethodImpl(ImplOptions)]
    public static uint Clamp(uint value, uint min, uint max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    /// <summary>Restricts a 64-bit signed integer to an inclusive range.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum.</param>
    /// <returns>The clamped value.</returns>
    [MethodImpl(ImplOptions)]
    public static long Clamp(long value, long min, long max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    /// <summary>Restricts a 64-bit unsigned integer to an inclusive range.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum.</param>
    /// <returns>The clamped value.</returns>
    [MethodImpl(ImplOptions)]
    public static ulong Clamp(ulong value, ulong min, ulong max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    /// <summary>Restricts a single-precision value to an inclusive range.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum.</param>
    /// <returns>The clamped value.</returns>
    [MethodImpl(ImplOptions)]
    public static float Clamp(float value, float min, float max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    /// <summary>Restricts a double-precision value to an inclusive range.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum.</param>
    /// <returns>The clamped value.</returns>
    [MethodImpl(ImplOptions)]
    public static double Clamp(double value, double min, double max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    /// <summary>Restricts a decimal value to an inclusive range.</summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The inclusive minimum.</param>
    /// <param name="max">The inclusive maximum.</param>
    /// <returns>The clamped value.</returns>
    [MethodImpl(ImplOptions)]
    public static decimal Clamp(decimal value, decimal min, decimal max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    /// <summary>Determines whether both values are finite real numbers.</summary>
    /// <param name="x">The first value.</param>
    /// <param name="y">The second value.</param>
    /// <returns><see langword="true"/> if both values are finite; otherwise <see langword="false"/>.</returns>
    public static bool AreReal(double x, double y)
    {
        // implemented here because older versions of .NET do not support double.IsReal()
        return IsReal(x) && IsReal(y);
    }

    /// <summary>Determines whether a double-precision value is finite.</summary>
    /// <param name="x">The value to inspect.</param>
    /// <returns><see langword="true"/> if the value is finite; otherwise <see langword="false"/>.</returns>
    public static bool IsReal(double x)
    {
        // implemented here because older versions of .NET do not support double.IsReal()
        return !double.IsNaN(x) && !double.IsInfinity(x);
    }

    /// <summary>Determines whether a single-precision value is finite.</summary>
    /// <param name="x">The value to inspect.</param>
    /// <returns><see langword="true"/> if the value is finite; otherwise <see langword="false"/>.</returns>
    public static bool IsReal(float x)
    {
        // implemented here because older versions of .NET do not support double.IsReal()
        return !float.IsNaN(x) && !float.IsInfinity(x);
    }

    /// <summary>Converts a plot coordinate to a date and time. The coordinate is an OLE Automation date, which counts days from 30 December 1899.</summary>
    /// <param name="value">The coordinate to convert.</param>
    /// <returns>
    /// The date and time. A value of -657435 or less returns 1 January of year 100. A value of 2958466 or more returns 1 January 9999.
    /// </returns>
    /// <exception cref="ArgumentException">The value is not a number (NaN).</exception>
    /// <remarks>
    /// Converting between doubles and OLE Automation dates has limitations, including a restricted range.
    /// Keeping this conversion centralized allows its implementation to change without updating every call site.
    /// </remarks>
    [SuppressMessage("RoslynCommonAnalyzers", "SST2016", Justification = "DateTime is part of the public API and conversion behavior must remain compatible.")]
    public static DateTime ToDateTime(double value)
    {
        if (value <= MinimumOADate)
        {
            return new(MinimumDateTimeYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        }

        return value >= MaximumOADate
            ? new(9_999, 1, 1, 0, 0, 0, DateTimeKind.Unspecified)
            : DateTime.FromOADate(value);
    }

    /// <summary>Converts a DateTime into a number that can be plotted on a numeric axis.</summary>
    /// <param name="value">The date and time to convert.</param>
    /// <returns>The OLE Automation date, which counts days from 30 December 1899. Dates before year 100 are returned as 1 January of year 100.</returns>
    [SuppressMessage("RoslynCommonAnalyzers", "SST2016", Justification = "DateTime is part of the public API and conversion behavior must remain compatible.")]
    public static double ToNumber(DateTime value)
    {
        if (value.Year < MinimumDateTimeYear)
        {
            return new DateTime(MinimumDateTimeYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToOADate();
        }

        return value.Year >= MaximumDateTimeYear
            ? new DateTime(MaximumDateTimeYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToOADate()
            : value.ToOADate();
    }

    /// <summary>Adds one to the 64-bit pattern of a <see cref="double"/>. This moves to the neighbouring value that is further from zero.</summary>
    /// <param name="value">The starting value.</param>
    /// <returns>The next larger value for a positive input. The next smaller value for a negative input.</returns>
    public static double IncrementLargeDouble(double value)
    {
        var bits = BitConverter.DoubleToInt64Bits(value);
        return BitConverter.Int64BitsToDouble(bits + 1);
    }

    /// <summary>Subtracts one from the 64-bit pattern of a <see cref="double"/>. For a value other than zero, this moves to the neighbouring value that is closer to zero.</summary>
    /// <param name="value">The starting value.</param>
    /// <returns>The next smaller value for a positive input. The next larger value for a negative input. Positive zero returns NaN.</returns>
    public static double DecrementLargeDouble(double value)
    {
        var bits = BitConverter.DoubleToInt64Bits(value);
        return BitConverter.Int64BitsToDouble(bits - 1);
    }
}

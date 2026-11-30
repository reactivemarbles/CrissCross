// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>
/// Compares numbers, coordinates and rooted vectors so that sorted data can be searched. Points and vectors are ordered by their horizontal (X) value only.
/// </summary>
public sealed class BinarySearchComparer : IComparer<Coordinates>, IComparer<double>, IComparer<RootedCoordinateVector>, IComparer<RootedPixelVector>, IComparer
{
    /// <summary>The single shared comparer. It is safe to use from several threads.</summary>
    public static readonly BinarySearchComparer Instance = new();

    /// <summary>Initializes a new instance of the <see cref="BinarySearchComparer"/> class.</summary>
    private BinarySearchComparer() { }

    /// <summary>Gets the default comparer for the specified type.</summary>
    /// <typeparam name="T">The type compared by the returned comparer.</typeparam>
    /// <returns>
    /// The standard .NET comparer for primitive types, <see cref="Instance"/> for the types it supports, or the standard comparer for types that implement <see cref="IComparable{T}"/>.
    /// </returns>
    /// <exception cref="TypeInitializationException"><typeparamref name="T"/> is not a supported type.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "StyleSharp",
        "SST2307",
        Justification = "A comparer factory has no value parameter from which the type argument could be inferred.")]
    public static IComparer<T> GetComparer<T>() => GenericComparer<T>.Default;

    /// <summary>Compares two coordinates by their horizontal (X) values.</summary>
    /// <param name="x">The first coordinate.</param>
    /// <param name="y">The second coordinate.</param>
    /// <returns>A negative number if <paramref name="x"/> comes first, zero if the X values are equal, or a positive number if <paramref name="y"/> comes first.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Compare(Coordinates x, Coordinates y) => x.X.CompareTo(y.X);

    /// <summary>Compares two numeric values.</summary>
    /// <param name="x">The first value.</param>
    /// <param name="y">The second value.</param>
    /// <returns>A negative number if <paramref name="x"/> is smaller, zero if the values are equal, or a positive number if <paramref name="x"/> is larger.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Compare(double x, double y) => x.CompareTo(y);

    /// <summary>Compares two rooted pixel vectors by the horizontal (X) value of their root points.</summary>
    /// <param name="x">The first vector.</param>
    /// <param name="y">The second vector.</param>
    /// <returns>A negative number if <paramref name="x"/> comes first, zero if the X values are equal, or a positive number if <paramref name="y"/> comes first.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Compare(RootedPixelVector x, RootedPixelVector y) => x.Point.X.CompareTo(y.Point.X);

    /// <summary>Compares two rooted coordinate vectors by the horizontal (X) value of their root points.</summary>
    /// <param name="x">The first vector.</param>
    /// <param name="y">The second vector.</param>
    /// <returns>A negative number if <paramref name="x"/> comes first, zero if the X values are equal, or a positive number if <paramref name="y"/> comes first.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Compare(RootedCoordinateVector x, RootedCoordinateVector y) => x.Point.X.CompareTo(y.Point.X);

    /// <summary>Compares two objects. Apart from the same object or null values, both must be <see cref="Coordinates"/>, which are ordered by X value.</summary>
    /// <param name="x">The first object. <see langword="null"/> sorts before any other object.</param>
    /// <param name="y">The second object. <see langword="null"/> sorts before any other object.</param>
    /// <returns>A negative number if <paramref name="x"/> comes first, zero if the two are equal in order, or a positive number if <paramref name="y"/> comes first.</returns>
    /// <exception cref="ArgumentException">The objects are different, neither is <see langword="null"/>, and they are not both <see cref="Coordinates"/>.</exception>
    public int Compare(object? x, object? y)
    {
        if (x == y)
        {
            return 0;
        }

        if (x is null)
        {
            return -1;
        }

        if (y is null)
        {
            return 1;
        }

        if (x is Coordinates a
            && y is Coordinates b)
        {
            return Compare(a, b);
        }

        throw new ArgumentException(string.Empty, nameof(x));
    }
}

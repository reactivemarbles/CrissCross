// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Generic helper used to provide <see cref="IComparer{T}"/> on supported types.</summary>
/// <typeparam name="T"><inheritdoc cref="Default" path="/remarks"/></typeparam>
public static class GenericComparer<T>
{
    /// <summary>An appropriate <see cref="IComparer{T}"/> for this type.</summary> 
    /// <remarks>
    /// If the type is supported, this will be either <see cref="BinarySearchComparer.Instance"/> or <see cref="Comparer{T}.Default"/>
    /// <br/> If the type is unsupported, throws <see cref="TypeInitializationException"/>
    /// <para/> Supported Types :
    /// <br/> - All primitive types
    /// <br/> - Types comparable via <see cref="BinarySearchComparer.Instance"/>
    /// <br/> - Types that implement <see cref="IComparable{T}"/>
    /// </remarks>
    public static readonly IComparer<T> Default = GetComparer();

    /// <summary>Creates the comparer supported for <typeparamref name="T"/>.</summary>
    /// <returns>The comparer for the generic type.</returns>
    /// <exception cref="ArgumentException">An argument is not valid.</exception>
    private static IComparer<T> GetComparer()
    {
        if (typeof(T).IsPrimitive)
        {
            return Comparer<T>.Default;
        }

        if (BinarySearchComparer.Instance is IComparer<T> custom)
        {
            return custom;
        }

        if (typeof(IComparable<T>).IsAssignableFrom(typeof(T)))
        {
            return Comparer<T>.Default;
        }

        throw new ArgumentException($"{typeof(T)} is not supported. Must be a primitive type, handled by BinarySearchComparer, or implemenent IComparable<{typeof(T).Name}>.");
    }
}

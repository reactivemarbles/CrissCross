// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Creates typed delegates for methods and property accessors found through reflection.</summary>
internal static class DelegateHelper
{
    /// <summary>The default search flags for public static and instance members.</summary>
    private const BindingFlags DefaultLookup = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;

    /// <summary>Binds a delegate to a reflected method without supplying a target instance.</summary>
    /// <typeparam name="T">The delegate type that matches the method signature.</typeparam>
    /// <param name="method">The reflected method to bind.</param>
    /// <returns>The delegate. An open instance delegate receives its instance at call time.</returns>
    internal static T CreateDelegate<T>(MethodInfo method)
        where T : Delegate => (T)Delegate.CreateDelegate(typeof(T), method);

    /// <summary>Creates a delegate from a reflected instance method and target.</summary>
    /// <typeparam name="T">The delegate type that matches the bound signature.</typeparam>
    /// <param name="firstArgument">The instance or first argument bound into the delegate.</param>
    /// <param name="method">The reflected method to bind.</param>
    /// <returns>The delegate with the first argument bound.</returns>
    internal static T CreateDelegate<T>(object firstArgument, MethodInfo method)
        where T : Delegate => (T)Delegate.CreateDelegate(typeof(T), firstArgument, method);

    /// <summary>Creates a delegate from a target type and method name.</summary>
    /// <typeparam name="T">The delegate type that matches the method.</typeparam>
    /// <param name="target">The type on which to find the named method.</param>
    /// <param name="method">The method name to bind.</param>
    /// <param name="bindingAttr">Custom flags for reflection. The default uses the runtime's delegate lookup.</param>
    /// <returns>The bound delegate, or null if a custom lookup cannot find the method.</returns>
    internal static T CreateDelegate<T>(Type target, string method, BindingFlags bindingAttr = DefaultLookup)
        where T : Delegate
    {
        if (bindingAttr != DefaultLookup)
        {
            var methodInfo = target.GetMethod(method, bindingAttr);
            return methodInfo is not null ? CreateDelegate<T>(methodInfo) : null!;
        }

        return (T)Delegate.CreateDelegate(typeof(T), target, method);
    }

    /// <summary>Creates a delegate from a target instance and method name.</summary>
    /// <typeparam name="T">The delegate type that matches the bound method.</typeparam>
    /// <param name="target">The instance on which the delegate calls the method.</param>
    /// <param name="method">The method name to bind on the instance's type.</param>
    /// <param name="bindingAttr">Custom flags for reflection. The default uses the runtime's delegate lookup.</param>
    /// <returns>The bound delegate, or null if a custom lookup cannot find the method.</returns>
    internal static T CreateDelegate<T>(object target, string method, BindingFlags bindingAttr = DefaultLookup)
        where T : Delegate
    {
        if (bindingAttr != DefaultLookup)
        {
            var methodInfo = target.GetType().GetMethod(method, bindingAttr);
            return methodInfo is not null ? CreateDelegate<T>(target, methodInfo) : null!;
        }

        return (T)Delegate.CreateDelegate(typeof(T), target, method);
    }

    /// <summary>Creates an open delegate that reads a property from the supplied instance.</summary>
    /// <typeparam name="TType">The instance type that owns the property.</typeparam>
    /// <typeparam name="TProperty">The property value type.</typeparam>
    /// <param name="name">The name of the property to read.</param>
    /// <param name="bindingAttr">The flags used to find the property.</param>
    /// <param name="nonPublic"><c>true</c> to allow a non-public getter on a matching property; otherwise, <c>false</c>.</param>
    /// <returns>The getter delegate, or null if the property or an allowed getter is missing.</returns>
    internal static Func<TType, TProperty> CreatePropertyGetter<TType, TProperty>(
        string name,
        BindingFlags bindingAttr = DefaultLookup,
        bool nonPublic = false)
    {
        var property = typeof(TType).GetProperty(name, bindingAttr);
        if (property is not null)
        {
            var getMethod = property.GetGetMethod(nonPublic);
            if (getMethod is not null)
            {
                return CreateDelegate<Func<TType, TProperty>>(getMethod);
            }
        }

        return null!;
    }

    /// <summary>Creates an open delegate that writes a property on the supplied instance.</summary>
    /// <typeparam name="TType">The instance type that owns the property.</typeparam>
    /// <typeparam name="TProperty">The property value type.</typeparam>
    /// <param name="name">The name of the property to write.</param>
    /// <param name="bindingAttr">The flags used to find the property.</param>
    /// <param name="nonPublic"><c>true</c> to allow a non-public setter on a matching property; otherwise, <c>false</c>.</param>
    /// <returns>The setter delegate, or null if the property or an allowed setter is missing.</returns>
    internal static Action<TType, TProperty> CreatePropertySetter<TType, TProperty>(
        string name,
        BindingFlags bindingAttr = DefaultLookup,
        bool nonPublic = false)
    {
        var property = typeof(TType).GetProperty(name, bindingAttr);
        if (property is not null)
        {
            var setMethod = property.GetSetMethod(nonPublic);
            if (setMethod is not null)
            {
                return CreateDelegate<Action<TType, TProperty>>(setMethod);
            }
        }

        return null!;
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Configuration;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <summary>Configures which properties to save, how to identify the object and when to save settings for one type.</summary>
/// <typeparam name="T">The type of object to track.</typeparam>
/// <remarks>Changes made through this typed wrapper update the underlying configuration.</remarks>
/// <seealso cref="ITrackingConfiguration" />
#if CRISSCROSS_WINUI
[System.Diagnostics.DebuggerDisplay("TrackingConfiguration: {Tracker}")]
[RequiresUnreferencedCode("Settings tracking reads the members of a type by reflection when no accessor was generated for it.")]
[RequiresDynamicCode("Settings tracking compiles event handlers when no accessor was generated for a type.")]
#else
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public sealed class TrackingConfiguration<T> : ITrackingConfiguration
{
    /// <summary>The underlying configuration that stores the tracking options.</summary>
    private readonly TrackingConfiguration _inner;

    /// <summary>Initializes a new instance of the <see cref="TrackingConfiguration{T}"/> class.</summary>
    /// <param name="inner">The underlying configuration to wrap.</param>
    internal TrackingConfiguration(TrackingConfiguration inner) => _inner = inner;

    /// <inheritdoc/>
    public Tracker? Tracker => _inner.Tracker;

    /// <inheritdoc/>
    public List<Trigger> PersistTriggers => _inner.PersistTriggers;

    /// <inheritdoc/>
    public Trigger? StopTrackingTrigger
    {
        get => _inner.StopTrackingTrigger;
        set => _inner.StopTrackingTrigger = value;
    }

    /// <inheritdoc/>
    public Type? TargetType => _inner.TargetType;

    /// <inheritdoc/>
    public Dictionary<string, TrackedPropertyInfo> TrackedProperties => _inner.TrackedProperties;

#if !CRISSCROSS_WINUI
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

#endif
    /// <summary>Restores the object's saved settings and starts listening for tracking events.</summary>
    /// <param name="target">The target object to track.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Track(T target) => _inner.Tracker?.Track(target!, _inner);

    /// <summary>Registers an action to run before restoring a stored property value.</summary>
    /// <param name="action">Receives the tracked object and the property name and value being restored.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> WhenApplyingProperty(Action<T, PropertyOperationData> action)
    {
        _ = _inner.WhenApplyingProperty((obj, prop) => action((T)obj, prop));
        return this;
    }

    /// <summary>Registers an action to run after applying stored settings or defaults.</summary>
    /// <param name="action">Receives the tracked object after its settings are applied.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> WhenAppliedState(Action<T> action)
    {
        _ = _inner.WhenAppliedState(obj => action((T)obj));
        return this;
    }

    /// <summary>Registers an action to run before saving a property value.</summary>
    /// <param name="action">Receives the tracked object and the property name and value being saved.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> WhenPersistingProperty(Action<T, PropertyOperationData> action)
    {
        _ = _inner.WhenPersistingProperty((obj, prop) => action((T)obj, prop));
        return this;
    }

    /// <summary>Registers an action to run after saving a tracked object's settings.</summary>
    /// <param name="action">Receives the tracked object after its settings are saved.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> WhenPersisted(Action<T> action)
    {
        _ = _inner.WhenPersisted(obj => action((T)obj));
        return this;
    }

    /// <summary>Sets the function that identifies a tracked object. The storage key also includes its type.</summary>
    /// <param name="idFunc">Returns the instance identifier for a tracked object.</param>
    /// <returns>This configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TrackingConfiguration<T> Id(Func<T, string> idFunc) => Id(idFunc, null, true);

    /// <summary>Sets the instance identifier and namespace. The storage key also includes the object's type.</summary>
    /// <param name="idFunc">Returns the instance identifier for a tracked object.</param>
    /// <param name="namespace">Distinguishes objects in different contexts. Pass null to omit it.</param>
    /// <returns>This configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TrackingConfiguration<T> Id(Func<T, string> idFunc, object? @namespace) => Id(idFunc, @namespace, true);

    /// <summary>Configures how to build the storage key for a tracked object.</summary>
    /// <param name="idFunc">Returns the instance identifier for a tracked object.</param>
    /// <param name="namespace">Distinguishes objects in different contexts. Pass null to omit it.</param>
    /// <param name="includeType">Whether to prefix the key with the object's runtime type.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> Id(Func<T, string> idFunc, object? @namespace, bool includeType)
    {
        _ = _inner.Id(t => idFunc((T)t), @namespace, includeType);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.Id(Func<object, string> idFunc)
    {
        _ = _inner.Id(idFunc);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.Id(Func<object, string> idFunc, object? @namespace)
    {
        _ = _inner.Id(idFunc, @namespace);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.Id(Func<object, string> idFunc, object? @namespace, bool includeType)
    {
        _ = _inner.Id(idFunc, @namespace, includeType);
        return this;
    }

    /// <summary>Sets the condition an object must meet before the tracker saves its settings.</summary>
    /// <param name="canPersistFunc">Returns true if the tracker should save the supplied object's settings.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> CanPersist(Func<T, bool> canPersistFunc)
    {
        _ = _inner.CanPersist(t => canPersistFunc((T)t));
        return this;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ITrackingConfiguration CanPersist(Func<object, bool> canPersistFunc) => _inner.CanPersist(canPersistFunc);

    /// <summary>Saves settings when the tracked object raises any of the named events.</summary>
    /// <param name="eventNames">Functions that return the event names. Each receives the default value for <typeparamref name="T"/>.</param>
    /// <returns>This configuration.</returns>
    /// <example>For a window, use <c>w =&gt; nameof(w.LocationChanged)</c>, <c>w =&gt; nameof(w.SizeChanged)</c> or both.</example>
    public TrackingConfiguration<T> PersistOn(params Func<T, string>[] eventNames)
    {
        var names = new string[eventNames.Length];
        for (var index = 0; index < eventNames.Length; index++)
        {
            names[index] = eventNames[index](default!);
        }

        _ = _inner.PersistOn(names);
        return this;
    }

    /// <summary>Saves settings when a specific source raises the named event.</summary>
    /// <param name="eventName">Returns the event name. Receives the default value for <typeparamref name="T"/>.</param>
    /// <param name="eventSourceObject">The object that raises the event.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> PersistOn(Func<T, string> eventName, object eventSourceObject)
    {
        ArgumentExceptionHelper.ThrowIfNull(eventName);

        _ = _inner.PersistOn(eventName(default!), eventSourceObject);
        return this;
    }

    /// <summary>Saves settings when an event from a source chosen for each tracked object fires.</summary>
    /// <param name="eventName">Returns the event name. Receives the default value for <typeparamref name="T"/>.</param>
    /// <param name="eventSourceGetter">Returns the object that raises the event for the supplied tracked object.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> PersistOn(Func<T, string> eventName, Func<T, object> eventSourceGetter)
    {
        ArgumentExceptionHelper.ThrowIfNull(eventName);

        _ = _inner.PersistOn(eventName(default!), t => eventSourceGetter((T)t));
        return this;
    }

    /// <summary>Stops tracking when the tracked object raises the named event.</summary>
    /// <param name="eventName">Returns the event name. Receives the default value for <typeparamref name="T"/>.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> StopTrackingOn(Func<T, string> eventName)
    {
        ArgumentExceptionHelper.ThrowIfNull(eventName);

        _ = _inner.StopTrackingOn(eventName(default!));
        return this;
    }

    /// <summary>Stops tracking when a specific source raises the named event.</summary>
    /// <param name="eventName">Returns the event name. Receives the default value for <typeparamref name="T"/>.</param>
    /// <param name="eventSource">The object that raises the event.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> StopTrackingOn(Func<T, string> eventName, object eventSource)
    {
        ArgumentExceptionHelper.ThrowIfNull(eventName);

        _ = _inner.StopTrackingOn(eventName(default!), eventSource);
        return this;
    }

    /// <summary>Stops tracking when an event from a source chosen for each tracked object fires.</summary>
    /// <param name="eventName">Returns the event name. Receives the default value for <typeparamref name="T"/>.</param>
    /// <param name="eventSourceGetter">Returns the object that raises the event for the supplied tracked object.</param>
    /// <returns>This configuration.</returns>
    public TrackingConfiguration<T> StopTrackingOn(Func<T, string> eventName, Func<T, object> eventSourceGetter)
    {
        ArgumentExceptionHelper.ThrowIfNull(eventName);

        _ = _inner.StopTrackingOn(eventName(default!), t => eventSourceGetter((T)t));
        return this;
    }

    /// <summary>Tracks a property using its full access expression as the storage name.</summary>
    /// <typeparam name="TResult">The property type.</typeparam>
    /// <param name="propertyAccessExpression">An expression that selects a writable property, including one on a nested object.</param>
    /// <returns>This configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TrackingConfiguration<T> Property<TResult>(Expression<Func<T, TResult?>> propertyAccessExpression) =>
        Property(null, propertyAccessExpression, false, default);

    /// <summary>Tracks a property under an optional storage name.</summary>
    /// <typeparam name="TResult">The property type.</typeparam>
    /// <param name="propertyAccessExpression">An expression that selects a writable property, including one on a nested object.</param>
    /// <param name="name">The storage name, or null to use the full access expression.</param>
    /// <returns>This configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TrackingConfiguration<T> Property<TResult>(
        Expression<Func<T, TResult?>> propertyAccessExpression,
        string? name) => Property(name, propertyAccessExpression, false, default);

    /// <summary>Tracks a property using its full access expression as the storage name and supplies a default.</summary>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="propertyAccessExpression">An expression that selects a writable property, including one on a nested object.</param>
    /// <param name="defaultValue">The value to restore when the settings store has no saved value.</param>
    /// <returns>This configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TrackingConfiguration<T> Property<TProperty>(
        Expression<Func<T, TProperty?>> propertyAccessExpression,
        TProperty defaultValue) => Property(propertyAccessExpression, defaultValue, null);

    /// <summary>Tracks a property under an optional storage name and supplies a default.</summary>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="propertyAccessExpression">An expression that selects a writable property, including one on a nested object.</param>
    /// <param name="defaultValue">The value to restore when the settings store has no saved value.</param>
    /// <param name="name">The storage name, or null to use the full access expression.</param>
    /// <returns>This configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TrackingConfiguration<T> Property<TProperty>(
        Expression<Func<T, TProperty?>> propertyAccessExpression,
        TProperty defaultValue,
        string? name) => Property(name, propertyAccessExpression, true, defaultValue);

    /// <summary>Tracks the writable properties selected by an anonymous type expression.</summary>
    /// <param name="projection">An expression that selects properties, including nested properties.</param>
    /// <returns>This configuration.</returns>
    /// <exception cref="ArgumentException">The expression is null or does not construct an anonymous type.</exception>
    /// <example><c>x =&gt; new { x.Height, x.Width }</c> tracks height and width.</example>
    public TrackingConfiguration<T> Properties(Expression<Func<T, object>> projection)
    {
        _ = _inner.Properties(projection);
        return this;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetStoreId(object target) => _inner.GetStoreId(target);

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.PersistOn(params string[] eventNames)
    {
        _ = _inner.PersistOn(eventNames);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.PersistOn(string eventName, Func<object, object> eventSourceGetter)
    {
        _ = _inner.PersistOn(eventName, eventSourceGetter);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.PersistOn(string eventName, object eventSourceObject)
    {
        _ = _inner.PersistOn(eventName, eventSourceObject);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.StopTrackingOn(string eventName)
    {
        _ = _inner.StopTrackingOn(eventName);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.StopTrackingOn(
        string eventName,
        Func<object, object> eventSourceGetter)
    {
        _ = _inner.StopTrackingOn(eventName, eventSourceGetter);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.StopTrackingOn(string eventName, object eventSource)
    {
        _ = _inner.StopTrackingOn(eventName, eventSource);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.WhenAppliedState(Action<object> action)
    {
        _ = _inner.WhenAppliedState(action);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.WhenApplyingProperty(Action<object, PropertyOperationData> action)
    {
        _ = _inner.WhenApplyingProperty(action);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.WhenPersisted(Action<object> action)
    {
        _ = _inner.WhenPersisted(action);
        return this;
    }

    /// <inheritdoc/>
    ITrackingConfiguration ITrackingConfiguration.WhenPersistingProperty(Action<object, PropertyOperationData> action)
    {
        _ = _inner.WhenPersistingProperty(action);
        return this;
    }

    /// <summary>Registers a typed property with the underlying tracking configuration.</summary>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The storage name, or null to use the full access expression.</param>
    /// <param name="propertyAccessExpression">The expression used to build the property getter and setter.</param>
    /// <param name="defaultSpecified">Whether the caller supplied a default, even if it is null.</param>
    /// <param name="defaultValue">The value to restore if no saved value exists and a default was supplied.</param>
    /// <returns>This configuration.</returns>
    private TrackingConfiguration<T> Property<TProperty>(
        string? name,
        Expression<Func<T, TProperty?>> propertyAccessExpression,
        bool defaultSpecified,
        TProperty defaultValue)
    {
        _ = _inner.Property(name, propertyAccessExpression, defaultSpecified, defaultValue);
        return this;
    }
}

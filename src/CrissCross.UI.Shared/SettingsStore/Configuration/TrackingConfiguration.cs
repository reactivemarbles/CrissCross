// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Expression = System.Linq.Expressions.Expression;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Configuration;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <summary>Configures which properties to save, how to identify the object and when to save its settings.</summary>
#if CRISSCROSS_WINUI
[System.Diagnostics.DebuggerDisplay("TrackingConfiguration: {TargetType}")]
[RequiresUnreferencedCode("Settings tracking reads the members of a type by reflection when no accessor was generated for it.")]
[RequiresDynamicCode("Settings tracking compiles event handlers when no accessor was generated for a type.")]
#else
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public class TrackingConfiguration : ITrackingConfiguration
{
    /// <summary>Logs a cancelled persistence operation.</summary>
    private static readonly Action<ILogger, string, string, Exception?> PersistingCancelledLog = LoggerMessage.Define<string, string>(
        LogLevel.Debug,
        new(1, nameof(PersistingCancelledLog)),
        "Persisting cancelled for tracking key {TrackingKey} and property {PropertyName}.");

    /// <summary>Logs a failed persistence operation.</summary>
    private static readonly Action<ILogger, string, string, Exception?> PersistingFailedLog = LoggerMessage.Define<string, string>(
        LogLevel.Error,
        new(2, nameof(PersistingFailedLog)),
        "Persisting failed for tracking key {TrackingKey} and property {PropertyName}.");

    /// <summary>Logs a cancelled state application operation.</summary>
    private static readonly Action<ILogger, string, string, Exception?> ApplyingCancelledLog = LoggerMessage.Define<string, string>(
        LogLevel.Debug,
        new(3, nameof(ApplyingCancelledLog)),
        "Applying cancelled for tracking key {TrackingKey} and property {PropertyName}.");

    /// <summary>Logs a failed state application operation.</summary>
    private static readonly Action<ILogger, string, Exception?> ApplyingFailedLog = LoggerMessage.Define<string>(
        LogLevel.Error,
        new(4, nameof(ApplyingFailedLog)),
        "Applying tracking failed for property {PropertyName}.");

#if CRISSCROSS_WINUI
    /// <summary>Returns the tracked object as the source of its own events.</summary>
    private static readonly Func<object, object> OwnSource = static target => target;

#endif
    /// <summary>Builds the storage key for a tracked object.</summary>
    private Func<object, string>? _idFunc;

    /// <summary>Decides whether to save an object's settings. By default, all objects can be saved.</summary>
    private Func<object, bool> _canPersistFunc = static _ => true;

    /// <summary>The action to call before restoring a stored property value.</summary>
    private Action<object, PropertyOperationData>? _applyingPropertyAction;

    /// <summary>The action to call before saving a property value.</summary>
    private Action<object, PropertyOperationData>? _persistingPropertyAction;

    /// <summary>The action to call after applying settings or defaults.</summary>
    private Action<object>? _appliedAction;

    /// <summary>The action to call after saving settings.</summary>
    private Action<object>? _persistedAction;

    /// <summary>Initializes a new instance of the <see cref="TrackingConfiguration"/> class.</summary>
    internal TrackingConfiguration() { }

    /// <summary>Initializes a new instance of the <see cref="TrackingConfiguration"/> class.</summary>
    /// <param name="tracker">The owner of the configuration and its settings store.</param>
    /// <param name="targetType">The type to inspect for tracking attributes.</param>
    internal TrackingConfiguration(Tracker tracker, Type targetType)
    {
        TargetType = targetType;
        Tracker = tracker;
        _idFunc = static target => target.GetType().Name;

        ReadAttributes();
    }

    /// <summary>Initializes a new instance of the <see cref="TrackingConfiguration"/> class.</summary>
    /// <param name="baseConfig">The configuration that supplies the tracker, key function, callbacks, properties and save triggers.</param>
    /// <param name="targetType">The type to inspect for additional tracking attributes.</param>
    internal TrackingConfiguration(TrackingConfiguration baseConfig, Type targetType)
    {
        TargetType = targetType;
        Tracker = baseConfig.Tracker;

        _idFunc = baseConfig._idFunc;

        _appliedAction = baseConfig._appliedAction;
        _persistedAction = baseConfig._persistedAction;
        _applyingPropertyAction = baseConfig._applyingPropertyAction;
        _persistingPropertyAction = baseConfig._persistingPropertyAction;

        foreach (var kvp in baseConfig.TrackedProperties)
        {
            TrackedProperties.Add(kvp.Key, kvp.Value);
        }

        PersistTriggers.AddRange(baseConfig.PersistTriggers);

        ReadAttributes();
    }

    /// <inheritdoc/>
    public Type? TargetType { get; }

    /// <inheritdoc/>
    public Tracker? Tracker { get; }

    /// <inheritdoc/>
    public Dictionary<string, TrackedPropertyInfo> TrackedProperties { get; } = [];

    /// <inheritdoc/>
    public List<Trigger> PersistTriggers { get; } = [];

    /// <inheritdoc/>
    public Trigger? StopTrackingTrigger { get; set; }

#if !CRISSCROSS_WINUI
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

#endif
    /// <inheritdoc/>
    public ITrackingConfiguration WhenApplyingProperty(Action<object, PropertyOperationData> action)
    {
        _applyingPropertyAction = action;
        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration WhenAppliedState(Action<object> action)
    {
        _appliedAction = action;
        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration WhenPersistingProperty(Action<object, PropertyOperationData> action)
    {
        _persistingPropertyAction = action;
        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration WhenPersisted(Action<object> action)
    {
        _persistedAction = obj => action(obj);
        return this;
    }

    /// <summary>Wraps this configuration in an interface that accepts a specific object type.</summary>
    /// <typeparam name="T">The type of object to track.</typeparam>
    /// <param name="request">The request that identifies the tracked type.</param>
    /// <returns>A typed configuration backed by this configuration.</returns>
    public TrackingConfiguration<T> AsGeneric<T>(TrackingRequest<T> request) => new(this);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetStoreId(object target) => _idFunc!(target);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ITrackingConfiguration Id(Func<object, string> idFunc) => Id(idFunc, null, true);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ITrackingConfiguration Id(Func<object, string> idFunc, object? @namespace) => Id(idFunc, @namespace, true);

    /// <inheritdoc/>
    public ITrackingConfiguration Id(Func<object, string> idFunc, object? @namespace, bool includeType)
    {
        _idFunc = target =>
        {
            var idBuilder = new StringBuilder();
            if (includeType)
            {
                _ = idBuilder.Append($"[{target.GetType()}]");
            }

            if (@namespace is not null)
            {
                _ = idBuilder.Append($"{@namespace}.");
            }

            _ = idBuilder.Append(idFunc(target));
            return idBuilder.ToString();
        };

        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration CanPersist(Func<object, bool> canPersistFunc)
    {
        _canPersistFunc = canPersistFunc;
        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration PersistOn(params string[] eventNames)
    {
        ArgumentExceptionHelper.ThrowIfNull(eventNames);

        foreach (var eventName in eventNames)
        {
#if CRISSCROSS_WINUI
            AddOwnTrigger(new(eventName, OwnSource));
#else
            PersistTriggers.Add(new(eventName, static s => s));
#endif
        }

        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration PersistOn(string eventName, object eventSourceObject)
    {
        _ = PersistOn(eventName, _ => eventSourceObject);
        return this;
    }

    /// <inheritdoc/>
    public ITrackingConfiguration PersistOn(string eventName, Func<object, object> eventSourceGetter)
    {
        PersistTriggers.Add(new(eventName, target => eventSourceGetter(target)));
        return this;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ITrackingConfiguration StopTrackingOn(string eventName) => StopTrackingOn(eventName, static target => target);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ITrackingConfiguration StopTrackingOn(string eventName, object eventSource) =>
        StopTrackingOn(eventName, _ => eventSource);

    /// <inheritdoc/>
    public ITrackingConfiguration StopTrackingOn(string eventName, Func<object, object> eventSourceGetter)
    {
        StopTrackingTrigger = new(eventName, target => eventSourceGetter(target));
        return this;
    }

    /// <summary>Tracks a property using its full access expression as the storage name.</summary>
    /// <typeparam name="T">The tracked object type.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="propertyAccessExpression">An expression that selects a writable property, including one on a nested object.</param>
    /// <returns>This configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ITrackingConfiguration Property<T, TProperty>(Expression<Func<T, TProperty?>> propertyAccessExpression) =>
        Property(null, propertyAccessExpression, false, default);

    /// <summary>Tracks a property under an optional storage name.</summary>
    /// <typeparam name="T">The tracked object type.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="propertyAccessExpression">An expression that selects a writable property, including one on a nested object.</param>
    /// <param name="name">The storage name, or null to use the full access expression.</param>
    /// <returns>This configuration.</returns>
    /// <remarks>For child objects in a list, include the child's index in the storage name to keep each child's settings separate.</remarks>
    public ITrackingConfiguration Property<T, TProperty>(
        Expression<Func<T, TProperty?>> propertyAccessExpression,
        string? name)
    {
        ArgumentExceptionHelper.ThrowIfNull(propertyAccessExpression);

        return Property(name, propertyAccessExpression, false, default);
    }

    /// <summary>Tracks a property using its full access expression as the storage name and supplies a default.</summary>
    /// <typeparam name="T">The tracked object type.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="propertyAccessExpression">An expression that selects a writable property, including one on a nested object.</param>
    /// <param name="defaultValue">The value to restore when the settings store has no saved value.</param>
    /// <returns>This configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ITrackingConfiguration Property<T, TProperty>(
        Expression<Func<T, TProperty?>> propertyAccessExpression,
        TProperty defaultValue) => Property(propertyAccessExpression, defaultValue, null);

    /// <summary>Tracks a property under an optional storage name and supplies a default.</summary>
    /// <typeparam name="T">The tracked object type.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="propertyAccessExpression">An expression that selects a writable property, including one on a nested object.</param>
    /// <param name="defaultValue">The value to restore when the settings store has no saved value.</param>
    /// <param name="name">The storage name, or null to use the full access expression.</param>
    /// <returns>This configuration.</returns>
    public ITrackingConfiguration Property<T, TProperty>(
        Expression<Func<T, TProperty?>> propertyAccessExpression,
        TProperty defaultValue,
        string? name)
    {
        ArgumentExceptionHelper.ThrowIfNull(propertyAccessExpression);

        if (name is null && propertyAccessExpression.Body is MemberExpression me)
        {
            // If not specified, use the entire expression as the name of the property.
            // Note: we don't use just the member name because it might conflict with
            // another property that uses a different expression but the same member name
            // e.g. "firstCol.Width" and "secondCol.Width".
            name = me.ToString();
        }

        return Property(name, propertyAccessExpression, true, defaultValue);
    }

    /// <summary>Tracks the writable properties selected by an anonymous type expression.</summary>
    /// <typeparam name="T">The tracked object type.</typeparam>
    /// <param name="projection">An expression that selects properties, including nested properties.</param>
    /// <returns>This configuration.</returns>
    /// <exception cref="ArgumentException">The expression is null or does not construct an anonymous type.</exception>
    /// <example><c>x =&gt; new { x.Height, x.Width }</c> tracks height and width.</example>
    public ITrackingConfiguration Properties<T>(Expression<Func<T, object>> projection)
    {
        if (projection?.Body.NodeType != ExpressionType.New)
        {
            throw new ArgumentException(
                "Expression must project properties as an anonymous class, for example "
                    + "f => new { f.Height, f.Width }, or access one property, for example f => f.Text.");
        }

        var newExp = projection.Body as NewExpression;

        // VB.NET encapsulates the new expression in a convert-to-object expression
        if (
            newExp is null
            && projection.Body is UnaryExpression ue
            && ue.NodeType == ExpressionType.Convert
            && ue.Type == typeof(object))
        {
            newExp = ue.Operand as NewExpression;
        }

        if (newExp is not null)
        {
            var accessors = newExp.Members?.Select(
                (m, i) =>
                {
                    var right = Expression.Parameter(typeof(object));
                    var propType = (m as PropertyInfo)?.PropertyType;
                    return (
                        m.Name,
                        Type: propType,
                        Getter: Expression
                            .Lambda(
                                Expression.Convert((newExp.Arguments[i] as MemberExpression)!, typeof(object)),
                                projection.Parameters[0])
                            .Compile() as Func<T, object>,
                        Setter: Expression
                            .Lambda(
                                Expression.Block(
                                    Expression.Assign(newExp.Arguments[i], Expression.Convert(right, propType!)),
                                    Expression.Empty()),
                                projection.Parameters[0],
                                right)
                            .Compile() as Action<T, object?>);
                });

            foreach (var a in accessors!)
            {
                TrackedProperties[a.Name] = new(
                    x => a.Getter!((T)x),
                    (x, v) => a.Setter!((T)x, Convert(v, a.Name, a.Type)));
            }
        }
        else
        {
            throw new ArgumentException(
                "Expression must project properties as an anonymous class, for example "
                    + "f => new { f.Height, f.Width }, or access one property, for example f => f.Text.");
        }

        return this;
    }

    /// <summary>Saves the tracked properties unless the configured save condition rejects the object.</summary>
    /// <param name="target">The target object.</param>
    internal void Persist(object target)
    {
        if (!_canPersistFunc(target))
        {
            return;
        }

        var name = _idFunc!(target);

        IDictionary<string, object?>? originalValues = null;
        var values = new Dictionary<string, object?>();
        foreach (var propertyName in TrackedProperties.Keys)
        {
            PersistProperty(target, name, propertyName, values, ref originalValues);
        }

        Tracker?.Store.SetData(name, values);

        OnStatePersisted(target);
    }

    /// <summary>Applies any previously stored data to the tracked properties of the target object.</summary>
    /// <param name="target">The target object.</param>
    internal void Apply(object target)
    {
        if (TrackedProperties.Count == 0)
        {
            return;
        }

        var name = _idFunc!(target);
        var data = Tracker?.Store.GetData(name);

        foreach (var propertyName in TrackedProperties.Keys)
        {
            var descriptor = TrackedProperties[propertyName];

            if (data?.ContainsKey(propertyName) == true)
            {
                try
                {
                    var value = data[propertyName];
                    var shouldApply = OnApplyingProperty(target, propertyName, ref value);
                    if (shouldApply)
                    {
                        descriptor.Setter!(target, value);
                    }
                    else
                    {
                        ApplyingCancelledLog(Tracker!.Logger, name, propertyName, null);
                    }
                }
                catch (Exception ex)
                {
                    ApplyingFailedLog(Tracker!.Logger, propertyName, ex);
                }
            }
            else if (descriptor.IsDefaultSpecified)
            {
                descriptor.Setter!(target, descriptor.DefaultValue);
            }
        }

        OnStateApplied(target);
    }

    /// <summary>Apply specified defaults to the tracked properties of the target object.</summary>
    /// <param name="target">The target object.</param>
    internal void ApplyDefaults(object target)
    {
        if (TrackedProperties.Count == 0)
        {
            return;
        }

        var name = _idFunc!(target);
        _ = Tracker?.Store.GetData(name);

        foreach (var propertyName in TrackedProperties.Keys)
        {
            var descriptor = TrackedProperties[propertyName];

            if (descriptor.IsDefaultSpecified)
            {
                descriptor.Setter!(target, descriptor.DefaultValue);
            }
        }

        OnStateApplied(target);
    }

    /// <summary>Unsubscribes from tracking events and removes the object from the tracker.</summary>
    /// <param name="target">The target object.</param>
    internal void StopTracking(object target)
    {
        // unsubscribe from all trigger events
        foreach (var trigger in PersistTriggers)
        {
            trigger.Unsubscribe(target);
        }

        // unsubscribe from stoptracking trigger too
        StopTrackingTrigger?.Unsubscribe(target);

        Tracker?.RemoveFromList(target);
    }

    /// <summary>Subscribes to the configured events that save settings or end tracking.</summary>
    /// <param name="target">The target object.</param>
    internal void StartTracking(object target)
    {
        // listen for trigger events (for persisting)
        foreach (var trigger in PersistTriggers)
        {
            trigger.Subscribe(target, () => Persist(target));
        }

        // listen to stoptracking event
        StopTrackingTrigger?.Subscribe(target, () => StopTracking(target));
    }

    /// <summary>Configures tracking for a property expression.</summary>
    /// <typeparam name="T">The tracked object type.</typeparam>
    /// <typeparam name="TProperty">The property type.</typeparam>
    /// <param name="name">The storage name, or null to use the full access expression.</param>
    /// <param name="propertyAccessExpression">The expression used to build the property getter and setter.</param>
    /// <param name="defaultSpecified">Whether the caller supplied a default, even if it is null.</param>
    /// <param name="defaultValue">The value to restore if no saved value exists and a default was supplied.</param>
    /// <returns>This configuration.</returns>
    internal ITrackingConfiguration Property<T, TProperty>(
        string? name,
        Expression<Func<T, TProperty?>>? propertyAccessExpression,
        bool defaultSpecified,
        TProperty defaultValue)
    {
        if (name is null && propertyAccessExpression?.Body is MemberExpression me)
        {
            // If not specified, use the entire expression as the name of the property.
            // Note: we don't use just the member name because it might conflict with
            // another property that uses a different expression but the same member name
            // e.g. "firstCol.Width" and "secondCol.Width".
            name = me.ToString();
        }

        var membershipExpression = propertyAccessExpression?.Body;
        var getter = propertyAccessExpression?.Compile();

        var right = Expression.Parameter(typeof(object));
        _ = membershipExpression?.Type;
        var setter =
            Expression
                .Lambda(
                    Expression.Block(
                        Expression.Assign(
                            membershipExpression!,
                            Expression.Convert(right, membershipExpression?.Type!)),
                        Expression.Empty()),
                    propertyAccessExpression?.Parameters[0]!,
                    right)
                .Compile() as Action<T, object?>;
        if (defaultSpecified)
        {
            TrackedProperties[name!] = new(x => getter!((T)x), (x, v) => setter!((T)x, v), defaultValue);
        }
        else
        {
            TrackedProperties[name!] = new(x => getter!((T)x), (x, v) => setter!((T)x, v));
        }

        return this;
    }

    /// <summary>Converts a stored value to the property's type and writes it to the object.</summary>
    /// <param name="target">The tracked object to update.</param>
    /// <param name="pi">The reflected property to write.</param>
    /// <param name="value">The stored value before conversion.</param>
    private static void SetValue(object target, PropertyInfo pi, object? value)
    {
        var valueToWrite = Convert(value, pi.Name, pi.PropertyType);
        pi.SetValue(target, valueToWrite);
    }

    /// <summary>Converts a stored value using a type converter, an enum conversion or a standard .NET conversion.</summary>
    /// <param name="value">The stored value to convert.</param>
    /// <param name="propertyName">The property name to report if the value cannot be null.</param>
    /// <param name="t">The destination type, or null to return the value unchanged.</param>
    /// <returns>The converted value, or the original value if it already fits the destination type.</returns>
    /// <exception cref="ArgumentException"><paramref name="value"/> is null and the destination is a value type.</exception>
    private static object? Convert(object? value, string? propertyName, Type? t)
    {
        if (value is null)
        {
            if (t?.IsValueType == true)
            {
                throw new ArgumentException($"Cannot write null into non-nullable property {propertyName}");
            }
        }
        else
        {
            var typeOfValue = value.GetType();

            // This can happen if we're trying to write an Int64 to an Int32 property (in case of overflow it will
            // throw).
            // Also can happen for enums.
            if (typeOfValue != t && t?.IsAssignableFrom(typeOfValue) == false)
            {
                var converter = TypeDescriptor.GetConverter(t);
                if (converter.CanConvertFrom(typeOfValue))
                {
                    return converter.ConvertFrom(value);
                }

                return t?.IsEnum == true ? Enum.ToObject(t, value) : System.Convert.ChangeType(value, t!);
            }
        }

        return value;
    }

    /// <summary>Persists a single tracked property while preserving the prior value when requested.</summary>
    /// <param name="target">The tracked object.</param>
    /// <param name="name">The tracking key.</param>
    /// <param name="propertyName">The property name.</param>
    /// <param name="values">The values to persist.</param>
    /// <param name="originalValues">The lazily loaded prior values.</param>
    private void PersistProperty(
        object target,
        string name,
        string propertyName,
        Dictionary<string, object?> values,
        ref IDictionary<string, object?>? originalValues)
    {
        try
        {
            var value = TrackedProperties[propertyName].Getter!(target);
            if (OnPersistingProperty(target, propertyName, ref value))
            {
                values[propertyName] = value;
                return;
            }

            originalValues ??= Tracker!.Store.GetData(name);
            values[propertyName] = originalValues[propertyName];
            PersistingCancelledLog(Tracker!.Logger, name, propertyName, null);
        }
        catch (Exception ex)
        {
            PersistingFailedLog(Tracker!.Logger, name, propertyName, ex);
        }
    }

#if CRISSCROSS_WINUI
    /// <summary>Adds a trigger for an event of the tracked object itself. A copied configuration already has the triggers of its base type, and a second one would save twice.</summary>
    /// <param name="trigger">The trigger to add.</param>
    private void AddOwnTrigger(Trigger trigger)
    {
        foreach (var known in PersistTriggers)
        {
            if (ReferenceEquals(known.SourceGetter, OwnSource) && string.Equals(known.EventName, trigger.EventName, StringComparison.Ordinal))
            {
                return;
            }
        }

        PersistTriggers.Add(trigger);
    }

#endif
    /// <summary>Reads tracking identifiers, tracked properties and event triggers from the target type's attributes.</summary>
    private void ReadAttributes()
    {
        if (TargetType is null)
        {
            return;
        }

        if (TrackedTypeRegistry.TryGet(TargetType, out var accessors))
        {
            UseAccessors(accessors);
            return;
        }

        var properties = TargetType.GetProperties();
        ConfigureTrackingId(properties);
        ConfigureTrackedProperties(properties);
        ConfigureTrackedEvents(TargetType);
    }

    /// <summary>Configures tracking from the accessors that the source generator wrote for the target type.</summary>
    /// <param name="accessors">The generated accessors.</param>
    private void UseAccessors(TrackedTypeAccessors accessors)
    {
        if (accessors.ReadId is { } readId)
        {
            _idFunc = target => readId(target)!;
        }

        foreach (var property in accessors.Properties)
        {
            TrackedProperties[property.Name] = new(
                property.Getter,
                (target, value) => property.Setter(target, Convert(value, property.Name, property.Type)),
                property.HasDefault,
                property.DefaultValue);
        }

        foreach (var persistEvent in accessors.PersistEvents)
        {
#if CRISSCROSS_WINUI
            AddOwnTrigger(new(persistEvent.Name, OwnSource) { Accessor = persistEvent });
#else
            PersistTriggers.Add(new(persistEvent.Name, static target => target) { Accessor = persistEvent });
#endif
        }

        foreach (var stopEvent in accessors.StopEvents)
        {
            StopTrackingTrigger = new(stopEvent.Name, static target => target) { Accessor = stopEvent };
        }
    }

    /// <summary>Configures the property that determines each tracked object identity.</summary>
    /// <param name="properties">The target properties.</param>
    /// <exception cref="InvalidOperationException">More than one property carries a tracking identifier attribute.</exception>
    private void ConfigureTrackingId(IEnumerable<PropertyInfo> properties)
    {
        PropertyInfo? keyProperty = null;
        foreach (var property in properties)
        {
            if (!property.IsDefined(typeof(TrackingIdAttribute), true))
            {
                continue;
            }

            if (keyProperty is not null)
            {
                throw new InvalidOperationException("Only one property can be marked with TrackingIdAttribute.");
            }

            keyProperty = property;
        }

        if (keyProperty is null)
        {
            return;
        }

        var trackingIdProperty = keyProperty;
        _idFunc = target => trackingIdProperty.GetValue(target, null)?.ToString()!;
    }

    /// <summary>Configures properties marked for persistence.</summary>
    /// <param name="properties">The target properties.</param>
    private void ConfigureTrackedProperties(IEnumerable<PropertyInfo> properties)
    {
        foreach (var property in properties)
        {
            if (property.GetCustomAttribute<TrackableAttribute>() is null)
            {
                continue;
            }

            var defaultValue = property.GetCustomAttribute<DefaultValueAttribute>();
            TrackedProperties[property.Name] = defaultValue is null
                ? new(property.GetValue, (target, value) => SetValue(target, property, value))
                : new(property.GetValue, (target, value) => SetValue(target, property, value), defaultValue.Value);
        }
    }

    /// <summary>Configures events that begin or stop persistence.</summary>
    /// <param name="targetType">The target type.</param>
    private void ConfigureTrackedEvents(Type targetType)
    {
        foreach (var eventInfo in targetType.GetEvents())
        {
            if (eventInfo.IsDefined(typeof(PersistOnAttribute), true))
            {
                _ = PersistOn(eventInfo.Name);
            }

            if (eventInfo.IsDefined(typeof(StopTrackingOnAttribute), true))
            {
                _ = StopTrackingOn(eventInfo.Name);
            }
        }
    }

    /// <summary>Calls the registered action before restoring a stored property.</summary>
    /// <param name="target">The tracked object to update.</param>
    /// <param name="property">The storage name of the property.</param>
    /// <param name="value">The value to restore.</param>
    /// <returns>Whether to proceed with restoring the property.</returns>
    private bool OnApplyingProperty(object target, string property, ref object? value)
    {
        var args = new PropertyOperationData(property, value);
        _applyingPropertyAction?.Invoke(target, args);
        value = args.Value;
        return !args.Cancel;
    }

    /// <summary>Calls the registered action after applying stored settings or defaults.</summary>
    /// <param name="target">The target object.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnStateApplied(object target) => _appliedAction?.Invoke(target);

    /// <summary>Calls the registered action before saving a property.</summary>
    /// <param name="target">The tracked object whose property to save.</param>
    /// <param name="property">The storage name of the property.</param>
    /// <param name="value">The value to save.</param>
    /// <returns>Whether to proceed with saving the property.</returns>
    private bool OnPersistingProperty(object target, string property, ref object? value)
    {
        var args = new PropertyOperationData(property, value);
        _persistingPropertyAction?.Invoke(target, args);
        value = args.Value;
        return !args.Cancel;
    }

    /// <summary>Calls the registered action after saving settings.</summary>
    /// <param name="target">The target object.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnStatePersisted(object target) => _persistedAction?.Invoke(target);
}

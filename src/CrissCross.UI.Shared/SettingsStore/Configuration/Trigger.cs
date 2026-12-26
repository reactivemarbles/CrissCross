// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Connects an event on a tracked object or a related object to a tracking action.</summary>
/// <param name="eventName">The name of the public event to watch.</param>
/// <param name="sourceGetter">A function that takes the tracked object and returns the object that raises the event.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="Trigger"/> class.
/// </remarks>
#if CRISSCROSS_WINUI
[System.Diagnostics.DebuggerDisplay("Trigger: {EventName}")]
[RequiresUnreferencedCode("Settings tracking reads the members of a type by reflection when no accessor was generated for it.")]
[RequiresDynamicCode("Settings tracking compiles event handlers when no accessor was generated for a type.")]
#else
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public class Trigger(string eventName, Func<object, object> sourceGetter)
{
    /// <summary>Stores the registered event handler for each tracked object without keeping the object alive.</summary>
    private readonly ConditionalWeakTable<object, Delegate> _handlers = new();

    /// <summary>Gets the name of the public event to watch.</summary>
    public string EventName { get; } = eventName;

    /// <summary>Gets the function that finds the event source for a tracked object.</summary>
    public Func<object, object> SourceGetter { get; } = sourceGetter;

    /// <summary>Gets the generated accessor for the event, or <see langword="null"/> to find the event by reflection.</summary>
    internal TrackedEventAccessor? Accessor { get; init; }

#if !CRISSCROSS_WINUI
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

#endif
    /// <summary>Runs an action each time the event fires, replacing any previous subscription for the target.</summary>
    /// <param name="target">The tracked object used to find the event source.</param>
    /// <param name="action">The action to run when the event fires.</param>
    /// <exception cref="ArgumentException">The event source does not expose a public event with the configured name.</exception>
    public void Subscribe(object target, Action action) => _ = SubscribeDisposable(target, action);

    /// <summary>Runs an action each time the event fires, replacing any previous subscription for the target.</summary>
    /// <param name="target">The tracked object used to find the event source.</param>
    /// <param name="action">The action to run when the event fires.</param>
    /// <returns>A disposable that removes the target's current subscription when disposed.</returns>
    /// <exception cref="ArgumentException">The event source does not expose a public event with the configured name.</exception>
    public IDisposable SubscribeDisposable(object target, Action action)
    {
        // clear a possible previous subscription for the same target/event
        Unsubscribe(target);

        var source = SourceGetter(target);
        if (Accessor is { } accessor)
        {
            var generatedHandler = accessor.CreateHandler(action);
            accessor.AddHandler(source, generatedHandler);
            _handlers.Add(target, generatedHandler);
            return new ActionDisposable(() => Unsubscribe(target));
        }

        var eventInfo =
            source.GetType().GetEvent(EventName)
            ?? throw new ArgumentException(
                $"{$"Event '{EventName}' not found on target of type '{source.GetType().Name}'. "}Check the tracking configuration for this type.");
        var invokeMethod = eventInfo.EventHandlerType?.GetMethod("Invoke");
        var eventParameters = invokeMethod?.GetParameters() ?? [];
        var parameters = new ParameterExpression[eventParameters.Length];
        for (var index = 0; index < eventParameters.Length; index++)
        {
            parameters[index] = Expression.Parameter(eventParameters[index].ParameterType);
        }

        var handler = Expression
            .Lambda(
                eventInfo.EventHandlerType!,
                Expression.Call(Expression.Constant(action), nameof(Action.Invoke), Type.EmptyTypes),
                parameters)
            .Compile();

        eventInfo.AddEventHandler(source, handler);

        _handlers.Add(target, handler);
        return new ActionDisposable(() => Unsubscribe(target));
    }

    /// <summary>Removes the target's event subscription, if one exists.</summary>
    /// <param name="target">The tracked object whose subscription to remove.</param>
    public void Unsubscribe(object target)
    {
        if (!_handlers.TryGetValue(target, out var handler))
        {
            return;
        }

        var source = SourceGetter(target);
        if (Accessor is { } accessor)
        {
            accessor.RemoveHandler(source, handler);
        }
        else
        {
            source.GetType().GetEvent(EventName)?.RemoveEventHandler(source, handler);
        }

        _ = _handlers.Remove(target);
    }
}

// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Expression = System.Linq.Expressions.Expression;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <summary>Represents Trigger.</summary>
/// <param name="eventName">Name of the event.</param>
/// <param name="sourceGetter">The source getter.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="Trigger"/> class.
/// </remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class Trigger(string eventName, Func<object, object> sourceGetter)
{
    /// <summary>Stores the _handlers value.</summary>
    private readonly ConditionalWeakTable<object, Delegate> _handlers = new();

    /// <summary>Gets the name of the event.</summary>
    /// <value>
    /// The name of the event.
    /// </value>
    public string EventName { get; } = eventName;

    /// <summary>Gets the source getter.</summary>
    /// <value>
    /// The source getter.
    /// </value>
    public Func<object, object> SourceGetter { get; } = sourceGetter;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Subscribes the specified target.</summary>
    /// <param name="target">The target.</param>
    /// <param name="action">The action.</param>
    /// <exception cref="ArgumentException">Event '{EventName}' not found on target of type '{source.GetType().Name}'.
    /// Check the tracking configuration for this type.</exception>
    public void Subscribe(object target, Action action) => _ = SubscribeDisposable(target, action);

    /// <summary>Subscribes the specified target and returns an <see cref="IDisposable"/> to unsubscribe.</summary>
    /// <param name="target">The target.</param>
    /// <param name="action">The action.</param>
    /// <returns>An <see cref="IDisposable"/> which when disposed will unsubscribe.</returns>
    /// <exception cref="ArgumentException">Thrown when <c>source.GetType().GetEvent(EventName)</c> is <see langword="null"/>.</exception>
    public IDisposable SubscribeDisposable(object target, Action action)
    {
        // clear a possible previous subscription for the same target/event
        Unsubscribe(target);

        var source = SourceGetter(target);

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

    /// <summary>Unsubscribes the specified target.</summary>
    /// <param name="target">The target.</param>
    public void Unsubscribe(object target)
    {
        if (!_handlers.TryGetValue(target, out var handler))
        {
            return;
        }

        var source = SourceGetter(target);
        var eventInfo = source.GetType().GetEvent(EventName);
        eventInfo?.RemoveEventHandler(source, handler);
        _ = _handlers.Remove(target);
    }
}

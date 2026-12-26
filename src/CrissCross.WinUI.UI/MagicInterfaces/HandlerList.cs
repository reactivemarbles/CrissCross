// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Keeps one handler for each open host. The host that registered first is used until it closes.</summary>
/// <typeparam name="T">The type of the handler.</typeparam>
internal sealed class HandlerList<T>
    where T : class
{
    /// <summary>The hosts and their handlers, in the order in which they registered.</summary>
    private readonly List<(object Host, T Handler)> _handlers = [];

    /// <summary>Gets the handler of the first host, or null when no host is registered.</summary>
    internal T? Current => _handlers.Count > 0 ? _handlers[0].Handler : null;

    /// <summary>Adds the handler of a host, or replaces the one it has.</summary>
    /// <param name="host">The host, which is an open window for most handlers.</param>
    /// <param name="handler">The handler.</param>
    /// <returns>True if the host is new.</returns>
    internal bool Set(object host, T handler)
    {
        ArgumentExceptionHelper.ThrowIfNull(handler);

        var index = Find(host);
        if (index < 0)
        {
            _handlers.Add((host, handler));
            return true;
        }

        _handlers[index] = (host, handler);
        return false;
    }

    /// <summary>Forgets the handler of a host.</summary>
    /// <param name="host">The host.</param>
    internal void Remove(object host)
    {
        var index = Find(host);
        if (index < 0)
        {
            return;
        }

        _handlers.RemoveAt(index);
    }

    /// <summary>Finds the handler of the first host that matches a condition.</summary>
    /// <typeparam name="TState">The type of the value for the condition.</typeparam>
    /// <param name="state">The value for the condition.</param>
    /// <param name="isMatch">Checks a host against the value.</param>
    /// <returns>The handler, or null when no host matches.</returns>
    internal T? Find<TState>(TState state, Func<object, TState, bool> isMatch)
    {
        foreach (var (host, handler) in _handlers)
        {
            if (isMatch(host, state))
            {
                return handler;
            }
        }

        return null;
    }

    /// <summary>Finds the position of a host.</summary>
    /// <param name="host">The host.</param>
    /// <returns>The position, or -1 when the host is not registered.</returns>
    private int Find(object host)
    {
        for (var index = 0; index < _handlers.Count; index++)
        {
            if (ReferenceEquals(_handlers[index].Host, host))
            {
                return index;
            }
        }

        return -1;
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A service provider with one service that records what was requested.</summary>
/// <param name="service">The service to return for every type.</param>
[System.Diagnostics.DebuggerDisplay("TestPageProvider: {RequestedType}")]
internal sealed class TestPageProvider(object? service) : IServiceProvider
{
    /// <summary>Gets the last requested type.</summary>
    internal Type? RequestedType { get; private set; }

    /// <inheritdoc />
    public object? GetService(Type serviceType)
    {
        RequestedType = serviceType;
        return service;
    }
}

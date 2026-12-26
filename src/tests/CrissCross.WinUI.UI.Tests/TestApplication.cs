// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.XamlTypeInfo;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;
using ReactiveUI.Reactive.Builder;
#else
using CrissCross.WinUI.UI.Markup;
using ReactiveUI.Builder;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>An application that uses the library as a user would: with its theme and control dictionaries.</summary>
internal sealed partial class TestApplication : Application, IXamlMetadataProvider
{
    /// <summary>The types that were already looked up. The providers are slow for unknown types.</summary>
    private readonly ConcurrentDictionary<string, IXamlType> _types = new(StringComparer.Ordinal);

    /// <summary>Receives null when the resources have loaded, or the error that stopped them.</summary>
    private readonly Action<Exception?> _launched;

    /// <summary>The type information of WinUI and of the library under test. WinUI types need an application, so the first lookup creates them.</summary>
    private List<IXamlMetadataProvider>? _providers;

    /// <summary>Initializes a new instance of the <see cref="TestApplication"/> class.</summary>
    /// <param name="launched">Receives null when the resources have loaded, or the error that stopped them.</param>
    public TestApplication(Action<Exception?> launched)
    {
        _launched = launched;
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithWinUI().BuildApp();
    }

    /// <inheritdoc />
    /// <remarks>The providers must get the type itself. The full name of a generic type, such as a nullable number, is not the name that WinUI uses.</remarks>
    public IXamlType? GetXamlType(Type type)
    {
        foreach (var provider in _providers ??= CreateProviders())
        {
            if (provider.GetXamlType(type) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    /// <inheritdoc />
    public IXamlType? GetXamlType(string fullName)
    {
        if (_types.TryGetValue(fullName, out var known))
        {
            return known;
        }

        foreach (var provider in _providers ??= CreateProviders())
        {
            if (provider.GetXamlType(fullName) is not { } type)
            {
                continue;
            }

            _types[fullName] = type;
            return type;
        }

        return null;
    }

    /// <inheritdoc />
    public XmlnsDefinition[] GetXmlnsDefinitions() => [];

    /// <inheritdoc />
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        var step = nameof(XamlControlsResources);
        try
        {
            Resources.MergedDictionaries.Add(new XamlControlsResources());
            step = nameof(ThemesDictionary);
            Resources.MergedDictionaries.Add(new ThemesDictionary());
            step = nameof(ControlsDictionary);
            Resources.MergedDictionaries.Add(new ControlsDictionary());
        }
        catch (Exception exception)
        {
            _launched(new InvalidOperationException($"{step} did not load: {exception.Message}", exception));
            return;
        }

        _launched(null);
    }

    /// <summary>Finds the providers of WinUI and of the library under test.</summary>
    /// <returns>The providers, in the order to ask them.</returns>
    /// <exception cref="InvalidOperationException">The library has no generated type information.</exception>
    private static List<IXamlMetadataProvider> CreateProviders()
    {
        List<IXamlMetadataProvider> providers = [new XamlControlsXamlMetaDataProvider()];

        // The XAML compiler generates the provider, so its name exists only in a Windows build.
        foreach (var type in typeof(ControlsDictionary).Assembly.GetTypes())
        {
            if (type is { IsClass: true, IsAbstract: false }
                && type.IsAssignableTo(typeof(IXamlMetadataProvider))
                && Activator.CreateInstance(type) is IXamlMetadataProvider provider)
            {
                providers.Add(provider);
            }
        }

        return providers.Count > 1 ? providers : throw new InvalidOperationException("The library has no generated XAML type information.");
    }
}

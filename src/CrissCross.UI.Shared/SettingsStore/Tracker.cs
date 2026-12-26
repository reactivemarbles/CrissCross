// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET6_0_OR_GREATER
using System.Runtime.InteropServices;
#endif
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Saves and restores the configured properties of tracked objects.</summary>
/// <param name="store">The store that holds the tracked objects' data.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="Tracker"/> class.
/// </remarks>
#if CRISSCROSS_WINUI
[System.Diagnostics.DebuggerDisplay("Tracker: {Store}")]
[RequiresUnreferencedCode("Settings tracking reads the members of a type by reflection when no accessor was generated for it.")]
[RequiresDynamicCode("Settings tracking compiles event handlers when no accessor was generated for a type.")]
#else
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public class Tracker(IStore store)
{
    /// <summary>Stores the shared tracking configuration for each registered type.</summary>
    private readonly Dictionary<Type, TrackingConfiguration> _typeConfigurations = [];

    /// <summary>Stores each object's tracking configuration without keeping the object alive.</summary>
    private readonly ConditionalWeakTable<object, TrackingConfiguration> _configurationsDict = new();

    /// <summary>Lists the tracked objects without keeping them alive.</summary>
    private readonly List<WeakReference> _trackedObjects = [];

    /// <summary>Initializes a new instance of the <see cref="Tracker"/> class.</summary>
    /// <remarks>Stores data in JSON files in the current user's application data folder.</remarks>
    public Tracker()
        : this(new JsonFileStore()) { }

    /// <summary>Gets or sets the object that is used to store and retrieve tracked data.</summary>
    public IStore Store { get; set; } = store;

    /// <summary>Gets or sets the logger used to report state tracking failures.</summary>
    public ILogger Logger { get; set; } = Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;

#if !CRISSCROSS_WINUI
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

#endif
    // todo: allow caller to configure via action argument
    /// <summary>
    /// Track a target object. This will apply any previously stored state to the target and
    /// start listening for events that indicate persisting new data is required.
    /// </summary>
    /// <param name="target">The target.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Track(object target) => Track(target, Configure(target));

    /// <summary>Apply any previously stored data to the target object.</summary>
    /// <param name="target">The target.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Apply(object target) => Configure(target).Apply(target);

    /// <summary>Apply specified defaults to the tracked properties of the target object.</summary>
    /// <param name="target">The target.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ApplyDefaults(object target) => Configure(target).ApplyDefaults(target);

    /// <summary>Forget any saved state for the object with the specified id.</summary>
    /// <param name="id">The identifier.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Forget(string id) => Store.ClearData(id);

    /// <summary>Forget any saved state for the target object.</summary>
    /// <param name="target">The target.</param>
    public void Forget(object target)
    {
        var id = Configure(target).GetStoreId(target);
        Forget(id);
    }

    /// <summary>Forget all saved state.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ForgetAll() => Store.ClearAll();

    /// <summary>Gets or creates a tracking configuration for the target object.</summary>
    /// <param name="target">The target.</param>
    /// <returns>Tracking Configuration.</returns>
    public TrackingConfiguration Configure(object target)
    {
        ArgumentExceptionHelper.ThrowIfNull(target);

        TrackingConfiguration config;
        if (_configurationsDict.TryGetValue(target, out var cfg))
        {
            config = cfg;
        }
        else
        {
            config = Configure(target.GetType());

            // if the object or the caller want to customize the config for this type, copy the config so they don't
            // mess with the config for the type
            if (target is ITrackingAware)
            {
                config = new(config, target.GetType());

                // allow the object to adjust the configuration
                if (target is ITrackingAware ita)
                {
                    ita.ConfigureTracking(config);
                }
            }

            _configurationsDict.Add(target, config);
        }

        return config;
    }

    /// <summary>
    /// Gets or creates a tracking configuration for the specified type. Objects of the
    /// specified type will be tracked according to the settings that are defined in the
    /// configuration object.
    /// </summary>
    /// <typeparam name="T">The Type.</typeparam>
    /// <param name="request">The typed tracking request.</param>
    /// <returns>Tracking Configuration.</returns>
    public TrackingConfiguration<T> Configure<T>(TrackingRequest<T> request) => new(Configure(request.TargetType));

    /// <summary>
    /// Gets or creates a tracking configuration for the specified type. Objects of the
    /// specified type will be tracked according to the settings that are defined in the
    /// configuration object.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>Tracking Configuration.</returns>
    public TrackingConfiguration Configure(Type type)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);

#if NET6_0_OR_GREATER
        ref var configuration = ref CollectionsMarshal.GetValueRefOrAddDefault(_typeConfigurations, type, out var exists);
        if (exists)
        {
            return configuration!;
        }
#else
        if (_typeConfigurations.TryGetValue(type, out var configuration))
        {
            return configuration;
        }
#endif

        // todo: we should make a config for each base type recursively, in case at a later point we add config for
        // a base type
        // tbd : should configurations delegate work to base classes, rather than copying their config data?
        // if a config for this exact type does not exist, copy from base type's config or create a blank one
        // the search starts at the base type, because the lookup above already added an empty entry for this type
        var baseConfig = type.BaseType is { } baseType ? FindConfiguration(baseType) : null;
        configuration = baseConfig is not null ? new(baseConfig, type) : new(this, type);
#if !NET6_0_OR_GREATER
        _typeConfigurations.Add(type, configuration);
#endif

        return configuration!;
    }

    /// <summary>
    /// Stop tracking the target object. This prevents the persisting
    /// the target's properties when PersistAll is called on the tracker.
    /// It is used to prevent saving invalid data when the target object
    /// still exists but is in an invalid state (e.g. disposed forms).
    /// </summary>
    /// <param name="target">The target.</param>
    public void StopTracking(object target)
    {
        if (!_configurationsDict.TryGetValue(target, out var cfg))
        {
            return;
        }

        cfg.StopTracking(target);
    }

    /// <summary>Persists the tracked properties of the target object.</summary>
    /// <param name="target">The target.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Persist(object target) => Configure(target).Persist(target);

    /// <summary>Runs a global persist for all objects that are still alive and tracked.</summary>
    public void PersistAll()
    {
        foreach (var trackedObject in _trackedObjects)
        {
            if (!trackedObject.IsAlive || trackedObject.Target is not { } target)
            {
                continue;
            }

            if (_configurationsDict.TryGetValue(target, out var configuration))
            {
                configuration.Persist(target);
            }
        }
    }

    /// <summary>Restores saved state and begins tracking an object with a configuration already in hand.</summary>
    /// <param name="target">The object to track.</param>
    /// <param name="config">The configuration that restores state and subscribes to save events.</param>
    internal void Track(object target, TrackingConfiguration config)
    {
        ArgumentExceptionHelper.ThrowIfNull(target);

        // apply any previously stored data
        config.Apply(target);

        // listen for persist requests
        config.StartTracking(target);

        // add to list of objects to track
        _trackedObjects.Add(new(target));
    }

    /// <summary>Removes an object from the tracking list and its configuration from the object cache.</summary>
    /// <param name="target">The object to remove.</param>
    internal void RemoveFromList(object target)
    {
        _ = _configurationsDict.Remove(target);
        _ = _trackedObjects.RemoveAll(t => t.Target == target);
    }

    /// <summary>Looks for a registered configuration on a type and then on its base types.</summary>
    /// <param name="type">The type to search first.</param>
    /// <returns>The closest registered configuration, or null if none exists.</returns>
    private TrackingConfiguration? FindConfiguration(Type type)
    {
        if (_typeConfigurations.TryGetValue(type, out var value))
        {
            return value;
        }

        return type == typeof(object) || type.BaseType is null ? null : FindConfiguration(type.BaseType);
    }
}

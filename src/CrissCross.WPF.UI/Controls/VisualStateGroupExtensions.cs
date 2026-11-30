// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Finds WPF visual states and manages the storyboards that draw them.</summary>
internal static class VisualStateGroupExtensions
{
    /// <summary>The attached property that tracks the active storyboards for each group.</summary>
    private static readonly DependencyProperty CurrentStoryboardsProperty = DependencyProperty.RegisterAttached(
        "CurrentStoryboards",
        typeof(Collection<Storyboard>),
        typeof(VisualStateGroupExtensions));

    /// <summary>Resolves the WPF state setter once, the first time it is needed.</summary>
    private static readonly Lazy<Action<VisualStateGroup, VisualState>> _setCurrentState = new(
        CreateSetCurrentStateDelegate);

    /// <summary>Gets a value indicating whether this WPF runtime exposes a usable state setter.</summary>
    internal static bool IsSupported => _setCurrentState.Value is not null;

    /// <summary>Provides extension members for <see cref="VisualStateGroup"/>.</summary>
    /// <param name="group">The VisualStateGroup to extend.</param>
    extension(VisualStateGroup group)
    {
        /// <summary>Records the visual state as current without starting a storyboard.</summary>
        /// <param name="value">The state to record for the group.</param>
        /// <exception cref="InvalidOperationException">No state setter is available on this WPF runtime.</exception>
        internal void SetCurrentState(VisualState value)
        {
            if (!IsSupported)
            {
                throw new InvalidOperationException();
            }

            _setCurrentState.Value(group, value);
        }

        /// <summary>Searches the group's states by name.</summary>
        /// <param name="stateName">The exact, case-sensitive state name.</param>
        /// <returns>The first matching state, or null if the name is absent.</returns>
        internal VisualState GetState(string stateName)
        {
            for (var stateIndex = 0; stateIndex < group.States.Count; ++stateIndex)
            {
                var state = (VisualState?)group.States[stateIndex];
                if (state?.Name == stateName)
                {
                    return state;
                }
            }

            return null!;
        }

        /// <summary>Replaces the group's animations. WPF removes the old clocks on the next timing tick.</summary>
        /// <param name="element">The element that owns the storyboards.</param>
        /// <param name="newStoryboards">The new storyboards to start and track. Null entries are skipped.</param>
        internal void StartNewThenStopOld(FrameworkElement element, params Storyboard[] newStoryboards)
        {
            var currentStoryboards = GetCurrentStoryboards(group);

            // Remove the old Storyboards. Remove is delayed until the next TimeManager tick, so the
            // handoff to the new storyboard is unaffected.
            for (var index = 0; index < currentStoryboards.Count; ++index)
            {
                if (currentStoryboards[index] is null)
                {
                    continue;
                }

                currentStoryboards[index].Remove(element);
            }

            currentStoryboards.Clear();

            // Start the new Storyboards
            for (var index = 0; index < newStoryboards.Length; ++index)
            {
                if (newStoryboards[index] is null)
                {
                    continue;
                }

                newStoryboards[index].Begin(element, HandoffBehavior.SnapshotAndReplace, true);

                // Hold on to the running Storyboards
                currentStoryboards.Add(newStoryboards[index]);

                // Silverlight had an issue where initially, a checked CheckBox would not show the check mark
                // until the second frame. They chose to do a Seek(0) at this point, which this line
                // is supposed to mimic. It does not seem to be equivalent, though, and WPF ends up
                // with some odd animation behavior. I haven't seen the CheckBox issue on WPF, so
                // The original Silverlight seek is intentionally not applied here.
            }
        }

        /// <summary>Gets the currently running storyboards for the visual state group.</summary>
        /// <returns>The live collection of active storyboards. An empty collection is created if needed.</returns>
        internal Collection<Storyboard> GetCurrentStoryboards()
        {
            var currentStoryboards = (Collection<Storyboard>)group.GetValue(CurrentStoryboardsProperty);
            if (currentStoryboards is null)
            {
                currentStoryboards = [];
                group.SetValue(CurrentStoryboardsProperty, currentStoryboards);
            }

            return currentStoryboards;
        }
    }

    /// <summary>Tries to bind to WPF's internal setter for the current state.</summary>
    /// <returns>The setter delegate, or null if the runtime does not expose a usable setter.</returns>
    private static Action<VisualStateGroup, VisualState> CreateSetCurrentStateDelegate()
    {
        try
        {
            return DelegateHelper.CreatePropertySetter<VisualStateGroup, VisualState>(
                nameof(VisualStateGroup.CurrentState),
                nonPublic: true);
        }
        catch (Exception)
        {
            return null!;
        }
    }
}

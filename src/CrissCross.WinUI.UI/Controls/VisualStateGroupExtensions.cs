// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Finds visual states and manages the storyboards that draw them.</summary>
internal static class VisualStateGroupExtensions
{
    /// <summary>The attached property that tracks the active storyboards for each group.</summary>
    private static readonly DependencyProperty _currentStoryboardsProperty = DependencyProperty.RegisterAttached(
        "CurrentStoryboards",
        typeof(Collection<Storyboard>),
        typeof(VisualStateGroupExtensions),
        new(null));

    /// <summary>Provides extension members for <see cref="VisualStateGroup"/>.</summary>
    /// <param name="group">The group to extend.</param>
    extension(VisualStateGroup group)
    {
        /// <summary>Searches the group's states by name.</summary>
        /// <param name="stateName">The exact, case-sensitive state name.</param>
        /// <returns>The first matching state, or null if the name is absent.</returns>
        internal VisualState? GetState(string stateName)
        {
            foreach (var state in group.States)
            {
                if (string.Equals(state.Name, stateName, StringComparison.Ordinal))
                {
                    return state;
                }
            }

            return null;
        }

        /// <summary>Starts new animations for the group, then stops the previous ones.</summary>
        /// <param name="newStoryboards">The new storyboards to start and track. Null entries are skipped.</param>
        internal void StartNewThenStopOld(params ReadOnlySpan<Storyboard?> newStoryboards)
        {
            var current = group.GetCurrentStoryboards();
            var oldCount = current.Count;
            foreach (var storyboard in newStoryboards)
            {
                if (storyboard is null)
                {
                    continue;
                }

                storyboard.Begin();
                current.Add(storyboard);
            }

            for (; oldCount > 0; oldCount--)
            {
                var old = current[0];
                current.RemoveAt(0);
                if (current.Contains(old))
                {
                    continue;
                }

                old.Stop();
            }
        }

        /// <summary>Gets the currently running storyboards for the visual state group.</summary>
        /// <returns>The live collection of active storyboards. An empty collection is created if needed.</returns>
        internal Collection<Storyboard> GetCurrentStoryboards()
        {
            if (group.GetValue(_currentStoryboardsProperty) is Collection<Storyboard> storyboards)
            {
                return storyboards;
            }

            storyboards = [];
            group.SetValue(_currentStoryboardsProperty, storyboards);
            return storyboards;
        }
    }
}

// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Finds matching elements in WPF's logical and visual trees.</summary>
internal static class TreeExtensions
{
    /// <summary>Provides dependency object tree traversal extension members.</summary>
    /// <param name="source">The root element that marks the source of the search.</param>
    extension(DependencyObject source)
    {
        /// <summary>Finds matching descendants in depth-first order without returning the source itself.</summary>
        /// <typeparam name="T">The type of the queried items.</typeparam>
        /// <returns>All descendants of <paramref name="source"/> that match the requested type.</returns>
        internal IEnumerable<T> FindChildren<T>()
            where T : DependencyObject
        {
            if (source is null)
            {
                yield break;
            }

            foreach (var child in GetChildObjects(source))
            {
                // analyze if children match the requested type
                if (child is T t)
                {
                    yield return t;
                }

                // recurse tree
                foreach (var descendant in FindChildren<T>(child))
                {
                    yield return descendant;
                }
            }
        }

        /// <summary>
        /// This method is an alternative to WPF's <see cref="VisualTreeHelper.GetChild"/> method,
        /// which also supports content elements. Keep in mind that for content elements, this method
        /// falls back to the logical tree of the element.
        /// </summary>
        /// <returns>The submitted item's child elements, if available.</returns>
        internal IEnumerable<DependencyObject> GetChildObjects()
        {
            if (source is null)
            {
                yield break;
            }

            if (source is ContentElement || source is FrameworkElement)
            {
                // use the logical tree for content / framework elements
                foreach (
                    var obj in from object obj in LogicalTreeHelper.GetChildren(source)
                    let depObj = obj as DependencyObject
                    where depObj is not null
                    select obj)
                {
                    yield return (DependencyObject)obj;
                }
            }
            else
            {
                // use the visual tree per default
                var count = VisualTreeHelper.GetChildrenCount(source);
                for (var i = 0; i < count; i++)
                {
                    yield return VisualTreeHelper.GetChild(source, i);
                }
            }
        }

        /// <summary>
        /// This method is an alternative to WPF's <see cref="VisualTreeHelper.GetParent"/> method,
        /// which also supports content elements. Keep in mind that for content element, this method
        /// falls back to the logical tree of the element!.
        /// </summary>
        /// <returns>The submitted item's parent, if available. Otherwise null.</returns>
        internal DependencyObject? GetParentObject()
        {
            if (source is null)
            {
                return null;
            }

            // handle content elements separately
            if (source is ContentElement contentElement)
            {
                var parent = ContentOperations.GetParent(contentElement);
                if (parent is not null)
                {
                    return parent;
                }

                var fce = contentElement as FrameworkContentElement;
                return fce?.Parent;
            }

            // also try searching for parent in framework elements (such as DockPanel, etc)
            if (source is FrameworkElement frameworkElement)
            {
                var parent = frameworkElement.Parent;
                if (parent is not null)
                {
                    return parent;
                }
            }

            // if it's not a ContentElement/FrameworkElement, rely on VisualTreeHelper
            return VisualTreeHelper.GetParent(source);
        }

        /// <summary>Finds a parent of a given item on the visual tree.</summary>
        /// <typeparam name="T">The type of the queried item.</typeparam>
        /// <returns>
        /// The first parent item that matches the submitted type parameter. If not matching item can
        /// be found, a null reference is being returned.
        /// </returns>
        internal T? TryFindParent<T>()
            where T : DependencyObject
        {
            // get parent item
            var parentObject = GetParentObject(source);

            // we've reached the end of the tree
            return parentObject is null ? null : (parentObject as T) ?? TryFindParent<T>(parentObject);

            // use recursion to proceed with next level
        }
    }

    /// <summary>Finds the matching element hit at a point, or the closest matching ancestor.</summary>
    /// <typeparam name="T">The element type to find.</typeparam>
    /// <param name="reference">The element whose input tree is tested.</param>
    /// <param name="point">The point in the reference element's coordinates.</param>
    /// <returns>The first match, or null if the point has no matching element or ancestor.</returns>
    internal static T? TryFindFromPoint<T>(UIElement reference, Point point)
        where T : DependencyObject
    {
        if (reference.InputHitTest(point) is not DependencyObject element)
        {
            return null;
        }

        return element is T t ? t : TryFindParent<T>(element);
    }
}

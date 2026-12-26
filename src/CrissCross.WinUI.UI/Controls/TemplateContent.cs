// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Frees the elements that a template shows, so that the next template can show them.</summary>
/// <remarks>An element can have only one parent, and a replaced template keeps its children until it is collected.</remarks>
internal sealed class TemplateContent
{
    /// <summary>The parts that show elements of the application.</summary>
    private readonly List<DependencyObject> _parts = [];

    /// <summary>Remembers a part of the current template.</summary>
    /// <param name="part">A content presenter or an items control. Null is ignored.</param>
    internal void Track(DependencyObject? part)
    {
        if (part is null)
        {
            return;
        }

        _parts.Add(part);
    }

    /// <summary>Removes the elements from the remembered parts.</summary>
    internal void Release()
    {
        foreach (var part in _parts)
        {
            switch (part)
            {
                case Microsoft.UI.Xaml.Controls.ContentPresenter presenter:
                {
                    presenter.Content = null;
                    break;
                }

                case Microsoft.UI.Xaml.Controls.ItemsControl itemsControl:
                {
                    itemsControl.ItemsSource = null;
                    break;
                }
            }
        }

        _parts.Clear();
    }
}

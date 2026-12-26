// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A check box in the style of this library. It takes less space when it has no content.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class CheckBox : Microsoft.UI.Xaml.Controls.CheckBox
{
    /// <summary>The minimum width without content.</summary>
    private const double EmptyMinWidth = 30D;

    /// <summary>Whether this class set the minimum width.</summary>
    private bool _isNarrow;

    /// <summary>Initializes a new instance of the <see cref="CheckBox"/> class.</summary>
    public CheckBox()
    {
        DefaultStyleKey = typeof(CheckBox);
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Hand);
        UpdateMinWidth();
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateMinWidth();
    }

    /// <summary>Narrows an empty check box, unless the application set its minimum width.</summary>
    private void UpdateMinWidth()
    {
        var isEmpty = Content is null or "";
        if (isEmpty == _isNarrow)
        {
            return;
        }

        if (isEmpty && ReadLocalValue(MinWidthProperty) == DependencyProperty.UnsetValue)
        {
            _isNarrow = true;
            MinWidth = EmptyMinWidth;
            return;
        }

        if (_isNarrow && DoubleComparison.AreClose(MinWidth, EmptyMinWidth))
        {
            ClearValue(MinWidthProperty);
        }

        _isNarrow = false;
    }
}

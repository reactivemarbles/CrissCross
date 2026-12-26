// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Names another control. The access key of the label moves the focus to that control.</summary>
/// <remarks>In text content, the character after an underscore is the access key.</remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplatePart(Name = PartAccessText, Type = typeof(AccessText))]
[TemplateVisualState(GroupName = "ContentStates", Name = TextState)]
[TemplateVisualState(GroupName = "ContentStates", Name = ElementState)]
public partial class Label : ContentControl
{
    /// <summary>Identifies the <see cref="Target"/> dependency property.</summary>
    public static readonly DependencyProperty TargetProperty = DependencyProperty.Register(
        nameof(Target),
        typeof(UIElement),
        typeof(Label),
        new(null));

    /// <summary>The template part that shows text content.</summary>
    private const string PartAccessText = "PART_AccessText";

    /// <summary>The state for text content.</summary>
    private const string TextState = "TextContent";

    /// <summary>The state for all other content.</summary>
    private const string ElementState = "ElementContent";

    /// <summary>The template part that shows text content.</summary>
    private AccessText? _accessText;

    /// <summary>Initializes a new instance of the <see cref="Label"/> class.</summary>
    public Label()
    {
        DefaultStyleKey = typeof(Label);
        AccessKeyInvoked += static (sender, e) => ((Label)sender).OnAccessKeyInvoked(e);
    }

    /// <summary>Gets or sets the control that gets the focus when the user presses the access key.</summary>
    public UIElement? Target
    {
        get => (UIElement?)GetValue(TargetProperty);
        set => SetValue(TargetProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _accessText = GetTemplateChild(PartAccessText) as AccessText;
        UpdateContent();
    }

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateContent();
    }

    /// <inheritdoc />
    protected override void OnContentTemplateChanged(DataTemplate oldContentTemplate, DataTemplate newContentTemplate)
    {
        base.OnContentTemplateChanged(oldContentTemplate, newContentTemplate);
        UpdateContent();
    }

    /// <summary>Moves the focus to the target.</summary>
    /// <param name="e">The event data.</param>
    private void OnAccessKeyInvoked(AccessKeyInvokedEventArgs e)
    {
        if (Target is not { } target)
        {
            return;
        }

        e.Handled = target.Focus(FocusState.Keyboard);
    }

    /// <summary>Shows text content with its access key, or other content as it is.</summary>
    private void UpdateContent()
    {
        var text = ContentTemplate is null && ContentTemplateSelector is null ? Content as string : null;
        if (_accessText is not null)
        {
            _accessText.Text = text ?? string.Empty;
        }

        _ = VisualStateManager.GoToState(this, text is null ? ElementState : TextState, false);
    }
}

// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Windows.UI.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays text whose access key is the character after an underscore, such as "_File". The key is underlined while the user holds Alt.</summary>
/// <remarks>The control around the text gets the access key, unless it already has one. The <see cref="TextBlock.Text"/> property returns the text without the underscore.</remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class AccessText : TextBlock
{
    /// <summary>The run with the access key.</summary>
    private Run? _keyRun;

    /// <summary>The control that has the access key.</summary>
    private Control? _keyOwner;

    /// <summary>The access key that this text gave to the control around it.</summary>
    private string _key = string.Empty;

    /// <summary>Initializes a new instance of the <see cref="AccessText"/> class.</summary>
    public AccessText()
    {
        DefaultStyleKey = typeof(AccessText);
        Loaded += static (sender, _) =>
        {
            var text = (AccessText)sender;
            text.DetachKey();
            text.AttachKey();
        };
        Unloaded += UnloadedEvents.Create<AccessText>(static element => element.DetachKey());
    }

    /// <summary>Gets the access key, or an empty string if the text has none.</summary>
    public string AccessKeyText => _key;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnTextChanged(string text)
    {
        DetachKey();
        Inlines.Clear();
        _keyRun = null;

        var parts = AccessTextParts.Parse(text);
        _key = parts.Key;
        if (parts.KeyIndex < 0)
        {
            base.OnTextChanged(parts.Text);
            return;
        }

        var index = parts.KeyIndex;
        _keyRun = new() { Text = parts.Text.Substring(index, 1) };
        if (index > 0)
        {
            Inlines.Add(new Run { Text = parts.Text[..index] });
        }

        Inlines.Add(_keyRun);
        if (index + 1 < parts.Text.Length)
        {
            Inlines.Add(new Run { Text = parts.Text[(index + 1)..] });
        }

        if (!IsLoaded)
        {
            return;
        }

        AttachKey();
    }

    /// <summary>Gives the access key to the control around the text.</summary>
    private void AttachKey()
    {
        if (_key.Length == 0 || _keyOwner is not null)
        {
            return;
        }

        var parent = VisualTreeHelper.GetParent(this);
        while (parent is not null and not Control)
        {
            parent = VisualTreeHelper.GetParent(parent);
        }

        if (parent is not Control owner || !string.IsNullOrEmpty(owner.AccessKey))
        {
            return;
        }

        owner.AccessKey = _key;
        owner.AccessKeyDisplayRequested += OnAccessKeyDisplayRequested;
        owner.AccessKeyDisplayDismissed += OnAccessKeyDisplayDismissed;
        _keyOwner = owner;
    }

    /// <summary>Takes the access key away from the control around the text.</summary>
    private void DetachKey()
    {
        if (_keyOwner is not { } owner)
        {
            return;
        }

        owner.AccessKeyDisplayRequested -= OnAccessKeyDisplayRequested;
        owner.AccessKeyDisplayDismissed -= OnAccessKeyDisplayDismissed;
        owner.ClearValue(AccessKeyProperty);
        _keyOwner = null;
        SetKeyUnderline(TextDecorations.None);
    }

    /// <summary>Underlines the access key.</summary>
    /// <param name="sender">The control with the access key.</param>
    /// <param name="args">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnAccessKeyDisplayRequested(UIElement sender, AccessKeyDisplayRequestedEventArgs args) => SetKeyUnderline(TextDecorations.Underline);

    /// <summary>Removes the underline from the access key.</summary>
    /// <param name="sender">The control with the access key.</param>
    /// <param name="args">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnAccessKeyDisplayDismissed(UIElement sender, AccessKeyDisplayDismissedEventArgs args) => SetKeyUnderline(TextDecorations.None);

    /// <summary>Sets the line under the access key.</summary>
    /// <param name="decorations">The line.</param>
    private void SetKeyUnderline(TextDecorations decorations)
    {
        if (_keyRun is null)
        {
            return;
        }

        _keyRun.TextDecorations = decorations;
    }
}

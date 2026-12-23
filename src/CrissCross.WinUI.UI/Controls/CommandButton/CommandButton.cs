// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button that shows the state of the command it runs.</summary>
/// <seealso cref="Button" />
[TemplatePart(Name = ContentPart, Type = typeof(Microsoft.UI.Xaml.Controls.ContentPresenter))]
[TemplatePart(Name = ProgressPart, Type = typeof(Microsoft.UI.Xaml.Controls.ProgressBar))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class CommandButton : Button
{
    /// <summary>Property for <see cref="State"/>.</summary>
    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        nameof(State),
        typeof(CommandButtonState),
        typeof(CommandButton),
        new(CommandButtonState.Idle, static (d, _) => ((CommandButton)d).UpdateState()));

    /// <summary>Property for <see cref="IsExecuting"/>.</summary>
    public static readonly DependencyProperty IsExecutingProperty = DependencyProperty.Register(
        nameof(IsExecuting),
        typeof(bool),
        typeof(CommandButton),
        new(false, OnIsExecutingChanged));

    /// <summary>Property for <see cref="Progress"/>.</summary>
    public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
        nameof(Progress),
        typeof(double?),
        typeof(CommandButton),
        new(null, static (d, _) => ((CommandButton)d).UpdateState()));

    /// <summary>Property for <see cref="ExecutingContent"/>.</summary>
    public static readonly DependencyProperty ExecutingContentProperty = DependencyProperty.Register(
        nameof(ExecutingContent),
        typeof(object),
        typeof(CommandButton),
        new("Working...", static (d, _) => ((CommandButton)d).UpdateState()));

    /// <summary>Property for <see cref="ErrorContent"/>.</summary>
    public static readonly DependencyProperty ErrorContentProperty = DependencyProperty.Register(
        nameof(ErrorContent),
        typeof(object),
        typeof(CommandButton),
        new(null, static (d, _) => ((CommandButton)d).UpdateState()));

    /// <summary>The name of the presenter that shows the content of the current state.</summary>
    private const string ContentPart = "ContentPresenter";

    /// <summary>The name of the bar that shows the progress.</summary>
    private const string ProgressPart = "PART_Progress";

    /// <summary>The presenter that shows the content of the current state.</summary>
    private Microsoft.UI.Xaml.Controls.ContentPresenter? _presenter;

    /// <summary>The bar that shows the progress.</summary>
    private Microsoft.UI.Xaml.Controls.ProgressBar? _progressBar;

    /// <summary>Initializes a new instance of the <see cref="CommandButton"/> class.</summary>
    public CommandButton() => DefaultStyleKey = typeof(CommandButton);

    /// <summary>Gets or sets the command execution state displayed by the button.</summary>
    /// <value>The displayed state. The default is idle.</value>
    public CommandButtonState State
    {
        get => (CommandButtonState)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the command is executing.</summary>
    /// <remarks>Changing this property to true sets the displayed state to executing. Changing it to false does not reset the displayed state.</remarks>
    public bool IsExecuting
    {
        get => (bool)GetValue(IsExecutingProperty);
        set => SetValue(IsExecutingProperty, value);
    }

    /// <summary>Gets or sets the fraction of work completed, shown by a bar while the command is executing.</summary>
    /// <value>A fraction from 0 to 1, or null when no progress value is available.</value>
    public double? Progress
    {
        get => (double?)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    /// <summary>Gets or sets the content shown while the command is executing.</summary>
    /// <value>The content to display during execution. The default is <c>Working...</c>.</value>
    public object? ExecutingContent
    {
        get => GetValue(ExecutingContentProperty);
        set => SetValue(ExecutingContentProperty, value);
    }

    /// <summary>Gets or sets the content shown for a failed command.</summary>
    /// <value>The failure content, or null to show the normal content.</value>
    public object? ErrorContent
    {
        get => GetValue(ErrorContentProperty);
        set => SetValue(ErrorContentProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Selects the content of a state.</summary>
    /// <param name="state">The state.</param>
    /// <param name="content">The normal content.</param>
    /// <param name="executingContent">The content for a running command.</param>
    /// <param name="errorContent">The content for a failed command.</param>
    /// <returns>The content of the state, or the normal content when the state has none.</returns>
    internal static object? SelectContent(CommandButtonState state, object? content, object? executingContent, object? errorContent) =>
        state switch
        {
            CommandButtonState.Executing => executingContent ?? content,
            CommandButtonState.Failed => errorContent ?? content,
            _ => content,
        };

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _presenter = GetTemplateChild(ContentPart) as Microsoft.UI.Xaml.Controls.ContentPresenter;
        _progressBar = GetTemplateChild(ProgressPart) as Microsoft.UI.Xaml.Controls.ProgressBar;
        UpdateState();
    }

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateState();
    }

    /// <summary>Switches the button to the executing state when execution starts.</summary>
    /// <param name="d">The button.</param>
    /// <param name="e">The property change data that indicates whether the command is executing.</param>
    private static void OnIsExecutingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is false)
        {
            return;
        }

        ((CommandButton)d).State = CommandButtonState.Executing;
    }

    /// <summary>Shows the content and the progress of the current state.</summary>
    private void UpdateState()
    {
        _presenter?.Content = SelectContent(State, Content, ExecutingContent, ErrorContent);
        if (_progressBar is null)
        {
            return;
        }

        var isExecuting = State == CommandButtonState.Executing;
        var progress = Progress;
        _progressBar.Visibility = isExecuting ? Visibility.Visible : Visibility.Collapsed;
        _progressBar.IsIndeterminate = isExecuting && progress is null;
        _progressBar.Value = progress ?? 0D;
    }
}
